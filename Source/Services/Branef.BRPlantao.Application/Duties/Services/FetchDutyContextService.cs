using Branef.BRPlantao.Domain.DutyDefinitions;
using Branef.BRPlantao.Domain.DutySchedules;
using Branef.BRPlantao.Domain.DutySchedules.Entities;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Institutions.Entities;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.SharedKernel.Exceptions;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Application.Duties.Services
{
    public record FetchedDutyContextDto(
        DutySchedule Schedule,
        Duty Duty,
        DutyDefinition DutyDefinition,
        Shift Shift,
        UserDoctor? Doctor)
    {
        public UserDoctor UserDoctor => Doctor
            ?? throw new InvalidOperationException("ID do médico não encontrado.");
    }

    public interface IFetchDutyContextService
    {
        Task<FetchedDutyContextDto> ExecuteAsync(Guid scheduleId, Guid dutyId, string? userDoctorId = null);
    }
    public class FetchDutyContextService(
        IDutyScheduleRepository dutyScheduleRepository,
        IUserRepository userRepository,
        IDutyDefinitionRepository dutyDefinitionRepository,
        IInstitutionRepository institutionRepository) : IFetchDutyContextService
    {
        public async Task<FetchedDutyContextDto> ExecuteAsync(Guid scheduleId, Guid dutyId, string? userDoctorId = null)
        {
            var includes = new List<Expression<Func<DutySchedule, object>>> { ds => ds.Duties };
            UserDoctor? userDoctor = null;

            var schedule = await dutyScheduleRepository.GetAsyncBy(s => s.Id == scheduleId, includes)
                ?? throw new NotFoundException("Duty.ScheduleNotFound", "Escala não encontrada.");

            var duty = schedule.GetDutyByDutyIdOrThrow(dutyId);

            var dutyDefinition = await dutyDefinitionRepository.GetAsyncById(duty.DutyDefinitionId)
                ?? throw new NotFoundException("Duty.DefinitionNotFound", "Definição de plantão não encontrada.");

            var shift = await institutionRepository.GetEntityAsync<Shift>(s => s.Id == dutyDefinition.ShiftId && s.DeletedOn == null)
                ?? throw new NotFoundException("Shift.NotFound", "Turno não encontrado.");

            if (!string.IsNullOrEmpty(userDoctorId))
            {
                var userIncludes = new List<Expression<Func<UserDoctor, object>>> { ud => ud.ProfessionalRecords };

                userDoctor = await userRepository.GetAsyncBy(u => u.Id == userDoctorId && u.DeletedOn == null, userIncludes)
                    ?? throw new NotFoundException("User.DoctorNotFound", "Médico não encontrado.");
            }

            return new FetchedDutyContextDto(schedule, duty, dutyDefinition, shift, userDoctor);
        }
    }
}
