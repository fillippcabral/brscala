using Branef.BRPlantao.Application.Reports.Contracts;
using Branef.BRPlantao.Application.Reports.EventHandlers;
using Branef.BRPlantao.Domain.Reports.Events;
using Moq;

namespace Branef.BRPlantao.Application.Tests.Reports;

public class ExportRequestCreatedEventHandlerTests
{
    private readonly Mock<IExportJobDispatcher> _dispatcherMock;
    private readonly ExportRequestCreatedEventHandler _handler;

    public ExportRequestCreatedEventHandlerTests()
    {
        _dispatcherMock = new Mock<IExportJobDispatcher>();
        _handler = new ExportRequestCreatedEventHandler(_dispatcherMock.Object);
    }

    [Fact]
    public async Task HandleAsync_ShouldEnqueueJobWithCorrectExportRequestId()
    {
        // Arrange
        var exportRequestId = Guid.NewGuid();
        var @event = new ExportRequestCreatedEvent(exportRequestId);

        // Act
        await _handler.HandleAsync(@event);

        // Assert
        _dispatcherMock.Verify(
            d => d.Enqueue(exportRequestId),
            Times.Once);
    }
}
