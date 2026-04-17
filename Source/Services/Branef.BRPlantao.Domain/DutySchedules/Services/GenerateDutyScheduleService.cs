using Branef.BRPlantao.Domain.DutyDefinitions;
using Branef.BRPlantao.Domain.DutyDefinitions.Enums;
using Branef.BRPlantao.Domain.DutyRecurrences;
using Branef.BRPlantao.Domain.DutySchedules.Entities;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common;
using Conecti.Data;

namespace Branef.BRPlantao.Domain.DutySchedules.Services;

public record GenerationDutyContextDto(
    ICollection<DutyDefinition> Definitions,
    ICollection<DutyRecurrence> Recurrences
);

public interface IGenerateDutyScheduleService
{
    Task<DutySchedule> ExecuteAsync(Guid instituionId, Guid sectorId, int month, int year);
}

public class GenerateDutyScheduleService(
    IDutyDefinitionRepository dutyDefinitionRepository,
    IDutyRecurrenceRepository dutyRecurrenceRepository,
    IDutyScheduleRepository dutyScheduleRepository,
    IUnitOfWorkFactory unitOfWorkFactory) : IGenerateDutyScheduleService
{
    private readonly IDutyDefinitionRepository _dutyDefinitionRepository = dutyDefinitionRepository;
    private readonly IDutyRecurrenceRepository _dutyRecurrenceRepository = dutyRecurrenceRepository;
    private readonly IDutyScheduleRepository _dutyScheduleRepository = dutyScheduleRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task<DutySchedule> ExecuteAsync(Guid institutionId, Guid sectorId, int month, int year)
    {
        Throw.IsTrue(
            await _dutyScheduleRepository.AnyAsync(ds => ds.SectorId == sectorId && ds.Month == month && ds.Year == year),
                "DutySchedule.AlreadyExists", "Já existe uma escala de plantões deste mês e ano para este setor.");

        DutySchedule schedule = new(institutionId, sectorId, month, year);

        var definitions = await _dutyDefinitionRepository.GetActiveDefinitionsAsyncBySectorId(sectorId);

        var recurrences = await _dutyRecurrenceRepository.GetAsyncBySectorId(sectorId);

        GenerationDutyContextDto context = new(definitions, recurrences);

        using var unitOfWork = _unitOfWorkFactory.Get(true);

        GenerateScheduleDuties(schedule, context);

        await _dutyScheduleRepository.AddAsync(schedule);

        unitOfWork.Complete();
        return schedule;
    }

    private static void GenerateScheduleDuties(DutySchedule schedule, GenerationDutyContextDto context)
    {
        var datesInMonth = DateTimeUtils.GetAllDatesInMonth(schedule.Month, schedule.Year);

        foreach (var date in datesInMonth)
            CreateDutiesByDate(date, schedule, context);
    }

    private static void CreateDutiesByDate(DateTime date, DutySchedule schedule, GenerationDutyContextDto context)
    {
        foreach (var dutyDefinition in context.Definitions)
        {
            if (!dutyDefinition.IsApplicableOnDate(date))
                continue;

            Duty duty = new(dutyDefinition.Id, schedule.Id, date);

            AssignDoctorIfRecurrenceExists(duty, context.Recurrences);

            schedule.AddDuty(duty);
        }
    }

    private static void AssignDoctorIfRecurrenceExists(Duty duty, ICollection<DutyRecurrence> dutyRecurrences)
    {
        DutyRecurrence? matchingRecurrence = GetMatchingRecurrence(duty, dutyRecurrences);

        if (matchingRecurrence is not null)
            duty.AssignDoctorFromRecurrence(matchingRecurrence);
    }

    private static DutyRecurrence? GetMatchingRecurrence(Duty duty, ICollection<DutyRecurrence> recurrences)
    {
        return recurrences.FirstOrDefault(dr => !dr.Canceled
            && dr.DutyDefinitionId == duty.DutyDefinitionId
            && dr.IsApplicableOnDate(duty.ExecutionDate));
    }
}