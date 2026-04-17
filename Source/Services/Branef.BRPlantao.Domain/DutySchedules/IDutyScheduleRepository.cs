using Branef.BRPlantao.Domain.DutySchedules.Entities;
using Branef.BRPlantao.Domain.DutySchedules.Entities.DTOs;
using Conecti.Data;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Domain.DutySchedules
{
    public interface IDutyScheduleRepository : IRepository<DutySchedule>
    {
        Task<DutySchedule> GetAsyncBy(Expression<Func<DutySchedule, bool>> predicate, List<Expression<Func<DutySchedule, object>>> includes = null);

        Task<Duty> GetDutyAsyncBy(Expression<Func<Duty, bool>> predicate, List<Expression<Func<Duty, object>>> includes = null);

        Task<IEnumerable<DutySchedule>> GetUpcomingAsyncBySectorId(Guid sectorId);

        Task<IEnumerable<AssignedDutyDto>> GetAssignedDutiesByDoctorAsync(
            Guid institutionId,
            string userDoctorId,
            DateTime startDate,
            DateTime endDate);

        Task<bool> AnyAsync(Expression<Func<DutySchedule, bool>> predicate);
    }
}
