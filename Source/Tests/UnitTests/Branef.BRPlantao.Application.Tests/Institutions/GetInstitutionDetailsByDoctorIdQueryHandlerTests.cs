using Branef.BRPlantao.Application.Institutions.QueryHandlers;
using Branef.BRPlantao.Application.Localities.DTOs;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.Institutions;

public class GetInstitutionDetailsByDoctorIdQueryHandlerTests
{
    [Fact]
    public void Query_WhenBothIdsProvided_ShouldStoreCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var institutionId = Guid.NewGuid();

        // Act
        var query = new GetInstitutionDetailsByDoctorIdQuery(id, institutionId);

        // Assert
        query.UserAutenticatorId.Should().Be(id);
        query.Id.Should().Be(institutionId);
    }

    [Fact]
    public void Query_WhenMultipleQueriesWithSameParameters_ShouldHaveEqualValues()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var institutionId = Guid.NewGuid();
        var query1 = new GetInstitutionDetailsByDoctorIdQuery(id, institutionId);
        var query2 = new GetInstitutionDetailsByDoctorIdQuery(id, institutionId);

        // Act & Assert
        query1.UserAutenticatorId.Should().Be(query2.UserAutenticatorId);
        query1.Id.Should().Be(query2.Id);
    }

    [Fact]
    public void Result_WhenCreated_ShouldStoreBasicPropertiesCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Hospital Albert Einstein";

        // Act
        var result = new GetInstitutionDetailsByDoctorIdResult
        {
            Id = id,
            Name = name
        };

        // Assert
        result.Id.Should().Be(id);
        result.Name.Should().Be(name);
    }

    [Fact]
    public void Result_WhenAddressDefined_ShouldStoreCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Hospital São Paulo";
        var address = new AddressDto
        {
            Number = 123,
            CityName = "São Paulo",
            StateName = "São Paulo",
            StateAcronym = "SP",
            ZipCode = "01234-567",
            Street = "Avenida Paulista",
            Neighborhood = "Bela Vista",
            Complement = "Bloco A"
        };

        // Act
        var result = new GetInstitutionDetailsByDoctorIdResult
        {
            Id = id,
            Name = name,
            Address = address
        };

        // Assert
        result.Address.Should().NotBeNull();
        result.Address.Number.Should().Be(123);
        result.Address.CityName.Should().Be("São Paulo");
        result.Address.StateName.Should().Be("São Paulo");
        result.Address.StateAcronym.Should().Be("SP");
        result.Address.ZipCode.Should().Be("01234-567");
        result.Address.Street.Should().Be("Avenida Paulista");
        result.Address.Neighborhood.Should().Be("Bela Vista");
        result.Address.Complement.Should().Be("Bloco A");
    }

    [Fact]
    public void Result_WhenResponsibleInfoDefined_ShouldStoreCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Hospital das Clínicas";
        var responsibleName = "Dr. João Silva";
        var responsibleEmail = "joao.silva@hospital.com";

        // Act
        var result = new GetInstitutionDetailsByDoctorIdResult
        {
            Id = id,
            Name = name,
            ResponsibleName = responsibleName,
            ResponsibleEmail = responsibleEmail
        };

        // Assert
        result.ResponsibleName.Should().Be(responsibleName);
        result.ResponsibleEmail.Should().Be(responsibleEmail);
    }

    [Fact]
    public void Result_WhenResponsibleInfoIsNull_ShouldAllowNullValues()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Hospital Municipal";

        // Act
        var result = new GetInstitutionDetailsByDoctorIdResult
        {
            Id = id,
            Name = name,
            ResponsibleName = null,
            ResponsibleEmail = null
        };

        // Assert
        result.ResponsibleName.Should().BeNull();
        result.ResponsibleEmail.Should().BeNull();
    }

    [Fact]
    public void Result_WhenAllPropertiesDefined_ShouldStoreCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Hospital Sírio-Libanês";
        var address = new AddressDto
        {
            Number = 456,
            CityName = "São Paulo",
            StateName = "São Paulo",
            StateAcronym = "SP",
            ZipCode = "98765-432",
            Street = "Rua Dona Adma Jafet",
            Neighborhood = "Bela Vista",
            Complement = null
        };
        var responsibleName = "Dra. Maria Santos";
        var responsibleEmail = "maria.santos@hospital.com";

        // Act
        var result = new GetInstitutionDetailsByDoctorIdResult
        {
            Id = id,
            Name = name,
            Address = address,
            ResponsibleName = responsibleName,
            ResponsibleEmail = responsibleEmail
        };

        // Assert
        result.Id.Should().Be(id);
        result.Name.Should().Be(name);
        result.Address.Should().NotBeNull();
        result.Address.Number.Should().Be(456);
        result.Address.CityName.Should().Be("São Paulo");
        result.Address.StateAcronym.Should().Be("SP");
        result.ResponsibleName.Should().Be(responsibleName);
        result.ResponsibleEmail.Should().Be(responsibleEmail);
    }

    [Fact]
    public void Result_WhenAddressHasNullOptionalFields_ShouldAllowNullValues()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Hospital Regional";
        var address = new AddressDto
        {
            Number = 789,
            CityName = "Campinas",
            StateName = "São Paulo",
            StateAcronym = "SP",
            ZipCode = null,
            Street = null,
            Neighborhood = null,
            Complement = null
        };

        // Act
        var result = new GetInstitutionDetailsByDoctorIdResult
        {
            Id = id,
            Name = name,
            Address = address
        };

        // Assert
        result.Address.ZipCode.Should().BeNull();
        result.Address.Street.Should().BeNull();
        result.Address.Neighborhood.Should().BeNull();
        result.Address.Complement.Should().BeNull();
    }

    [Fact]
    public void Result_WhenCreatedWithDefaultValues_ShouldHaveNullAddress()
    {
        // Arrange & Act
        var result = new GetInstitutionDetailsByDoctorIdResult();

        // Assert
        result.Address.Should().BeNull();
    }

    [Fact]
    public void Query_WhenRecordType_ShouldSupportEqualityComparison()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var institutionId = Guid.NewGuid();
        var query1 = new GetInstitutionDetailsByDoctorIdQuery(id, institutionId);
        var query2 = new GetInstitutionDetailsByDoctorIdQuery(id, institutionId);

        // Act & Assert
        query1.Should().BeEquivalentTo(query2);
    }

    [Fact]
    public void Result_WhenMinimalPropertiesDefined_ShouldBeValid()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Hospital Teste";
        var address = new AddressDto
        {
            Number = 100,
            CityName = "Rio de Janeiro",
            StateName = "Rio de Janeiro",
            StateAcronym = "RJ"
        };

        // Act
        var result = new GetInstitutionDetailsByDoctorIdResult
        {
            Id = id,
            Name = name,
            Address = address
        };

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().NotBe(Guid.Empty);
        result.Name.Should().NotBeNullOrEmpty();
        result.Address.Should().NotBeNull();
        result.Address.CityName.Should().NotBeNullOrEmpty();
        result.Address.StateAcronym.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Result_WhenAddressWithCompleteInfo_ShouldStoreAllFields()
    {
        // Arrange
        var address = new AddressDto
        {
            Number = 999,
            CityName = "Brasília",
            StateName = "Distrito Federal",
            StateAcronym = "DF",
            ZipCode = "70000-000",
            Street = "Esplanada dos Ministérios",
            Neighborhood = "Zona Cívico-Administrativa",
            Complement = "Anexo 1"
        };

        // Act
        var result = new GetInstitutionDetailsByDoctorIdResult
        {
            Id = Guid.NewGuid(),
            Name = "Hospital de Base do DF",
            Address = address
        };

        // Assert
        result.Address.Number.Should().Be(999);
        result.Address.CityName.Should().Be("Brasília");
        result.Address.StateName.Should().Be("Distrito Federal");
        result.Address.StateAcronym.Should().Be("DF");
        result.Address.ZipCode.Should().Be("70000-000");
        result.Address.Street.Should().Be("Esplanada dos Ministérios");
        result.Address.Neighborhood.Should().Be("Zona Cívico-Administrativa");
        result.Address.Complement.Should().Be("Anexo 1");
    }
}
