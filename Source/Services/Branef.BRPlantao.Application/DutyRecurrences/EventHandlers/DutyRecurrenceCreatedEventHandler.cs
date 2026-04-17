using Branef.BRPlantao.Domain.DutyRecurrences.Events;
using Branef.BRPlantao.Domain.DutySchedules.Services;
using Conecti.Cqrs.Events;

namespace Branef.BRPlantao.Application.DutyRecurrences.EventHandlers;

public class DutyRecurrenceCreatedEventHandler(IHandleScheduleRecurrenceCoordinator coordinator) : IEventHandler<DutyRecurrenceCreatedEvent>
{
    private readonly IHandleScheduleRecurrenceCoordinator _coordinator = coordinator;

    public async Task HandleAsync(DutyRecurrenceCreatedEvent @event)
    {
        await _coordinator.ApplyRecurrenceToUpcomingSchedulesAsync(
            @event.Id,
            @event.SectorId
        );
    }
}
