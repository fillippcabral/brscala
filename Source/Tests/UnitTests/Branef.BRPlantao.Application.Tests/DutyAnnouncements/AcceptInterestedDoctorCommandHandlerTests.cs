using Branef.BRPlantao.Application.DutyAnnouncements.CommandHandlers;
using Branef.BRPlantao.Domain.DutyAnnouncements;
using Branef.BRPlantao.Domain.DutyAnnouncements.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Events;
using Conecti.Data;
using FluentAssertions;
using Moq;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Application.Tests.DutyAnnouncements;

public class AcceptInterestedDoctorCommandHandlerTests
{
    private readonly Mock<IDutyAnnouncementRepository> _dutyAnnouncementRepositoryMock;
    private readonly Mock<IUnitOfWorkFactory> _unitOfWorkFactoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IEventBus> _eventBus;
    private readonly AcceptInterestedDoctorCommandHandler _handler;

    public AcceptInterestedDoctorCommandHandlerTests()
    {
        _dutyAnnouncementRepositoryMock = new Mock<IDutyAnnouncementRepository>();
        _unitOfWorkFactoryMock = new Mock<IUnitOfWorkFactory>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _eventBus = new Mock<IEventBus>();

        _unitOfWorkFactoryMock.Setup(x => x.Get(true, null)).Returns(_unitOfWorkMock.Object);

        _handler = new AcceptInterestedDoctorCommandHandler(
            _dutyAnnouncementRepositoryMock.Object,
            _unitOfWorkFactoryMock.Object,
            _eventBus.Object);
    }

    [Fact]
    public async Task HandleAsync_WithValidData_ShouldAcceptInterestedDoctor()
    {
        // Arrange
        var announcement = CreatePublicPendingApprovalAnnouncement();
        var command = new AcceptInterestedDoctorCommand()
        {
            Id = announcement.Id,
            DutyApplicationId = Guid.NewGuid(),
            ShouldAffiliateDoctor = true
        };

        _dutyAnnouncementRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<DutyAnnouncement, bool>>>(), null))
            .ReturnsAsync(announcement);

        // Act
        await _handler.HandleAsync(command);

        // Assert
        announcement.Status.Should().Be(DutyAnnouncementStatusEnum.Closed);
        _dutyAnnouncementRepositoryMock.Verify(r => r.UpdateAsync(announcement), Times.Once);
        _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WhenAnnouncementNotFound_ShouldThrowNotFoundException()
    {
        // Arrange
        var command = new AcceptInterestedDoctorCommand()
        {
            Id = Guid.NewGuid(),
            DutyApplicationId = Guid.NewGuid(),
            ShouldAffiliateDoctor = true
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
    public async Task HandleAsync_WhenAnnouncementIsNotPublic_ShouldThrowBusinessException()
    {
        // Arrange
        var announcement = CreateSpecificDoctorAnnouncement();
        var command = new AcceptInterestedDoctorCommand() { Id = announcement.Id, DutyApplicationId = Guid.NewGuid(), ShouldAffiliateDoctor = true };

        _dutyAnnouncementRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<DutyAnnouncement, bool>>>(), null))
            .ReturnsAsync(announcement);

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("Esta operação é válida apenas para anúncios públicos");
    }

    [Fact]
    public async Task HandleAsync_WhenAnnouncementIsNotPendingApproval_ShouldThrowBusinessException()
    {
        // Arrange
        var announcement = CreateOpenAnnouncement();
        var command = new AcceptInterestedDoctorCommand() { Id = announcement.Id, DutyApplicationId = Guid.NewGuid(), ShouldAffiliateDoctor = true };

        _dutyAnnouncementRepositoryMock
            .Setup(r => r.GetByAsync(It.IsAny<Expression<Func<DutyAnnouncement, bool>>>(), null))
            .ReturnsAsync(announcement);

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<BusinessException>();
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

    private static DutyAnnouncement CreatePublicPendingApprovalAnnouncement()
    {
        var announcement = CreateOpenAnnouncement();
        var statusProperty = typeof(DutyAnnouncement).GetProperty(nameof(DutyAnnouncement.Status));
        statusProperty!.SetValue(announcement, DutyAnnouncementStatusEnum.PendingApproval);
        return announcement;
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
