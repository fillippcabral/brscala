using Branef.BRPlantao.Domain.DutyRecurrences.Events;
using Branef.BRPlantao.Domain.DutySchedules.Services;
using Conecti.Cqrs.Events;

namespace Branef.BRPlantao.Application.DutyRecurrences.EventHandlers;

public class DutyRecurrenceUpdatedEventHandler(IHandleScheduleRecurrenceCoordinator coordinator) : IEventHandler<DutyRecurrenceUpdatedEvent>
{
    private readonly IHandleScheduleRecurrenceCoordinator _coordinator = coordinator;

    public async Task HandleAsync(DutyRecurrenceUpdatedEvent @event)
    {
        await _coordinator.UpdateRecurrenceOnUpcomingSchedulesAsync(
            @event.Id,
            @event.SectorId
        );
    }
}
