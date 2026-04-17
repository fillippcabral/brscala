using Branef.BRPlantao.Domain.DutyDefinitions;
using Branef.BRPlantao.Domain.DutySchedules;
using Branef.BRPlantao.Domain.DutySchedules.Entities;
using Branef.BRPlantao.Domain.DutySchedules.Entities.DTOs;
using Branef.BRPlantao.Domain.DutySchedules.Enums;
using Branef.BRPlantao.Domain.Institutions.Entities;
using Branef.BRPlantao.Infrastructure.EventsBus;
using Conecti.Data;
using Microsoft.Extensions.Configuration;
using NHibernate;
using NHibernate.Linq;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Infrastructure.Database.Repositories
{
    public class DutyScheduleNHRepository(IConfiguration configuration,
                                    IUnitOfWorkFactory<ISession> sessionManager,
                                    IServiceProvider serviceProvider) : EventBusRepository<DutySchedule>(configuration, sessionManager, serviceProvider),
                                    IDutyScheduleRepository
    {
        public async Task<DutySchedule> GetAsyncBy(Expression<Func<DutySchedule, bool>> predicate,
            List<Expression<Func<DutySchedule, object>>> includes = null)
        {
            using var unitOfWork = UnitOfWorkFactory.Get(false);
            var query = unitOfWork.Context.Query<DutySchedule>().Where(predicate);

            if (includes != null)
            {
                foreach (var include in includes)
                    query = query.Fetch(include);
            }

            var results = await query.ToListAsync();
            return results.FirstOrDefault();
        }

        public async Task<Duty> GetDutyAsyncBy(Expression<Func<Duty, bool>> predicate,
            List<Expression<Func<Duty, object>>> includes = null)
        {
            using var unitOfWork = UnitOfWorkFactory.Get(false);
            var query = unitOfWork.Context.Query<Duty>().Where(predicate);

            if (includes != null)
            {
                foreach (var include in includes)
                    query = query.Fetch(include);
            }

            var results = await query.ToListAsync();
            return results.FirstOrDefault();
        }

        public async Task<IEnumerable<DutySchedule>> GetUpcomingAsyncBySectorId(Guid sectorId)
        {
            var currentYear = DateTime.UtcNow.Year;
            var currentMonth = DateTime.UtcNow.Month;
            var unitOfWork = UnitOfWorkFactory.Get(false);
            return await unitOfWork.Context.Query<DutySchedule>()
                                            .Where(ds =>
                                                ds.SectorId == sectorId &&
                                                (
                                                    ds.Year > currentYear
                                                    ||
                                                    (ds.Year == currentYear && ds.Month >= currentMonth)
                                                )
                                            )
                                            .Fetch(ds => ds.Duties)
                                            .ToListAsync();
        }

        public async Task<IEnumerable<AssignedDutyDto>> GetAssignedDutiesByDoctorAsync(
            Guid institutionId, string userDoctorId, DateTime startDate, DateTime endDate)
        {
            var unitOfWork = UnitOfWorkFactory.Get(false);

            var query =
                from schedule in unitOfWork.Context.Query<DutySchedule>()
                from duty in schedule.Duties

                join def in unitOfWork.Context.Query<DutyDefinition>()
                    on duty.DutyDefinitionId equals def.Id

                join shift in unitOfWork.Context.Query<Shift>()
                    on def.ShiftId equals shift.Id

                where def.InstitutionId == institutionId
                   && duty.UserDoctorId == userDoctorId
                   && duty.Status == DutyStatusEnum.Assigned
                   && duty.ExecutionDate >= startDate
                   && duty.ExecutionDate <= endDate

                select new AssignedDutyDto(
                    duty.Id,
                    duty.ExecutionDate,
                    shift.Hours
                );

            return await query.ToListAsync();
        }

        public async Task<bool> AnyAsync(Expression<Func<DutySchedule, bool>> predicate)
        {
            using var unitOfWork = UnitOfWorkFactory.Get(false);
            return await unitOfWork.Context.Query<DutySchedule>()
                                           .AnyAsync(predicate);
        }
    }
}
