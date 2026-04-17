using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Domain.Users.Enums;
using Conecti.Common.Exceptions;
using FluentAssertions;

namespace Branef.BRPlantao.Domain.Tests.Users;

public class UserTests
{
    #region UpdateProfile

    [Fact]
    public void UpdateProfile_WithValidNameAndPhone_ShouldUpdateNameAndPhone()
    {
        // Arrange
        var user = CreateUser();
        var newName = "Carlos Souza";
        var newPhone = "11988887777";

        // Act
        user.UpdateProfile(newName, newPhone);

        // Assert
        user.Name.Should().Be(newName);
        user.Phone.Should().Be(newPhone);
        user.UpdatedOn.Should().BeCloseTo(DateTime.Now, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void UpdateProfile_WithValidNameAndNullPhone_ShouldSetPhoneToNull()
    {
        // Arrange
        var user = CreateUser();

        // Act
        user.UpdateProfile("Ana Lima", phone: null);

        // Assert
        user.Name.Should().Be("Ana Lima");
        user.Phone.Should().BeNull();
        user.UpdatedOn.Should().BeCloseTo(DateTime.Now, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void UpdateProfile_WithEmptyName_ShouldThrowBusinessException()
    {
        // Arrange
        var user = CreateUser();

        // Act
        Action act = () => user.UpdateProfile(string.Empty);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("Nome inválido.");
    }

    [Fact]
    public void UpdateProfile_WithNullName_ShouldThrowBusinessException()
    {
        // Arrange
        var user = CreateUser();

        // Act
        Action act = () => user.UpdateProfile(null!);

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("Nome inválido.");
    }

    [Fact]
    public void UpdateProfile_WithValidName_ShouldNotAffectOtherProperties()
    {
        // Arrange
        var user = CreateUser();

        // Act
        user.UpdateProfile("Novo Nome");

        // Assert
        user.Email.Should().Be("test@example.com");
        user.AutenticatorId.Should().Be("auth-123");
        user.UserType.Should().Be(UserTypeEnum.BackOffice);
        user.Active.Should().BeTrue();
        user.DeletedOn.Should().BeNull();
    }

    [Fact]
    public void UpdateProfile_WithWhiteSpaceOnlyName_ShouldThrowBusinessException()
    {
        // Arrange
        var user = CreateUser();

        // Act
        Action act = () => user.UpdateProfile("   ");

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("Nome inválido.");
    }

    #endregion

    #region NormalizeName (via UpdateProfile)

    [Fact]
    public void UpdateProfile_WithLeadingSpaces_ShouldTrimAndSave()
    {
        // Arrange
        var user = CreateUser();

        // Act
        user.UpdateProfile("   João Silva");

        // Assert
        user.Name.Should().Be("João Silva");
    }

    [Fact]
    public void UpdateProfile_WithTrailingSpaces_ShouldTrimAndSave()
    {
        // Arrange
        var user = CreateUser();

        // Act
        user.UpdateProfile("João Silva   ");

        // Assert
        user.Name.Should().Be("João Silva");
    }

    [Fact]
    public void UpdateProfile_WithMultipleInternalSpaces_ShouldCollapseToSingleSpace()
    {
        // Arrange
        var user = CreateUser();

        // Act
        user.UpdateProfile("João   Silva");

        // Assert
        user.Name.Should().Be("João Silva");
    }

    [Fact]
    public void UpdateProfile_WithLeadingTrailingAndMultipleInternalSpaces_ShouldNormalize()
    {
        // Arrange
        var user = CreateUser();

        // Act
        user.UpdateProfile("  João   da   Silva  ");

        // Assert
        user.Name.Should().Be("João da Silva");
    }

    [Fact]
    public void UpdateProfile_WithAlreadyNormalizedName_ShouldNotChange()
    {
        // Arrange
        var user = CreateUser();

        // Act
        user.UpdateProfile("João da Silva");

        // Assert
        user.Name.Should().Be("João da Silva");
    }

    #endregion

    private static User CreateUser()
        => new User("Test User", "test@example.com", "auth-123", UserTypeEnum.BackOffice, "11999999999", "12345678900");
}
