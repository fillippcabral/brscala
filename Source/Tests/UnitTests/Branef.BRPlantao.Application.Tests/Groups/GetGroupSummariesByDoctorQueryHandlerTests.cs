using Branef.BRPlantao.Application.Groups.QueryHandlers;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.Groups;

public class GetGroupSummariesByDoctorQueryHandlerTests
{
    #region Query Tests

    [Fact]
    public void Query_WhenUserAutenticatorIdIsProvided_ShouldStoreCorrectly()
    {
        // Arrange
        var userAutenticatorId = "auth-12345";

        // Act
        var query = new GetGroupSummariesByDoctorQuery(userAutenticatorId);

        // Assert
        query.UserAutenticatorId.Should().Be(userAutenticatorId);
    }

    [Fact]
    public void Query_WhenCreatedWithDifferentAutenticatorIds_ShouldStoreDifferentValues()
    {
        // Arrange
        var userId1 = "auth-user-1";
        var userId2 = "auth-user-2";

        // Act
        var query1 = new GetGroupSummariesByDoctorQuery(userId1);
        var query2 = new GetGroupSummariesByDoctorQuery(userId2);

        // Assert
        query1.UserAutenticatorId.Should().NotBe(query2.UserAutenticatorId);
        query1.UserAutenticatorId.Should().Be(userId1);
        query2.UserAutenticatorId.Should().Be(userId2);
    }

    #endregion

    #region Result Tests

    [Fact]
    public void Result_WhenCreatedEmpty_ShouldBeEmpty()
    {
        // Arrange & Act
        var result = new GetGroupSummariesByDoctorResult();

        // Assert
        result.Itens.Should().BeEmpty();
    }

