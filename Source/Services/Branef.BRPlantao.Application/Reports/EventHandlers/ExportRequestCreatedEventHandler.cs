using Branef.BRPlantao.Application.Reports.Contracts;
using Branef.BRPlantao.Domain.Reports.Events;
using Conecti.Cqrs.Events;

namespace Branef.BRPlantao.Application.Reports.EventHandlers;

public class ExportRequestCreatedEventHandler(IExportJobDispatcher dispatcher)
    : IEventHandler<ExportRequestCreatedEvent>
{
    private readonly IExportJobDispatcher _dispatcher = dispatcher;

    public Task HandleAsync(ExportRequestCreatedEvent @event)
    {
        _dispatcher.Enqueue(@event.ExportRequestId);
        return Task.CompletedTask;
    }
}
