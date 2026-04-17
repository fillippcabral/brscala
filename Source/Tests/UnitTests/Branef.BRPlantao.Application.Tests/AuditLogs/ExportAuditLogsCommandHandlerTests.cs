using Branef.BRPlantao.Application.AuditLogs;
using Branef.BRPlantao.Application.AuditLogs.CommandHandlers;
using Branef.BRPlantao.Domain.Reports;
using Branef.BRPlantao.Domain.Reports.Events;
using Conecti.Cqrs.Events;
using Conecti.Data;
using FluentAssertions;
using Moq;

namespace Branef.BRPlantao.Application.Tests.AuditLogs;

public class ExportAuditLogsCommandHandlerTests
{
    private readonly Mock<IExportRequestRepository> _exportRequestRepoMock;
    private readonly Mock<IEventBus> _eventBusMock;
    private readonly Mock<IUnitOfWorkFactory> _unitOfWorkFactoryMock;
    private readonly ExportAuditLogsCommandHandler _handler;

    public ExportAuditLogsCommandHandlerTests()
    {
        _exportRequestRepoMock = new Mock<IExportRequestRepository>();
        _eventBusMock = new Mock<IEventBus>();
        _unitOfWorkFactoryMock = new Mock<IUnitOfWorkFactory>();
        _unitOfWorkFactoryMock.Setup(u => u.Get(true, null)).Returns(Mock.Of<IUnitOfWork>());

        _handler = new ExportAuditLogsCommandHandler(
            _exportRequestRepoMock.Object,
            _eventBusMock.Object,
            _unitOfWorkFactoryMock.Object
        );
    }

    [Fact]
    public async Task HandleAsync_ShouldPersistExportRequest()
    {
        // Arrange
        var command = new ExportAuditLogsCommand
        {
            InstitutionId = Guid.NewGuid(),
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 3, 31),
            RequestUserAuthenticatorId = "user-123"
        };

        // Act
        await _handler.HandleAsync(command);

        // Assert
        _exportRequestRepoMock.Verify(
            r => r.AddAsync(It.Is<ExportRequest>(e =>
                e.InstitutionId == command.InstitutionId &&
                e.RequestUserAuthenticatorId == command.RequestUserAuthenticatorId &&
                e.QueryTypeName == nameof(ExportAuditLogsQuery))),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_ShouldPublishExportRequestCreatedEvent()
    {
        // Arrange
        var command = new ExportAuditLogsCommand
        {
            InstitutionId = Guid.NewGuid(),
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 3, 31),
            RequestUserAuthenticatorId = "user-456"
        };

        // Act
        await _handler.HandleAsync(command);

        // Assert
        _eventBusMock.Verify(
            b => b.PublishAsync(It.Is<ExportRequestCreatedEvent>(e =>
                e.ExportRequestId != Guid.Empty), default),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_ShouldPublishEventAfterPersistence()
    {
        // Arrange
        var callOrder = new List<string>();

        var command = new ExportAuditLogsCommand
        {
            InstitutionId = Guid.NewGuid(),
            RequestUserAuthenticatorId = "user-789"
        };

        _exportRequestRepoMock
            .Setup(r => r.AddAsync(It.IsAny<ExportRequest>()))
            .Callback(() => callOrder.Add("AddAsync"))
            .ReturnsAsync(new object());

        _eventBusMock
            .Setup(b => b.PublishAsync(It.IsAny<ExportRequestCreatedEvent>(), default))
            .Callback(() => callOrder.Add("PublishAsync"))
            .Returns(Task.CompletedTask);

        // Act
        await _handler.HandleAsync(command);

        // Assert
        callOrder.Should().ContainInOrder("AddAsync", "PublishAsync");
    }

    [Fact]
    public async Task HandleAsync_ShouldSetCommandIdWithExportRequestId()
    {
        // Arrange
        var command = new ExportAuditLogsCommand
        {
            InstitutionId = Guid.NewGuid(),
            RequestUserAuthenticatorId = "user-101"
        };

        // Act
        await _handler.HandleAsync(command);

        // Assert
        command.Id.Should().NotBeEmpty();
    }
}
