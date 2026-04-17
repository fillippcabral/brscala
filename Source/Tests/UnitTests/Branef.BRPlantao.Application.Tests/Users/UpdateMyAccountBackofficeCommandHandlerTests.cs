using Branef.BRPlantao.Application.Users.CommandHandlers;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.Integration.Keycloak.Dtos;
using Branef.BRPlantao.Integration.Keycloak.Services;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Common.Exceptions;
using Conecti.Data;
using FluentAssertions;
using Moq;

namespace Branef.BRPlantao.Application.Tests.Users;

public class UpdateMyAccountBackofficeCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IUnitOfWorkFactory> _unitOfWorkFactoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IUpdateUserKeycloakService> _updateUserKeycloakServiceMock;
    private readonly UpdateMyAccountBackofficeCommandHandler _handler;

    public UpdateMyAccountBackofficeCommandHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _unitOfWorkFactoryMock = new Mock<IUnitOfWorkFactory>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _updateUserKeycloakServiceMock = new Mock<IUpdateUserKeycloakService>();

        _unitOfWorkFactoryMock
            .Setup(x => x.Get(true, null))
            .Returns(_unitOfWorkMock.Object);

        _handler = new UpdateMyAccountBackofficeCommandHandler(
            _userRepositoryMock.Object,
            _unitOfWorkFactoryMock.Object,
            _updateUserKeycloakServiceMock.Object
        );
    }

    [Fact]
    public async Task HandleAsync_WhenIdIsNull_ShouldThrowBusinessException()
    {
        // Arrange
        var command = new UpdateMyAccountBackofficeCommand
        {
            Id = null,
            Name = "Test User"
        };

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("Necessário informar o Id do usuário.");

        _userRepositoryMock.Verify(r => r.GetAsyncBy<UserBackoffice>(It.IsAny<System.Linq.Expressions.Expression<Func<UserBackoffice, bool>>>(), null), Times.Never);
        _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_WhenIdIsEmpty_ShouldThrowBusinessException()
    {
        // Arrange
        var command = new UpdateMyAccountBackofficeCommand
        {
            Id = string.Empty,
            Name = "Test User"
        };

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("Necessário informar o Id do usuário.");

        _userRepositoryMock.Verify(r => r.GetAsyncBy<UserBackoffice>(It.IsAny<System.Linq.Expressions.Expression<Func<UserBackoffice, bool>>>(), null), Times.Never);
        _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_WhenUserNotFoundInRepository_ShouldThrowNotFoundException()
    {
        // Arrange
        var autenticatorId = "nonexistent-user";

        _userRepositoryMock
            .Setup(r => r.GetAsyncBy<UserBackoffice>(It.IsAny<System.Linq.Expressions.Expression<Func<UserBackoffice, bool>>>(), null))
            .ReturnsAsync((UserBackoffice)null!);

        var command = new UpdateMyAccountBackofficeCommand
        {
            Id = autenticatorId,
            Name = "Test User"
        };

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("Usuário não encontrado");

        _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_WhenNameIsEmpty_ShouldThrowBusinessException()
    {
        // Arrange
        var autenticatorId = "keycloak-user-id";
        var user = CreateUserBackoffice(autenticatorId);
        var keycloakUser = CreateKeycloakUser(user.Email);

        _userRepositoryMock
            .Setup(r => r.GetAsyncBy<UserBackoffice>(It.IsAny<System.Linq.Expressions.Expression<Func<UserBackoffice, bool>>>(), null))
            .ReturnsAsync(user);

        var command = new UpdateMyAccountBackofficeCommand
        {
            Id = autenticatorId,
            Name = string.Empty
        };

        // Act
        var act = () => _handler.HandleAsync(command);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("Nome inválido.");

        _userRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<User>()), Times.Never);
        _unitOfWorkMock.Verify(u => u.Complete(), Times.Never);
    }

    [Fact]
    public async Task HandleAsync_WithValidData_ShouldUpdateUserAndCallKeycloak()
    {
        // Arrange
        var autenticatorId = "keycloak-user-id";
        var user = CreateUserBackoffice(autenticatorId);
        var keycloakUser = CreateKeycloakUser(user.Email);

        _userRepositoryMock
            .Setup(r => r.GetAsyncBy<UserBackoffice>(It.IsAny<System.Linq.Expressions.Expression<Func<UserBackoffice, bool>>>(), null))
            .ReturnsAsync(user);

        _updateUserKeycloakServiceMock
            .Setup(s => s.UpdateUserAsync(It.IsAny<string>(), It.IsAny<UpdateUserKeycloakRequest>()))
            .Returns(Task.CompletedTask);

        var command = new UpdateMyAccountBackofficeCommand
        {
            Id = autenticatorId,
            Name = "João Silva",
            Phone = "11999999999"
        };

        // Act
        await _handler.HandleAsync(command);

        // Assert
        _userRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<User>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
        _updateUserKeycloakServiceMock.Verify(
            s => s.UpdateUserAsync(
                autenticatorId,
                It.Is<UpdateUserKeycloakRequest>(r => r.FirstName == "João" && r.LastName == "Silva")),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WithValidData_ShouldSetOldEntityJson()
    {
        // Arrange
        var autenticatorId = "keycloak-user-id";
        var user = CreateUserBackoffice(autenticatorId);
        var keycloakUser = CreateKeycloakUser(user.Email);

        _userRepositoryMock
            .Setup(r => r.GetAsyncBy<UserBackoffice>(It.IsAny<System.Linq.Expressions.Expression<Func<UserBackoffice, bool>>>(), null))
            .ReturnsAsync(user);

        _updateUserKeycloakServiceMock
            .Setup(s => s.UpdateUserAsync(It.IsAny<string>(), It.IsAny<UpdateUserKeycloakRequest>()))
            .Returns(Task.CompletedTask);

        var command = new UpdateMyAccountBackofficeCommand
        {
            Id = autenticatorId,
            Name = "Maria Santos"
        };

        // Act
        await _handler.HandleAsync(command);

        // Assert
        command.OldEntityJson.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task HandleAsync_WithSingleWordName_ShouldSendEmptyLastName()
    {
        // Arrange
        var autenticatorId = "keycloak-user-id";
        var user = CreateUserBackoffice(autenticatorId);
        var keycloakUser = CreateKeycloakUser(user.Email);

        _userRepositoryMock
            .Setup(r => r.GetAsyncBy<UserBackoffice>(It.IsAny<System.Linq.Expressions.Expression<Func<UserBackoffice, bool>>>(), null))
            .ReturnsAsync(user);

        _updateUserKeycloakServiceMock
            .Setup(s => s.UpdateUserAsync(It.IsAny<string>(), It.IsAny<UpdateUserKeycloakRequest>()))
            .Returns(Task.CompletedTask);

        var command = new UpdateMyAccountBackofficeCommand
        {
            Id = autenticatorId,
            Name = "Rodrigo"
        };

        // Act
        await _handler.HandleAsync(command);

        // Assert
        _updateUserKeycloakServiceMock.Verify(
            s => s.UpdateUserAsync(
                It.IsAny<string>(),
                It.Is<UpdateUserKeycloakRequest>(r => r.FirstName == "Rodrigo" && r.LastName == "")),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WithMultipleSpacesInName_ShouldSendCorrectNameParts()
    {
        // Arrange
        var autenticatorId = "keycloak-user-id";
        var user = CreateUserBackoffice(autenticatorId);
        var keycloakUser = CreateKeycloakUser(user.Email);

        _userRepositoryMock
            .Setup(r => r.GetAsyncBy<UserBackoffice>(It.IsAny<System.Linq.Expressions.Expression<Func<UserBackoffice, bool>>>(), null))
            .ReturnsAsync(user);

        _updateUserKeycloakServiceMock
            .Setup(s => s.UpdateUserAsync(It.IsAny<string>(), It.IsAny<UpdateUserKeycloakRequest>()))
            .Returns(Task.CompletedTask);

        var command = new UpdateMyAccountBackofficeCommand
        {
            Id = autenticatorId,
            Name = "Maria José Silva"
        };

        // Act
        await _handler.HandleAsync(command);

        // Assert
        _updateUserKeycloakServiceMock.Verify(
            s => s.UpdateUserAsync(
                It.IsAny<string>(),
                It.Is<UpdateUserKeycloakRequest>(r => r.FirstName == "Maria" && r.LastName == "José Silva")),
            Times.Once);
    }

    [Fact]
    public async Task HandleAsync_WithNullPhone_ShouldSucceed()
    {
        // Arrange
        var autenticatorId = "keycloak-user-id";
        var user = CreateUserBackoffice(autenticatorId);
        var keycloakUser = CreateKeycloakUser(user.Email);

        _userRepositoryMock
            .Setup(r => r.GetAsyncBy<UserBackoffice>(It.IsAny<System.Linq.Expressions.Expression<Func<UserBackoffice, bool>>>(), null))
            .ReturnsAsync(user);

        _updateUserKeycloakServiceMock
            .Setup(s => s.UpdateUserAsync(It.IsAny<string>(), It.IsAny<UpdateUserKeycloakRequest>()))
            .Returns(Task.CompletedTask);

        var command = new UpdateMyAccountBackofficeCommand
        {
            Id = autenticatorId,
            Name = "Test User",
            Phone = null
        };

        // Act
        await _handler.HandleAsync(command);

        // Assert
        _userRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<User>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.Complete(), Times.Once);
    }

    private static UserBackoffice CreateUserBackoffice(string autenticatorId, string? email = null)
        => new UserBackoffice(false, "Test User", email ?? "test@example.com", UserTypeEnum.BackOffice, "11999999999", autenticatorId);

    private static UserKeycloakDTO CreateKeycloakUser(string email)
        => new UserKeycloakDTO { Id = Guid.NewGuid().ToString(), Username = email, Email = email, EmailVerified = true };
}
