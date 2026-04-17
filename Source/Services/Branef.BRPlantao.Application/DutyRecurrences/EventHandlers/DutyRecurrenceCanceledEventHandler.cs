using Branef.BRPlantao.Domain.DutyRecurrences.Events;
using Branef.BRPlantao.Domain.DutySchedules.Services;
using Conecti.Cqrs.Events;

namespace Branef.BRPlantao.Application.DutyRecurrences.EventHandlers;

public class DutyRecurrenceCanceledEventHandler(IHandleScheduleRecurrenceCoordinator coordinator) : IEventHandler<DutyRecurrenceCanceledEvent>
{
    private readonly IHandleScheduleRecurrenceCoordinator _coordinator = coordinator;

    public async Task HandleAsync(DutyRecurrenceCanceledEvent @event)
    {
        await _coordinator.RemoveRecurrenceFromUpcomingSchedulesAsync(
            @event.Id,
            @event.SectorId
        );
    }
}
