using Branef.BRPlantao.Domain.DutyDefinitions;
using Branef.BRPlantao.Domain.DutySchedules.Entities;
using Branef.BRPlantao.SharedKernel.Providers;
using Branef.BRPlantao.SharedKernel.Utils;

namespace Branef.BRPlantao.Domain.DutySchedules.Services;

public interface IHandleDutyDefinitionPropagationService
{
    ICollection<DutySchedule> Execute(DutyDefinition definition, IEnumerable<DutySchedule> schedules);
}

public class HandleDutyDefinitionPropagationService(
    IDateTimeProvider dateTimeProvider) : IHandleDutyDefinitionPropagationService
{
    public ICollection<DutySchedule> Execute(DutyDefinition definition, IEnumerable<DutySchedule> schedules)
    {
        var cutOffDate = dateTimeProvider.GetNow().Date.AddDays(1);
        var updatedSchedules = new List<DutySchedule>();

        foreach (var schedule in schedules)
        {
            var duties = GetApplicableDuties(schedule, definition, cutOffDate);

            if (duties.Count == 0)
                continue;

            foreach (var duty in duties)
                schedule.AddDuty(duty);

            schedule.Update();
            updatedSchedules.Add(schedule);
        }

        return updatedSchedules;
    }

    private static ICollection<Duty> GetApplicableDuties(DutySchedule schedule, DutyDefinition definition, DateTime cutoffDate)
    {
        return [.. DateTimeUtils.GetAllDatesInMonth(schedule.Month, schedule.Year)
            .Where(date => date >= cutoffDate && definition.IsApplicableOnDate(date))
            .Select(date => new Duty(definition.Id, schedule.Id, date))];
    }
}