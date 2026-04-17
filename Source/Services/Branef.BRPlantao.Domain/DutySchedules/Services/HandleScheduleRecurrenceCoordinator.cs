using Branef.BRPlantao.Domain.DutyDefinitions;
using Branef.BRPlantao.Domain.DutyRecurrences;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Institutions.Entities;
using Branef.BRPlantao.SharedKernel.Providers;
using Conecti.Data;

namespace Branef.BRPlantao.Domain.DutySchedules.Services
{
    public record RecurrenceContextDto(
        DutyRecurrence Recurrence,
        TimeSpan ShiftStart
    );

    public interface IHandleScheduleRecurrenceCoordinator
    {
        Task ApplyRecurrenceToUpcomingSchedulesAsync(Guid recurrenceId, Guid sectorId);
        Task UpdateRecurrenceOnUpcomingSchedulesAsync(Guid recurrenceId, Guid sectorId);
        Task RemoveRecurrenceFromUpcomingSchedulesAsync(Guid recurrenceId, Guid sectorId);
    }

    public class HandleScheduleRecurrenceCoordinator(
        IDutyRecurrenceRepository dutyRecurrenceRepository,
        IDutyScheduleRepository dutyScheduleRepository,
        IDutyDefinitionRepository dutyDefinitionRepository,
        IInstitutionRepository institutionRepository,
        IDateTimeProvider dateTimeProvider) : IHandleScheduleRecurrenceCoordinator
    {
        private readonly IDutyRecurrenceRepository _dutyRecurrenceRepository = dutyRecurrenceRepository;
        private readonly IDutyScheduleRepository _dutyScheduleRepository = dutyScheduleRepository;
        private readonly IDutyDefinitionRepository _dutyDefinitionRepository = dutyDefinitionRepository;
        private readonly IInstitutionRepository _institutionRepository = institutionRepository;
        private readonly IDateTimeProvider _dateTimeProvider = dateTimeProvider;

        private async Task ExecuteActionOnUpcomingSchedulesAsync(
            DutyRecurrence recurrence,
            Guid sectorId,
            Action<DutySchedule, RecurrenceContextDto, DateTime> scheduleAction)
        {
            var definition = await _dutyDefinitionRepository.GetAsyncById(recurrence.DutyDefinitionId);

            var shift = await _institutionRepository.GetEntityAsync<Shift>(s => s.Id == definition.ShiftId && s.DeletedOn == null);

            var upcomingSchedules = await _dutyScheduleRepository.GetUpcomingAsyncBySectorId(sectorId);

            if (!upcomingSchedules.Any())
                return;

            RecurrenceContextDto context = new(recurrence, shift.Hours.Start);

            var now = _dateTimeProvider.GetUtcNow();

            foreach (var schedule in upcomingSchedules)
            {
                scheduleAction(schedule, context, now);
                await _dutyScheduleRepository.UpdateAsync(schedule);
            }
        }

        public async Task ApplyRecurrenceToUpcomingSchedulesAsync(
             Guid recurrenceId,
             Guid sectorId)
        {
            var recurrence = await _dutyRecurrenceRepository.GetAsyncById(recurrenceId);

            if (recurrence is null || recurrence.Canceled)
                return;

            await ExecuteActionOnUpcomingSchedulesAsync(recurrence, sectorId,
                (schedule, context, now) => schedule.ApplyLateRecurrence(context.Recurrence, context.ShiftStart, now));
        }

        public async Task UpdateRecurrenceOnUpcomingSchedulesAsync(
            Guid recurrenceId,
            Guid sectorId)
        {
            var recurrence = await _dutyRecurrenceRepository.GetAsyncById(recurrenceId);

            if (recurrence is null || recurrence.Canceled)
                return;

            await ExecuteActionOnUpcomingSchedulesAsync(recurrence, sectorId,
                (schedule, context, now) =>
                {
                    schedule.RemoveRecurrence(context.Recurrence, context.ShiftStart, now);
                    schedule.ApplyLateRecurrence(context.Recurrence, context.ShiftStart, now);
                });
        }

        public async Task RemoveRecurrenceFromUpcomingSchedulesAsync(
            Guid recurrenceId,
            Guid sectorId)
        {
            var recurrence = await _dutyRecurrenceRepository.GetAsyncById(recurrenceId);

            if (recurrence is null)
                return;

            await ExecuteActionOnUpcomingSchedulesAsync(recurrence, sectorId,
                (schedule, context, now) => schedule.RemoveRecurrence(context.Recurrence, context.ShiftStart, now));
        }
    }
}