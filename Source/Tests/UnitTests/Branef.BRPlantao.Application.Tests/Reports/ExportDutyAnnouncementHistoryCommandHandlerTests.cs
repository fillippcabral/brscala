using Branef.BRPlantao.Application.Reports.CommandHandlers;
using Branef.BRPlantao.Application.Reports.QueryHandlers;
using Branef.BRPlantao.Domain.Reports;
using Branef.BRPlantao.Domain.Reports.Events;
using Conecti.Cqrs.Events;
using Conecti.Data;
using FluentAssertions;
using Moq;

namespace Branef.BRPlantao.Application.Tests.Reports;

public class ExportDutyAnnouncementHistoryCommandHandlerTests
{
    private readonly Mock<IExportRequestRepository> _exportRequestRepoMock;
    private readonly Mock<IEventBus> _eventBusMock;
    private readonly Mock<IUnitOfWorkFactory> _unitOfWorkFactoryMock;
    private readonly ExportDutyAnnouncementHistoryCommandHandler _handler;

    public ExportDutyAnnouncementHistoryCommandHandlerTests()
    {
        _exportRequestRepoMock = new Mock<IExportRequestRepository>();
        _eventBusMock = new Mock<IEventBus>();
        _unitOfWorkFactoryMock = new Mock<IUnitOfWorkFactory>();
        _unitOfWorkFactoryMock.Setup(u => u.Get(true, null)).Returns(Mock.Of<IUnitOfWork>());

        _handler = new ExportDutyAnnouncementHistoryCommandHandler(
            _exportRequestRepoMock.Object,
            _eventBusMock.Object,
            _unitOfWorkFactoryMock.Object
        );
    }

    [Fact]
    public async Task HandleAsync_ShouldPersistExportRequest()
    {
        // Arrange
        var command = new ExportDutyAnnouncementHistoryCommand
        {
            InstitutionId = Guid.NewGuid(),
            Month = 3,
            Year = 2026,
            RequestUserAuthenticatorId = "user-123"
        };

        // Act
        await _handler.HandleAsync(command);

        // Assert
        _exportRequestRepoMock.Verify(
            r => r.AddAsync(It.Is<ExportRequest>(e =>
                e.InstitutionId == command.InstitutionId &&
                e.RequestUserAuthenticatorId == command.RequestUserAuthenticatorId &&
                e.QueryTypeName == nameof(ExportDutyAnnouncementHistoryQuery))),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_ShouldPublishExportRequestCreatedEvent()
    {
        // Arrange
        var command = new ExportDutyAnnouncementHistoryCommand
        {
            InstitutionId = Guid.NewGuid(),
            Month = 3,
            Year = 2026,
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

        var command = new ExportDutyAnnouncementHistoryCommand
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
        var command = new ExportDutyAnnouncementHistoryCommand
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
