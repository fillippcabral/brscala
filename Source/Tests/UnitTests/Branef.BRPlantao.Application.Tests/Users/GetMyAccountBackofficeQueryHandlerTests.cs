using Branef.BRPlantao.Application.Users.QueryHandlers;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.Users;

public class GetMyAccountBackofficeQueryHandlerTests
{
    #region Query Tests

    [Fact]
    public void Query_WhenAutenticatorIdProvided_ShouldStoreCorrectly()
    {
        // Arrange
        var autenticatorId = Guid.NewGuid().ToString();

        // Act
        var query = new GetMyAccountBackofficeQuery(autenticatorId);

        // Assert
        query.AutenticatorId.Should().Be(autenticatorId);
    }

    #endregion

    #region Response Tests

    [Fact]
    public void Response_WhenUserDefined_ShouldStoreUserCorrectly()
    {
        // Arrange
        var user = new MyAccountBackofficeDTO
        {
            Id = Guid.NewGuid().ToString(),
            Name = "Ana Backoffice",
            Email = "ana.backoffice@branef.com",
            UserType = "backoffice",
            Phone = "+55 11 91234-5678"
        };

        // Act
        var response = new GetMyAccountBackofficeResponse { User = user };

        // Assert
        response.User.Should().NotBeNull();
        response.User.Id.Should().Be(user.Id);
        response.User.Name.Should().Be(user.Name);
        response.User.Email.Should().Be(user.Email);
        response.User.UserType.Should().Be(user.UserType);
        response.User.Phone.Should().Be(user.Phone);
    }

    [Fact]
    public void Response_WhenCreated_ShouldHaveDefaultNullUser()
    {
        // Arrange & Act
        var response = new GetMyAccountBackofficeResponse();

        // Assert
        response.User.Should().BeNull();
    }

    #endregion

    #region MyAccountBackofficeDTO Tests

    [Fact]
    public void MyAccountBackofficeDTO_WhenCreated_ShouldStorePropertiesCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var name = "Pedro Operador";
        var email = "pedro.operador@branef.com";
        var userType = "backoffice";
        var phone = "+55 21 98765-4321";

        // Act
        var dto = new MyAccountBackofficeDTO
        {
            Id = id,
            Name = name,
            Email = email,
            UserType = userType,
            Phone = phone
        };

        // Assert
        dto.Id.Should().Be(id);
        dto.Name.Should().Be(name);
        dto.Email.Should().Be(email);
        dto.UserType.Should().Be(userType);
        dto.Phone.Should().Be(phone);
    }

    [Fact]
    public void MyAccountBackofficeDTO_WhenPhoneIsNull_ShouldAllowNullValue()
    {
        // Arrange & Act
        var dto = new MyAccountBackofficeDTO
        {
            Id = Guid.NewGuid().ToString(),
            Name = "Luisa Operadora",
            Email = "luisa@branef.com",
            UserType = "backoffice",
            Phone = null
        };

        // Assert
        dto.Phone.Should().BeNull();
    }

    [Fact]
    public void MyAccountBackofficeDTO_WhenUserTypeIsBackoffice_ShouldStoreCorrectly()
    {
        // Arrange & Act
        var dto = new MyAccountBackofficeDTO
        {
            Id = Guid.NewGuid().ToString(),
            Name = "Roberto Admin",
            Email = "roberto@branef.com",
            UserType = "backoffice"
        };

        // Assert
        dto.UserType.Should().Be("backoffice");
    }

    [Fact]
    public void MyAccountBackofficeDTO_WhenStringPropertiesEmpty_ShouldAllowEmptyValues()
    {
        // Arrange & Act
        var dto = new MyAccountBackofficeDTO
        {
            Id = string.Empty,
            Name = string.Empty,
            Email = string.Empty,
            UserType = string.Empty
        };

        // Assert
        dto.Id.Should().BeEmpty();
        dto.Name.Should().BeEmpty();
        dto.Email.Should().BeEmpty();
        dto.UserType.Should().BeEmpty();
    }

    #endregion

    #region Integration Scenarios

    [Fact]
    public void Response_WhenAllPropertiesDefined_ShouldStoreCompletelyCorrectly()
    {
        // Arrange
        var userId = Guid.NewGuid().ToString();
        var autenticatorId = Guid.NewGuid().ToString();

        // Act
        var query = new GetMyAccountBackofficeQuery(autenticatorId);

        var response = new GetMyAccountBackofficeResponse
        {
            User = new MyAccountBackofficeDTO
            {
                Id = userId,
                Name = "Fernanda Gestora",
                Email = "fernanda.gestora@branef.com",
                UserType = "backoffice",
                Phone = "+55 41 99999-8888"
            }
        };

        // Assert
        query.AutenticatorId.Should().Be(autenticatorId);
        response.User.Should().NotBeNull();
        response.User.Id.Should().Be(userId);
        response.User.Name.Should().Be("Fernanda Gestora");
        response.User.Email.Should().Be("fernanda.gestora@branef.com");
        response.User.UserType.Should().Be("backoffice");
        response.User.Phone.Should().Be("+55 41 99999-8888");
    }

    #endregion
}
