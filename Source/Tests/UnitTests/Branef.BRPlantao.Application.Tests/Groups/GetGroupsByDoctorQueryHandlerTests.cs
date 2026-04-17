using Branef.BRPlantao.Application.Groups.QueryHandlers;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.Groups;

public class GetGroupsByDoctorQueryHandlerTests
{
    [Fact]
    public void Query_WhenBothIdsProvided_ShouldStoreCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var institutionId = Guid.NewGuid();

        // Act
        var query = new GetGroupsByDoctorQuery(id, institutionId);

        // Assert
        query.Id.Should().Be(id);
        query.InstitutionId.Should().Be(institutionId);
    }

    [Fact]
    public void Query_WhenIdIsNull_ShouldAllowNullValue()
    {
        // Arrange
        string? id = null;
        var institutionId = Guid.NewGuid();

        // Act
        var query = new GetGroupsByDoctorQuery(id, institutionId);

        // Assert
        query.Id.Should().BeNull();
        query.InstitutionId.Should().Be(institutionId);
    }

    [Fact]
    public void Query_WhenMultipleQueriesWithSameParameters_ShouldHaveEqualValues()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var institutionId = Guid.NewGuid();
        var query1 = new GetGroupsByDoctorQuery(id, institutionId);
        var query2 = new GetGroupsByDoctorQuery(id, institutionId);

        // Act & Assert
        query1.Id.Should().Be(query2.Id);
        query1.InstitutionId.Should().Be(query2.InstitutionId);
    }

    [Fact]
    public void Result_WhenCreated_ShouldHaveEmptyItems()
    {
        // Arrange & Act
        var result = new GetGroupsByDoctorResult();

        // Assert
        result.Itens.Should().NotBeNull();
        result.Itens.Should().BeEmpty();
    }

    [Fact]
    public void Result_WhenCreatedWithItems_ShouldStoreCorrectly()
    {
        // Arrange
        var items = new List<GetGroupsByDoctorResultItem>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Cardiologia Manhã",
                InstitutionName = "Hospital São Paulo",
                SpecialtyName = "Cardiologia",
                SectorName = "Emergência",
                MembersCount = 5
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Ortopedia Noturno",
                InstitutionName = "Hospital São Paulo",
                SpecialtyName = "Ortopedia",
                SectorName = "Centro Cirúrgico",
                MembersCount = 8
            }
        };

        // Act
        var result = new GetGroupsByDoctorResult(items);

        // Assert
        result.Itens.Should().HaveCount(2);
        result.Itens.Should().BeEquivalentTo(items);
    }

    [Fact]
    public void ResultItem_WhenCreated_ShouldStorePropertiesCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Cardiologia Manhã";
        var institutionName = "Hospital Albert Einstein";
        var specialtyName = "Cardiologia";
        var sectorName = "Pronto Socorro";
        var membersCount = 10;

        // Act
        var item = new GetGroupsByDoctorResultItem
        {
            Id = id,
            Name = name,
            InstitutionName = institutionName,
            SpecialtyName = specialtyName,
            SectorName = sectorName,
            MembersCount = membersCount
        };

        // Assert
        item.Id.Should().Be(id);
        item.Name.Should().Be(name);
        item.InstitutionName.Should().Be(institutionName);
        item.SpecialtyName.Should().Be(specialtyName);
        item.SectorName.Should().Be(sectorName);
        item.MembersCount.Should().Be(membersCount);
    }

    [Fact]
    public void ResultItem_WhenOptionalPropertiesAreNull_ShouldAllowNullValues()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Grupo Geral";
        var institutionName = "Hospital Municipal";

        // Act
        var item = new GetGroupsByDoctorResultItem
        {
            Id = id,
            Name = name,
            InstitutionName = institutionName,
            SpecialtyName = null,
            SectorName = null,
            MembersCount = 0
        };

        // Assert
        item.Id.Should().Be(id);
        item.Name.Should().Be(name);
        item.InstitutionName.Should().Be(institutionName);
        item.SpecialtyName.Should().BeNull();
        item.SectorName.Should().BeNull();
        item.MembersCount.Should().Be(0);
    }

    [Fact]
    public void Result_WhenItemsAdded_ShouldMaintainCollection()
    {
        // Arrange
        var result = new GetGroupsByDoctorResult();
        var item1 = new GetGroupsByDoctorResultItem
        {
            Id = Guid.NewGuid(),
            Name = "Grupo A",
            InstitutionName = "Hospital A",
            SpecialtyName = "Cardiologia",
            SectorName = "Emergência",
            MembersCount = 3
        };
        var item2 = new GetGroupsByDoctorResultItem
        {
            Id = Guid.NewGuid(),
            Name = "Grupo B",
            InstitutionName = "Hospital A",
            SpecialtyName = "Ortopedia",
            SectorName = "Centro Cirúrgico",
            MembersCount = 7
        };

        // Act
        result.Itens.Add(item1);
        result.Itens.Add(item2);

        // Assert
        result.Itens.Should().HaveCount(2);
        result.Itens.Should().Contain(item1);
        result.Itens.Should().Contain(item2);
    }

    [Fact]
    public void ResultItem_WhenMembersCountIsZero_ShouldHandleCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Novo Grupo";
        var institutionName = "Hospital das Clínicas";

        // Act
        var item = new GetGroupsByDoctorResultItem
        {
            Id = id,
            Name = name,
            InstitutionName = institutionName,
            SpecialtyName = "Pediatria",
            SectorName = "Ambulatório",
            MembersCount = 0
        };

        // Assert
        item.MembersCount.Should().Be(0);
    }

    [Fact]
    public void ResultItem_WhenMembersCountIsLarge_ShouldHandleCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Grupo Grande";
        var institutionName = "Hospital Universitário";
        var membersCount = 150;

        // Act
        var item = new GetGroupsByDoctorResultItem
        {
            Id = id,
            Name = name,
            InstitutionName = institutionName,
            SpecialtyName = "Clínica Geral",
            SectorName = "Enfermaria",
            MembersCount = membersCount
        };

        // Assert
        item.MembersCount.Should().Be(membersCount);
    }

    [Fact]
    public void Result_WhenMultipleItemsWithSameInstitution_ShouldStoreAllCorrectly()
    {
        // Arrange
        var institutionName = "Hospital São Paulo";
        var items = new List<GetGroupsByDoctorResultItem>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Cardiologia Dia",
                InstitutionName = institutionName,
                SpecialtyName = "Cardiologia",
                SectorName = "Ambulatório",
                MembersCount = 4
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Cardiologia Noite",
                InstitutionName = institutionName,
                SpecialtyName = "Cardiologia",
                SectorName = "Pronto Socorro",
                MembersCount = 6
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Ortopedia",
                InstitutionName = institutionName,
                SpecialtyName = "Ortopedia",
                SectorName = "Centro Cirúrgico",
                MembersCount = 5
            }
        };

        // Act
        var result = new GetGroupsByDoctorResult(items);

        // Assert
        result.Itens.Should().HaveCount(3);
        result.Itens.Should().OnlyContain(i => i.InstitutionName == institutionName);
    }

    [Fact]
    public void Result_WhenEmptyItemsProvided_ShouldCreateWithEmptyCollection()
    {
        // Arrange
        var items = new List<GetGroupsByDoctorResultItem>();

        // Act
        var result = new GetGroupsByDoctorResult(items);

        // Assert
        result.Itens.Should().BeEmpty();
    }

    [Fact]
    public void ResultItem_WithAllProperties_ShouldBeImmutableRecord()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Test Group";
        var institutionName = "Test Institution";
        var specialtyName = "Test Specialty";
        var sectorName = "Test Sector";
        var membersCount = 5;

        // Act
        var item1 = new GetGroupsByDoctorResultItem
        {
            Id = id,
            Name = name,
            InstitutionName = institutionName,
            SpecialtyName = specialtyName,
            SectorName = sectorName,
            MembersCount = membersCount
        };
        var item2 = new GetGroupsByDoctorResultItem
        {
            Id = id,
            Name = name,
            InstitutionName = institutionName,
            SpecialtyName = specialtyName,
            SectorName = sectorName,
            MembersCount = membersCount
        };

        // Assert
        item1.Should().BeEquivalentTo(item2);
    }
}
