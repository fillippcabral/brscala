using Branef.BRPlantao.Application.UserInstitutions.QueryHandler;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.UserInstitutions;

public class GetMyAccountInstitutionQueryHandlerTests
{
    #region Query Tests

    [Fact]
    public void Query_WhenAutenticatorIdProvided_ShouldStoreCorrectly()
    {
        // Arrange
        var autenticatorId = Guid.NewGuid().ToString();

        // Act
        var query = new GetMyAccountInstitutionQuery(autenticatorId);

        // Assert
        query.AutenticatorId.Should().Be(autenticatorId);
    }

    #endregion

    #region Response Tests

    [Fact]
    public void Response_WhenUserDefined_ShouldStoreUserCorrectly()
    {
        // Arrange
        var user = new MyAccountInstitutionDTO
        {
            Id = Guid.NewGuid().ToString(),
            Name = "Maria Souza",
            Email = "maria.souza@hospital.com",
            Phone = "+55 11 91234-5678"
        };

        // Act
        var response = new GetMyAccountInstitutionResponse { User = user };

        // Assert
        response.User.Should().NotBeNull();
        response.User.Id.Should().Be(user.Id);
        response.User.Name.Should().Be(user.Name);
        response.User.Email.Should().Be(user.Email);
        response.User.Phone.Should().Be(user.Phone);
    }

    [Fact]
    public void Response_WhenCreated_ShouldHaveDefaultNullUser()
    {
        // Arrange & Act
        var response = new GetMyAccountInstitutionResponse();

        // Assert
        response.User.Should().BeNull();
    }

    #endregion

    #region MyAccountInstitutionDTO Tests

    [Fact]
    public void MyAccountInstitutionDTO_WhenCreated_ShouldStorePropertiesCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var name = "João Administrador";
        var email = "joao.admin@hospital.com";
        var phone = "+55 21 98765-4321";

        // Act
        var dto = new MyAccountInstitutionDTO
        {
            Id = id,
            Name = name,
            Email = email,
            Phone = phone
        };

