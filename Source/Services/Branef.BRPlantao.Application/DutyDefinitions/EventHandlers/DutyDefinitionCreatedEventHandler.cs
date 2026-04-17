using Branef.BRPlantao.Domain.DutyDefinitions;
using Branef.BRPlantao.Domain.DutyDefinitions.Events;
using Branef.BRPlantao.Domain.DutySchedules;
using Branef.BRPlantao.Domain.DutySchedules.Services;
using Conecti.Cqrs.Events;
using Conecti.Data;

namespace Branef.BRPlantao.Application.DutyDefinitions.EventHandlers;

public class DutyDefinitionCreatedEventHandler(
    IDutyDefinitionRepository dutyDefinitionRepository,
    IDutyScheduleRepository dutyScheduleRepository,
    IHandleDutyDefinitionPropagationService handleDutyDefinitionPropagationService,
    IUnitOfWorkFactory unitOfWorkFactory) : IEventHandler<DutyDefinitionCreatedEvent>
{
    public async Task HandleAsync(DutyDefinitionCreatedEvent @event)
    {
        var definition = await dutyDefinitionRepository.GetAsyncById(@event.Id);

        if (definition is null || !definition.Active)
            return;

        var upcomingSchedules = await dutyScheduleRepository.GetUpcomingAsyncBySectorId(@event.SectorId);

        if (!upcomingSchedules.Any())
            return;

        var modifiedSchedules = handleDutyDefinitionPropagationService.Execute(definition, upcomingSchedules);

        if (modifiedSchedules.Count == 0)
            return;

        using IUnitOfWork unitOfWork = unitOfWorkFactory.Get(true);

        foreach (var schedule in modifiedSchedules)
            await dutyScheduleRepository.UpdateAsync(schedule);

        unitOfWork.Complete();
    }
}