using Branef.BRPlantao.Application.DutyAnnouncements.CommandHandlers;
using Branef.BRPlantao.Domain.DutyAnnouncements;
using Branef.BRPlantao.Domain.DutyAnnouncements.Entities;
using Branef.BRPlantao.Domain.DutyAnnouncements.Enums;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Common.Exceptions;
using Conecti.Data;
using FluentAssertions;
using Moq;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Application.Tests.DutyAnnouncements;

public class RemoveDutyApplicationCommandHandlerTests
{
    private readonly Mock<IDutyAnnouncementRepository> _dutyAnnouncementRepositoryMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IUnitOfWorkFactory> _unitOfWorkFactoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly RemoveDutyApplicationCommandHandler _handler;

    public RemoveDutyApplicationCommandHandlerTests()
    {
        _dutyAnnouncementRepositoryMock = new Mock<IDutyAnnouncementRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _unitOfWorkFactoryMock = new Mock<IUnitOfWorkFactory>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();

        _unitOfWorkFactoryMock.Setup(x => x.Get(true, null)).Returns(_unitOfWorkMock.Object);

        _handler = new RemoveDutyApplicationCommandHandler(
            _unitOfWorkFactoryMock.Object,
            _userRepositoryMock.Object,
            _dutyAnnouncementRepositoryMock.Object);
    }

