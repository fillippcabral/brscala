using Branef.BRPlantao.Application.DutyAnnouncements.CommandHandlers;
using Branef.BRPlantao.Domain.DutyAnnouncements;
using Branef.BRPlantao.Domain.DutyAnnouncements.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Common.Exceptions;
using Conecti.Data;
using FluentAssertions;
using Moq;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Application.Tests.DutyAnnouncements;

public class PauseDutyAnnouncementCommandHandlerTests
{
    private readonly Mock<IDutyAnnouncementRepository> _dutyAnnouncementRepositoryMock;
    private readonly Mock<IUnitOfWorkFactory> _unitOfWorkFactoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly PauseDutyAnnouncementCommandHandler _handler;

    public PauseDutyAnnouncementCommandHandlerTests()
    {
        _dutyAnnouncementRepositoryMock = new Mock<IDutyAnnouncementRepository>();
        _unitOfWorkFactoryMock = new Mock<IUnitOfWorkFactory>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();

        _unitOfWorkFactoryMock.Setup(x => x.Get(true, null)).Returns(_unitOfWorkMock.Object);

        _handler = new PauseDutyAnnouncementCommandHandler(
            _dutyAnnouncementRepositoryMock.Object,
            _unitOfWorkFactoryMock.Object);
    }

    [Fact]
    public async Task HandleAsync_WithValidData_ShouldPauseAnnouncement()
    {
        // Arrange
        var announcement = CreateOpenAnnouncement();
        var command = new PauseDutyAnnouncementCommand()
        {
            Id = announcement.Id
        };

        _dutyAnnouncementRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<DutyAnnouncement, bool>>>(), null))
            .ReturnsAsync(announcement);

        // Act
        await _handler.HandleAsync(command);

        // Assert
        announcement.IsPaused.Should().BeTrue();
        _dutyAnnouncementRepositoryMock.Verify(r => r.UpdateAsync(announcement), Times.Once);
        _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WhenAnnouncementNotFound_ShouldThrowNotFoundException()
    {
        // Arrange
        var command = new PauseDutyAnnouncementCommand()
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
    public async Task HandleAsync_WhenAnnouncementIsClosed_ShouldThrowBusinessException()
    {
        // Arrange
        var announcement = CreateOpenAnnouncement();
        announcement.Close();
        var command = new PauseDutyAnnouncementCommand() { Id = announcement.Id };

        _dutyAnnouncementRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<DutyAnnouncement, bool>>>(), null))
            .ReturnsAsync(announcement);

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("Operação não permitida. Anúncio está com status 'Encerrado'");
    }

    [Fact]
    public async Task HandleAsync_WhenAnnouncementIsPendingUserToAccept_ShouldThrowBusinessException()
    {
        // Arrange
        var announcement = CreateSpecificDoctorAnnouncement();
        var command = new PauseDutyAnnouncementCommand() { Id = announcement.Id };

        _dutyAnnouncementRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<DutyAnnouncement, bool>>>(), null))
            .ReturnsAsync(announcement);

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("Operação não permitida. Anúncio está com status 'Aguardando profissional aceitar'");
    }

    [Fact]
    public async Task HandleAsync_WhenAnnouncementIsAlreadyPaused_ShouldNotCallUpdate()
    {
        // Arrange
        var announcement = CreateOpenAnnouncement();
        announcement.Pause();
        var command = new PauseDutyAnnouncementCommand() { Id = announcement.Id };

        _dutyAnnouncementRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<DutyAnnouncement, bool>>>(), null))
            .ReturnsAsync(announcement);

        // Act
        await _handler.HandleAsync(command);

        // Assert
        announcement.IsPaused.Should().BeTrue();
        _dutyAnnouncementRepositoryMock.Verify(r => r.UpdateAsync(announcement), Times.Once);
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

    private static DutyAnnouncement CreateSpecificDoctorAnnouncement()
    {
        return DutyAnnouncement.CreateForSpecificDoctor(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(7),
            DateTime.UtcNow.AddDays(5),
            "Plantão disponível",
            false,
            "doctor-123");
    }
}