        // Assert
        dto.Id.Should().Be(id);
        dto.Name.Should().Be(name);
        dto.Email.Should().Be(email);
        dto.Phone.Should().Be(phone);
    }

    [Fact]
    public void MyAccountInstitutionDTO_WhenPhoneIsNull_ShouldAllowNullValue()
    {
        // Arrange & Act
        var dto = new MyAccountInstitutionDTO
        {
            Id = Guid.NewGuid().ToString(),
            Name = "Ana Responsável",
            Email = "ana@hospital.com",
            Phone = null
        };

        // Assert
        dto.Phone.Should().BeNull();
    }

    [Fact]
    public void MyAccountInstitutionDTO_WhenCreated_ShouldHaveEmptyUnitInstitutions()
    {
        // Arrange & Act
        var dto = new MyAccountInstitutionDTO();

        // Assert
        dto.UnitInstitutions.Should().NotBeNull();
        dto.UnitInstitutions.Should().BeEmpty();
    }

    [Fact]
    public void MyAccountInstitutionDTO_WhenUnitInstitutionsDefined_ShouldStoreCorrectly()
    {
        // Arrange
        var unitInstitutions = new List<UnitInstitutionDTO>
        {
            new()
            {
                InstitutionId = Guid.NewGuid(),
                ParentInstitutionId = Guid.NewGuid(),
                Name = "Unidade Centro",
                CNPJ = "12.345.678/0001-99"
            }
        };

        // Act
        var dto = new MyAccountInstitutionDTO
        {
            Id = Guid.NewGuid().ToString(),
            Name = "Gestor Principal",
            Email = "gestor@hospital.com",
            UnitInstitutions = unitInstitutions
        };

        // Assert
        dto.UnitInstitutions.Should().HaveCount(1);
        dto.UnitInstitutions.First().Name.Should().Be("Unidade Centro");
        dto.UnitInstitutions.First().CNPJ.Should().Be("12.345.678/0001-99");
    }

    [Fact]
    public void MyAccountInstitutionDTO_WhenStringPropertiesEmpty_ShouldAllowEmptyValues()
    {
        // Arrange & Act
        var dto = new MyAccountInstitutionDTO
        {
            Id = string.Empty,
            Name = string.Empty,
            Email = string.Empty
        };

        // Assert
        dto.Id.Should().BeEmpty();
        dto.Name.Should().BeEmpty();
        dto.Email.Should().BeEmpty();
    }

    #endregion

    #region UnitInstitutionDTO Tests

    [Fact]
    public void UnitInstitutionDTO_WhenCreated_ShouldStorePropertiesCorrectly()
    {
        // Arrange
        var institutionId = Guid.NewGuid();
        var parentInstitutionId = Guid.NewGuid();
        var name = "Unidade Norte";
        var cnpj = "98.765.432/0001-11";

        // Act
        var dto = new UnitInstitutionDTO
        {
            InstitutionId = institutionId,
            ParentInstitutionId = parentInstitutionId,
            Name = name,
            CNPJ = cnpj
        };

        // Assert
        dto.InstitutionId.Should().Be(institutionId);
        dto.ParentInstitutionId.Should().Be(parentInstitutionId);
        dto.Name.Should().Be(name);
        dto.CNPJ.Should().Be(cnpj);
    }

    [Fact]
    public void UnitInstitutionDTO_WhenParentInstitutionIdIsNull_ShouldAllowNullValue()
    {
        // Arrange & Act
        var dto = new UnitInstitutionDTO
        {
            InstitutionId = Guid.NewGuid(),
            ParentInstitutionId = null,
            Name = "Unidade Independente",
            CNPJ = "11.222.333/0001-44"
        };

        // Assert
        dto.ParentInstitutionId.Should().BeNull();
    }

    #endregion

    #region Integration Scenarios

    [Fact]
    public void Response_WhenMultipleUnitInstitutions_ShouldStoreAll()
    {
        // Arrange
        var parentId = Guid.NewGuid();
        var unitInstitutions = new List<UnitInstitutionDTO>
        {
            new()
            {
                InstitutionId = Guid.NewGuid(),
                ParentInstitutionId = parentId,
                Name = "Unidade Sul",
                CNPJ = "11.111.111/0001-11"
            },
            new()
            {
                InstitutionId = Guid.NewGuid(),
                ParentInstitutionId = parentId,
                Name = "Unidade Leste",
                CNPJ = "22.222.222/0001-22"
            },
            new()
            {
                InstitutionId = Guid.NewGuid(),
                ParentInstitutionId = parentId,
                Name = "Unidade Oeste",
                CNPJ = "33.333.333/0001-33"
            }
        };

        // Act
        var response = new GetMyAccountInstitutionResponse
        {
            User = new MyAccountInstitutionDTO
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Gestor Regional",
                Email = "regional@hospital.com",
                UnitInstitutions = unitInstitutions
            }
        };

        // Assert
        response.User.UnitInstitutions.Should().HaveCount(3);
        response.User.UnitInstitutions.ElementAt(0).Name.Should().Be("Unidade Sul");
        response.User.UnitInstitutions.ElementAt(1).Name.Should().Be("Unidade Leste");
        response.User.UnitInstitutions.ElementAt(2).Name.Should().Be("Unidade Oeste");
    }

    [Fact]
    public void Response_WhenAllPropertiesDefined_ShouldStoreCompletelyCorrectly()
    {
        // Arrange
        var userId = Guid.NewGuid().ToString();
        var parentId = Guid.NewGuid();
        var unitId = Guid.NewGuid();

        var unitInstitutions = new List<UnitInstitutionDTO>
        {
            new()
            {
                InstitutionId = unitId,
                ParentInstitutionId = parentId,
                Name = "Filial Principal",
                CNPJ = "55.555.555/0001-55"
            }
        };

        // Act
        var response = new GetMyAccountInstitutionResponse
        {
            User = new MyAccountInstitutionDTO
            {
                Id = userId,
                Name = "Carlos Administrador",
                Email = "carlos.admin@rede-saude.com",
                Phone = "+55 31 97777-6666",
                UnitInstitutions = unitInstitutions
            }
        };

        // Assert
        response.User.Should().NotBeNull();
        response.User.Id.Should().Be(userId);
        response.User.Name.Should().Be("Carlos Administrador");
        response.User.Email.Should().Be("carlos.admin@rede-saude.com");
        response.User.Phone.Should().Be("+55 31 97777-6666");
        response.User.UnitInstitutions.Should().HaveCount(1);
        response.User.UnitInstitutions.First().InstitutionId.Should().Be(unitId);
        response.User.UnitInstitutions.First().ParentInstitutionId.Should().Be(parentId);
        response.User.UnitInstitutions.First().Name.Should().Be("Filial Principal");
        response.User.UnitInstitutions.First().CNPJ.Should().Be("55.555.555/0001-55");
    }

    #endregion
}