    [Fact]
    public async Task HandleAsync_WithValidData_ShouldRemoveDutyApplication()
    {
        // Arrange
        var user = CreateUser();
        var announcement = CreateAnnouncementWithPendingApplication(user.Id);
        var application = announcement.Applications!.First();
        var command = new RemoveDutyApplicationCommand(application.Id, announcement.Id, user.AutenticatorId!);

        SetupMocks(announcement, user);

        // Act
        await _handler.HandleAsync(command);

        // Assert
        application.DeletedOn.Should().NotBeNull();
        _dutyAnnouncementRepositoryMock.Verify(r => r.UpdateAsync(announcement), Times.Once);
        _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WhenAnnouncementNotFound_ShouldThrowNotFoundException()
    {
        // Arrange
        var command = new RemoveDutyApplicationCommand(Guid.NewGuid(), Guid.NewGuid(), "auth-123");

        _dutyAnnouncementRepositoryMock
            .Setup(r => r.GetByAsync(
                It.IsAny<Expression<Func<DutyAnnouncement, bool>>>(),
                It.IsAny<List<Expression<Func<DutyAnnouncement, object>>>>()))
            .ReturnsAsync((DutyAnnouncement)null!);

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Anúncio não encontrado.");
    }

    [Fact]
    public async Task HandleAsync_WhenUserNotFound_ShouldThrowNotFoundException()
    {
        // Arrange
        var user = CreateUser();
        var announcement = CreateAnnouncementWithPendingApplication(user.Id);
        var application = announcement.Applications!.First();
        var command = new RemoveDutyApplicationCommand(application.Id, announcement.Id, "non-existent-auth");

        _dutyAnnouncementRepositoryMock
            .Setup(r => r.GetByAsync(
                It.IsAny<Expression<Func<DutyAnnouncement, bool>>>(),
                It.IsAny<List<Expression<Func<DutyAnnouncement, object>>>>()))
            .ReturnsAsync(announcement);

        _userRepositoryMock
            .Setup(r => r.GetUserByAutenticatorId(It.IsAny<string>()))
            .ReturnsAsync((User)null!);

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Usuário não encontrado.");
    }

    [Fact]
    public async Task HandleAsync_WhenApplicationNotFound_ShouldThrowNotFoundException()
    {
        // Arrange
        var user = CreateUser();
        var announcement = CreateAnnouncementWithPendingApplication(user.Id);
        var command = new RemoveDutyApplicationCommand(Guid.NewGuid(), announcement.Id, user.AutenticatorId!);

        SetupMocks(announcement, user);

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Candidatura não encontrada.");
    }

    [Fact]
    public async Task HandleAsync_WhenAnnouncementHasNoApplications_ShouldThrowBusinessException()
    {
        // Arrange
        var user = CreateUser();
        var announcement = CreateAnnouncementWithoutApplications();
        var command = new RemoveDutyApplicationCommand(Guid.NewGuid(), announcement.Id, user.AutenticatorId!);

        _dutyAnnouncementRepositoryMock
            .Setup(r => r.GetByAsync(
                It.IsAny<Expression<Func<DutyAnnouncement, bool>>>(),
                It.IsAny<List<Expression<Func<DutyAnnouncement, object>>>>()))
            .ReturnsAsync(announcement);

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("Anúncio não possui nenhuma candidatura.");
    }

    [Fact]
    public async Task HandleAsync_WhenApplicationIsApproved_ShouldThrowNotFoundException()
    {
        // Arrange
        var user = CreateUser();
        var announcement = CreateAnnouncementWithApprovedApplication(user.Id);
        var application = announcement.Applications!.First();
        var command = new RemoveDutyApplicationCommand(application.Id, announcement.Id, user.AutenticatorId!);

        SetupMocks(announcement, user);

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("Anúncio não possui candidatura pendente.");
    }

    [Fact]
    public async Task HandleAsync_WhenApplicationBelongsToDifferentUser_ShouldThrowNotFoundException()
    {
        // Arrange
        var applicationOwner = CreateUser("owner-id", "owner-auth");
        var differentUser = CreateUser("different-id", "different-auth");
        var announcement = CreateAnnouncementWithPendingApplication(applicationOwner.Id);
        var application = announcement.Applications!.First();
        var command = new RemoveDutyApplicationCommand(application.Id, announcement.Id, differentUser.AutenticatorId!);

        _dutyAnnouncementRepositoryMock
            .Setup(r => r.GetByAsync(
                It.IsAny<Expression<Func<DutyAnnouncement, bool>>>(),
                It.IsAny<List<Expression<Func<DutyAnnouncement, object>>>>()))
            .ReturnsAsync(announcement);

        _userRepositoryMock
            .Setup(r => r.GetUserByAutenticatorId(differentUser.AutenticatorId!))
            .ReturnsAsync(differentUser);

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Candidatura não encontrada.");
    }

    [Fact]
    public async Task HandleAsync_WhenApplicationIsDeleted_ShouldThrowNotFoundException()
    {
        // Arrange
        var user = CreateUser();
        var announcement = CreateAnnouncementWithDeletedApplication(user.Id);
        var application = announcement.Applications!.First();
        var command = new RemoveDutyApplicationCommand(application.Id, announcement.Id, user.AutenticatorId!);

        SetupMocks(announcement, user);

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Candidatura não encontrada.");
    }

    private static User CreateUser(string? id = null, string? autenticatorId = null)
    {
        var user = new User(
            "Test User",
            "test@test.com",
            autenticatorId ?? "auth-123",
            UserTypeEnum.Doctor,
            "11999999999",
            "12345678900");

        if (id != null)
        {
            var idProperty = typeof(User).BaseType!.GetProperty(nameof(User.Id));
            idProperty!.SetValue(user, id);
        }

        return user;
    }

    private static DutyAnnouncement CreateAnnouncementWithPendingApplication(string doctorId)
    {
        var announcement = DutyAnnouncement.CreatePublic(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(7),
            DateTime.UtcNow.AddDays(5),
            "Plantão disponível",
            false);

        var application = new DutyApplication(announcement.Id, doctorId, false);
        announcement.AddApplication(application);

        return announcement;
    }

    private static DutyAnnouncement CreateAnnouncementWithApprovedApplication(string doctorId)
    {
        var announcement = DutyAnnouncement.CreatePublic(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(7),
            DateTime.UtcNow.AddDays(5),
            "Plantão disponível",
            false);

        var application = new DutyApplication(announcement.Id, doctorId, true);
        announcement.AddApplication(application);

        return announcement;
    }

    private static DutyAnnouncement CreateAnnouncementWithDeletedApplication(string doctorId)
    {
        var announcement = DutyAnnouncement.CreatePublic(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(7),
            DateTime.UtcNow.AddDays(5),
            "Plantão disponível",
            false);

        var application = new DutyApplication(announcement.Id, doctorId, false);
        application.Delete();
        announcement.AddApplication(application);

        return announcement;
    }

    private static DutyAnnouncement CreateAnnouncementWithoutApplications()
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

    private void SetupMocks(DutyAnnouncement announcement, User user)
    {
        _dutyAnnouncementRepositoryMock
            .Setup(r => r.GetByAsync(
                It.IsAny<Expression<Func<DutyAnnouncement, bool>>>(),
                It.IsAny<List<Expression<Func<DutyAnnouncement, object>>>>()))
            .ReturnsAsync(announcement);

        _userRepositoryMock
            .Setup(r => r.GetUserByAutenticatorId(user.AutenticatorId!))
            .ReturnsAsync(user);
    }
}
