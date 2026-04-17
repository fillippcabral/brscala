using Branef.BRPlantao.Application.DutyAnnouncements.CommandHandlers;
using Branef.BRPlantao.Domain.DutyAnnouncements;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Data;
using FluentAssertions;
using Moq;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Application.Tests.DutyAnnouncements;

public class RemoveDutyAnnouncementCommandHandlerTests
{
    private readonly Mock<IDutyAnnouncementRepository> _dutyAnnouncementRepositoryMock;
    private readonly Mock<IUnitOfWorkFactory> _unitOfWorkFactoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly RemoveDutyAnnouncementCommandHandler _handler;

    public RemoveDutyAnnouncementCommandHandlerTests()
    {
        _dutyAnnouncementRepositoryMock = new Mock<IDutyAnnouncementRepository>();
        _unitOfWorkFactoryMock = new Mock<IUnitOfWorkFactory>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();

        _unitOfWorkFactoryMock.Setup(x => x.Get(true, null)).Returns(_unitOfWorkMock.Object);

        _handler = new RemoveDutyAnnouncementCommandHandler(
            _dutyAnnouncementRepositoryMock.Object,
            _unitOfWorkFactoryMock.Object);
    }

    [Fact]
    public async Task HandleAsync_WithValidData_ShouldRemoveAnnouncement()
    {
        // Arrange
        var announcement = CreateAnnouncement();
        var command = new RemoveDutyAnnouncementCommand(announcement.Id);

        _dutyAnnouncementRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<DutyAnnouncement, bool>>>(), null))
            .ReturnsAsync(announcement);

        // Act
        await _handler.HandleAsync(command);

        // Assert
        announcement.DeletedOn.Should().NotBeNull();
        announcement.DeletedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        _dutyAnnouncementRepositoryMock.Verify(r => r.UpdateAsync(announcement), Times.Once);
        _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WhenAnnouncementNotFound_ShouldThrowNotFoundException()
    {
        // Arrange
        var command = new RemoveDutyAnnouncementCommand(Guid.NewGuid());

        _dutyAnnouncementRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<DutyAnnouncement, bool>>>(), null))
            .ReturnsAsync((DutyAnnouncement)null!);

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Anúncio não encontrado.");
    }

    [Fact]
    public async Task HandleAsync_ShouldSoftDeleteAnnouncement()
    {
        // Arrange
        var announcement = CreateAnnouncement();
        var command = new RemoveDutyAnnouncementCommand(announcement.Id);

        _dutyAnnouncementRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<DutyAnnouncement, bool>>>(), null))
            .ReturnsAsync(announcement);

        // Act
        await _handler.HandleAsync(command);

        // Assert
        announcement.DeletedOn.Should().NotBeNull();
        _dutyAnnouncementRepositoryMock.Verify(r => r.UpdateAsync(announcement), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WhenAnnouncementIsPaused_ShouldStillRemove()
    {
        // Arrange
        var announcement = CreateAnnouncement();
        announcement.Pause();
        var command = new RemoveDutyAnnouncementCommand(announcement.Id);

        _dutyAnnouncementRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<DutyAnnouncement, bool>>>(), null))
            .ReturnsAsync(announcement);

        // Act
        await _handler.HandleAsync(command);

        // Assert
        announcement.DeletedOn.Should().NotBeNull();
        _dutyAnnouncementRepositoryMock.Verify(r => r.UpdateAsync(announcement), Times.Once);
        _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WhenAnnouncementIsClosed_ShouldStillRemove()
    {
        // Arrange
        var announcement = CreateAnnouncement();
        announcement.Close();
        var command = new RemoveDutyAnnouncementCommand(announcement.Id);

        _dutyAnnouncementRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<DutyAnnouncement, bool>>>(), null))
            .ReturnsAsync(announcement);

        // Act
        await _handler.HandleAsync(command);

        // Assert
        announcement.DeletedOn.Should().NotBeNull();
        _dutyAnnouncementRepositoryMock.Verify(r => r.UpdateAsync(announcement), Times.Once);
        _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
    }

    private static DutyAnnouncement CreateAnnouncement()
    {
        return DutyAnnouncement.CreatePublic(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(7),
            DateTime.UtcNow.AddDays(5),
            "Plantão disponível",
            false);
    }
}
