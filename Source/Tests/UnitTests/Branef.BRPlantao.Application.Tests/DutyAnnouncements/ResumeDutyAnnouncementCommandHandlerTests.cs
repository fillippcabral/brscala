using Branef.BRPlantao.Application.DutyAnnouncements.CommandHandlers;
using Branef.BRPlantao.Domain.DutyAnnouncements;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Common.Exceptions;
using Conecti.Data;
using FluentAssertions;
using Moq;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Application.Tests.DutyAnnouncements;

public class ResumeDutyAnnouncementCommandHandlerTests
{
    private readonly Mock<IDutyAnnouncementRepository> _dutyAnnouncementRepositoryMock;
    private readonly Mock<IUnitOfWorkFactory> _unitOfWorkFactoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly ResumeDutyAnnouncementCommandHandler _handler;

    public ResumeDutyAnnouncementCommandHandlerTests()
    {
        _dutyAnnouncementRepositoryMock = new Mock<IDutyAnnouncementRepository>();
        _unitOfWorkFactoryMock = new Mock<IUnitOfWorkFactory>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();

        _unitOfWorkFactoryMock.Setup(x => x.Get(true, null)).Returns(_unitOfWorkMock.Object);

        _handler = new ResumeDutyAnnouncementCommandHandler(
            _dutyAnnouncementRepositoryMock.Object,
            _unitOfWorkFactoryMock.Object);
    }

    [Fact]
    public async Task HandleAsync_WithValidData_ShouldResumeAnnouncement()
    {
        // Arrange
        var announcement = CreatePausedAnnouncement();
        var command = new ResumeDutyAnnouncementCommand()
        {
            Id = announcement.Id
        };

        _dutyAnnouncementRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<DutyAnnouncement, bool>>>(), null))
            .ReturnsAsync(announcement);

        // Act
        await _handler.HandleAsync(command);

        // Assert
        announcement.IsPaused.Should().BeFalse();
        _dutyAnnouncementRepositoryMock.Verify(r => r.UpdateAsync(announcement), Times.Once);
        _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WhenAnnouncementNotFound_ShouldThrowNotFoundException()
    {
        // Arrange
        var command = new ResumeDutyAnnouncementCommand()
        {
            Id = Guid.NewGuid()
        };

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
    public async Task HandleAsync_WhenAnnouncementIsNotPaused_ShouldNotChangeState()
    {
        // Arrange
        var announcement = CreateOpenAnnouncement();
        var command = new ResumeDutyAnnouncementCommand()
        {
            Id = announcement.Id
        };

        _dutyAnnouncementRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<DutyAnnouncement, bool>>>(), null))
            .ReturnsAsync(announcement);

        // Act
        await _handler.HandleAsync(command);

        // Assert
        announcement.IsPaused.Should().BeFalse();
        _dutyAnnouncementRepositoryMock.Verify(r => r.UpdateAsync(announcement), Times.Once);
        _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WhenClosingDateHasPassed_ShouldThrowBusinessException()
    {
        // Arrange
        var announcement = CreatePausedAnnouncementWithPastClosingDate();
        var command = new ResumeDutyAnnouncementCommand() { Id = announcement.Id};

        _dutyAnnouncementRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<DutyAnnouncement, bool>>>(), null))
            .ReturnsAsync(announcement);

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("Não é possível retomar anúncio após data de fechamento");
    }

    private static DutyAnnouncement CreateOpenAnnouncement()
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

    private static DutyAnnouncement CreatePausedAnnouncement()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(7),
            DateTime.UtcNow.AddDays(5),
            "Plantão disponível",
            false);
        announcement.Pause();
        return announcement;
    }

    private static DutyAnnouncement CreatePausedAnnouncementWithPastClosingDate()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(7),
            DateTime.UtcNow.AddDays(-1), // Closing date in the past
            "Plantão disponível",
            false);
        announcement.Pause();
        return announcement;
    }
}
