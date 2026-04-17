using Branef.BRPlantao.Application.Users.CommandHandlers;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.Integration.Keycloak.Services;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Common.Exceptions;
using FluentAssertions;
using Moq;

namespace Branef.BRPlantao.Application.Tests.Users;

public class ChangeMyPasswordCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<ISessiongKeycloakService> _sessionKeycloakServiceMock;
    private readonly Mock<IResetUserPasswordKeycloakService> _resetUserPasswordKeycloakServiceMock;
    private readonly ChangeMyPasswordCommandHandler _handler;

    public ChangeMyPasswordCommandHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _sessionKeycloakServiceMock = new Mock<ISessiongKeycloakService>();
        _resetUserPasswordKeycloakServiceMock = new Mock<IResetUserPasswordKeycloakService>();

        _handler = new ChangeMyPasswordCommandHandler(
            _userRepositoryMock.Object,
            _sessionKeycloakServiceMock.Object,
            _resetUserPasswordKeycloakServiceMock.Object
        );
    }

    [Fact]
    public async Task HandleAsync_WhenIdIsNull_ShouldThrowBusinessException()
    {
        // Arrange
        var command = new ChangeMyPasswordCommand
        {
            Id = null,
            CurrentPassword = "current123",
            NewPassword = "new123"
        };

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("Necessário informar o Id do usuário.");

        _userRepositoryMock.Verify(r => r.GetUserByAutenticatorId(It.IsAny<string>()), Times.Never);
        _resetUserPasswordKeycloakServiceMock.Verify(
            s => s.ResetPasswordAsync(It.IsAny<ResetUserPasswordKeycloakRequest>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_WhenIdIsEmpty_ShouldThrowBusinessException()
    {
        // Arrange
        var command = new ChangeMyPasswordCommand
        {
            Id = string.Empty,
            CurrentPassword = "current123",
            NewPassword = "new123"
        };

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("Necessário informar o Id do usuário.");

        _userRepositoryMock.Verify(r => r.GetUserByAutenticatorId(It.IsAny<string>()), Times.Never);
        _resetUserPasswordKeycloakServiceMock.Verify(
            s => s.ResetPasswordAsync(It.IsAny<ResetUserPasswordKeycloakRequest>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_WhenUserNotFoundInRepository_ShouldThrowNotFoundException()
    {
        // Arrange
        _userRepositoryMock
            .Setup(r => r.GetUserByAutenticatorId(It.IsAny<string>()))
            .ReturnsAsync((User)null!);

        var command = new ChangeMyPasswordCommand
        {
            Id = "keycloak-user-id",
            CurrentPassword = "current123",
            NewPassword = "new123"
        };

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Usuário não encontrado.");

        _sessionKeycloakServiceMock.Verify(
            s => s.LoginAsync(It.IsAny<LoginKeycloakRequest>()), Times.Never);
        _resetUserPasswordKeycloakServiceMock.Verify(
            s => s.ResetPasswordAsync(It.IsAny<ResetUserPasswordKeycloakRequest>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_WhenCurrentPasswordIsInvalid_ShouldThrowUnauthorizedExceptionAndNotCallResetPassword()
    {
        // Arrange
        var autenticatorId = "keycloak-user-id";
        var user = CreateUserBackoffice(autenticatorId);

        _userRepositoryMock
            .Setup(r => r.GetUserByAutenticatorId(autenticatorId))
            .ReturnsAsync(user);

        _sessionKeycloakServiceMock
            .Setup(s => s.LoginAsync(It.IsAny<LoginKeycloakRequest>()))
            .ThrowsAsync(new Exception("Invalid credentials"));

        var command = new ChangeMyPasswordCommand
        {
            Id = autenticatorId,
            CurrentPassword = "wrong-password",
            NewPassword = "new123"
        };

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<UnauthorizedException>()
            .WithMessage("Senha atual inválida.");

        _resetUserPasswordKeycloakServiceMock.Verify(
            s => s.ResetPasswordAsync(It.IsAny<ResetUserPasswordKeycloakRequest>()), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_WithValidData_ShouldCallResetPasswordWithCorrectParameters()
    {
        // Arrange
        var autenticatorId = "keycloak-user-id";
        var newPassword = "newSecurePassword123";
        var user = CreateUserBackoffice(autenticatorId);

        _userRepositoryMock
            .Setup(r => r.GetUserByAutenticatorId(autenticatorId))
            .ReturnsAsync(user);

        _sessionKeycloakServiceMock
            .Setup(s => s.LoginAsync(It.IsAny<LoginKeycloakRequest>()))
            .ReturnsAsync(new SessiongKeycloakResponse());

        _resetUserPasswordKeycloakServiceMock
            .Setup(s => s.ResetPasswordAsync(It.IsAny<ResetUserPasswordKeycloakRequest>()))
            .Returns(Task.CompletedTask);

        var command = new ChangeMyPasswordCommand
        {
            Id = autenticatorId,
            CurrentPassword = "current123",
            NewPassword = newPassword
        };

        // Act
        await _handler.HandleAsync(command);

        // Assert
        _resetUserPasswordKeycloakServiceMock.Verify(
            s => s.ResetPasswordAsync(It.Is<ResetUserPasswordKeycloakRequest>(r =>
                r.UserId == autenticatorId &&
                r.NewPassword == newPassword)),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WithValidData_ShouldValidateCurrentPasswordWithUserEmail()
    {
        // Arrange
        var autenticatorId = "keycloak-user-id";
        var expectedEmail = "user@example.com";
        var currentPassword = "current123";
        var user = CreateUserBackoffice(autenticatorId, expectedEmail);

        _userRepositoryMock
            .Setup(r => r.GetUserByAutenticatorId(autenticatorId))
            .ReturnsAsync(user);

        _sessionKeycloakServiceMock
            .Setup(s => s.LoginAsync(It.IsAny<LoginKeycloakRequest>()))
            .ReturnsAsync(new SessiongKeycloakResponse());

        _resetUserPasswordKeycloakServiceMock
            .Setup(s => s.ResetPasswordAsync(It.IsAny<ResetUserPasswordKeycloakRequest>()))
            .Returns(Task.CompletedTask);

        var command = new ChangeMyPasswordCommand
        {
            Id = autenticatorId,
            CurrentPassword = currentPassword,
            NewPassword = "newPassword123"
        };

        // Act
        await _handler.HandleAsync(command);

        // Assert
        _sessionKeycloakServiceMock.Verify(
            s => s.LoginAsync(It.Is<LoginKeycloakRequest>(r =>
                r.Username == expectedEmail &&
                r.Password == currentPassword)),
            Times.Once);
    }

    private static UserBackoffice CreateUserBackoffice(string autenticatorId, string? email = null)
        => new UserBackoffice(false, "Test User", email ?? "test@example.com", UserTypeEnum.BackOffice, "11999999999", autenticatorId);
}