    [Fact]
    public void Result_WhenCreatedWithItems_ShouldStoreItems()
    {
        // Arrange
        var items = new List<GetGroupSummariesByDoctorResultItem>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Grupo Cardiologia",
                InstitutionName = "Hospital Central"
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Grupo Pediatria",
                InstitutionName = "Hospital São Lucas"
            }
        };

        // Act
        var result = new GetGroupSummariesByDoctorResult(items);

        // Assert
        result.Itens.Should().HaveCount(2);
        result.Itens.Should().BeEquivalentTo(items);
    }

    [Fact]
    public void Result_WhenCreatedWithSingleItem_ShouldStoreSingleItem()
    {
        // Arrange
        var items = new List<GetGroupSummariesByDoctorResultItem>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Grupo UTI",
                InstitutionName = "Hospital Geral"
            }
        };

        // Act
        var result = new GetGroupSummariesByDoctorResult(items);

        // Assert
        result.Itens.Should().HaveCount(1);
        result.Itens.First().Name.Should().Be("Grupo UTI");
    }

    [Fact]
    public void Result_WhenItemsAddedManually_ShouldStoreItems()
    {
        // Arrange
        var result = new GetGroupSummariesByDoctorResult();
        var item = new GetGroupSummariesByDoctorResultItem
        {
            Id = Guid.NewGuid(),
            Name = "Grupo Emergência",
            InstitutionName = "Hospital Municipal"
        };

        // Act
        result.Itens.Add(item);

        // Assert
        result.Itens.Should().HaveCount(1);
        result.Itens.First().Should().Be(item);
    }

    [Fact]
    public void Result_WhenMultipleItemsAddedManually_ShouldStoreAllItems()
    {
        // Arrange
        var result = new GetGroupSummariesByDoctorResult();

        // Act
        for (int i = 1; i <= 5; i++)
        {
            result.Itens.Add(new GetGroupSummariesByDoctorResultItem
            {
                Id = Guid.NewGuid(),
                Name = $"Grupo {i}",
                InstitutionName = $"Hospital {i}"
            });
        }

        // Assert
        result.Itens.Should().HaveCount(5);
    }

    [Fact]
    public void Result_WhenItemsCleared_ShouldBeEmpty()
    {
        // Arrange
        var result = new GetGroupSummariesByDoctorResult();
        result.Itens.Add(new GetGroupSummariesByDoctorResultItem
        {
            Id = Guid.NewGuid(),
            Name = "Grupo Teste",
            InstitutionName = "Hospital Teste"
        });

        // Act
        result.Itens.Clear();

        // Assert
        result.Itens.Should().BeEmpty();
    }

    #endregion

    #region ItemResult Tests

    [Fact]
    public void ItemResult_WhenCreated_ShouldStoreAllPropertiesCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Grupo Cardiologia Avançada";
        var institutionName = "Hospital do Coração";

        // Act
        var itemResult = new GetGroupSummariesByDoctorResultItem
        {
            Id = id,
            Name = name,
            InstitutionName = institutionName
        };

        // Assert
        itemResult.Id.Should().Be(id);
        itemResult.Name.Should().Be(name);
        itemResult.InstitutionName.Should().Be(institutionName);
    }

    [Fact]
    public void ItemResult_WhenMultipleItemsCreated_ShouldHaveDifferentIds()
    {
        // Arrange
        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();

        // Act
        var item1 = new GetGroupSummariesByDoctorResultItem
        {
            Id = id1,
            Name = "Grupo A",
            InstitutionName = "Hospital A"
        };

        var item2 = new GetGroupSummariesByDoctorResultItem
        {
            Id = id2,
            Name = "Grupo B",
            InstitutionName = "Hospital B"
        };

        // Assert
        item1.Id.Should().NotBe(item2.Id);
        item1.Name.Should().NotBe(item2.Name);
        item1.InstitutionName.Should().NotBe(item2.InstitutionName);
    }

    [Fact]
    public void ItemResult_WhenSameInstitutionDifferentGroups_ShouldStoreCorrectly()
    {
        // Arrange
        var institutionName = "Hospital Central";

        // Act
        var item1 = new GetGroupSummariesByDoctorResultItem
        {
            Id = Guid.NewGuid(),
            Name = "Grupo Manhã",
            InstitutionName = institutionName
        };

        var item2 = new GetGroupSummariesByDoctorResultItem
        {
            Id = Guid.NewGuid(),
            Name = "Grupo Tarde",
            InstitutionName = institutionName
        };

        var item3 = new GetGroupSummariesByDoctorResultItem
        {
            Id = Guid.NewGuid(),
            Name = "Grupo Noite",
            InstitutionName = institutionName
        };

        // Assert
        item1.InstitutionName.Should().Be(item2.InstitutionName);
        item2.InstitutionName.Should().Be(item3.InstitutionName);
        item1.Name.Should().NotBe(item2.Name);
        item2.Name.Should().NotBe(item3.Name);
    }

    [Fact]
    public void ItemResult_WhenGroupNamesProvided_ShouldStoreCorrectly()
    {
        // Arrange
        var groupNames = new[] { "Plantão Diurno", "Plantão Noturno", "Sobreaviso", "Emergência 24h" };

        // Act
        var items = groupNames.Select(name => new GetGroupSummariesByDoctorResultItem
        {
            Id = Guid.NewGuid(),
            Name = name,
            InstitutionName = "Hospital Geral"
        }).ToList();

        // Assert
        items.Should().HaveCount(4);
        items.Select(i => i.Name).Should().BeEquivalentTo(groupNames);
    }

    [Fact]
    public void ItemResult_WhenMultipleInstitutions_ShouldStoreDifferentValues()
    {
        // Arrange
        var institutions = new[] { "Hospital A", "Clínica B", "UPA C", "Hospital D" };

        // Act
        var items = institutions.Select(institution => new GetGroupSummariesByDoctorResultItem
        {
            Id = Guid.NewGuid(),
            Name = $"Grupo {institution}",
            InstitutionName = institution
        }).ToList();

        // Assert
        items.Should().HaveCount(4);
        items.Select(i => i.InstitutionName).Should().BeEquivalentTo(institutions);
    }

    [Fact]
    public void ItemResult_WithMinimalData_ShouldBeValid()
    {
        // Arrange & Act
        var itemResult = new GetGroupSummariesByDoctorResultItem
        {
            Id = Guid.NewGuid(),
            Name = "G",
            InstitutionName = "H"
        };

        // Assert
        itemResult.Id.Should().NotBe(Guid.Empty);
        itemResult.Name.Should().NotBeNullOrEmpty();
        itemResult.InstitutionName.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void ItemResult_WhenUsingRecordEquality_ShouldCompareByValue()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Grupo Teste";
        var institutionName = "Hospital Teste";

        // Act
        var item1 = new GetGroupSummariesByDoctorResultItem
        {
            Id = id,
            Name = name,
            InstitutionName = institutionName
        };

        var item2 = new GetGroupSummariesByDoctorResultItem
        {
            Id = id,
            Name = name,
            InstitutionName = institutionName
        };

        // Assert
        item1.Should().Be(item2);
        item1.Should().NotBeSameAs(item2);
    }

    [Fact]
    public void ItemResult_WhenDifferentIds_ShouldNotBeEqual()
    {
        // Arrange
        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();

        // Act
        var item1 = new GetGroupSummariesByDoctorResultItem
        {
            Id = id1,
            Name = "Grupo Teste",
            InstitutionName = "Hospital Teste"
        };

        var item2 = new GetGroupSummariesByDoctorResultItem
        {
            Id = id2,
            Name = "Grupo Teste",
            InstitutionName = "Hospital Teste"
        };

        // Assert
        item1.Should().NotBe(item2);
    }

    [Fact]
    public void ItemResult_WhenDifferentNames_ShouldNotBeEqual()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var item1 = new GetGroupSummariesByDoctorResultItem
        {
            Id = id,
            Name = "Grupo A",
            InstitutionName = "Hospital Teste"
        };

        var item2 = new GetGroupSummariesByDoctorResultItem
        {
            Id = id,
            Name = "Grupo B",
            InstitutionName = "Hospital Teste"
        };

        // Assert
        item1.Should().NotBe(item2);
    }

    [Fact]
    public void ItemResult_WhenDifferentInstitutions_ShouldNotBeEqual()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var item1 = new GetGroupSummariesByDoctorResultItem
        {
            Id = id,
            Name = "Grupo Teste",
            InstitutionName = "Hospital A"
        };

        var item2 = new GetGroupSummariesByDoctorResultItem
        {
            Id = id,
            Name = "Grupo Teste",
            InstitutionName = "Hospital B"
        };

        // Assert
        item1.Should().NotBe(item2);
    }

    #endregion
}
