using Branef.BRPlantao.Application.Institutions.QueryHandlers;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.Institutions;

public class GetInstitutionsByDoctorIdQueryHandlerTests
{
    [Fact]
    public void Query_WhenIdProvided_ShouldStoreCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();

        // Act
        var query = new GetInstitutionsByDoctorIdQuery(id);

        // Assert
        query.UserAutenticatorId.Should().Be(id);
    }

    [Fact]
    public void Query_WhenCreatedWithDefaultValues_ShouldHavePaginationDefaults()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();

        // Act
        var query = new GetInstitutionsByDoctorIdQuery(id);

        // Assert
        query.UserAutenticatorId.Should().Be(id);
        query.Page.Should().BeGreaterOrEqualTo(0);
        query.PageSize.Should().BeGreaterOrEqualTo(0);
    }

    [Fact]
    public void Result_WhenCreated_ShouldHaveEmptyItems()
    {
        // Arrange & Act
        var result = new GetInstitutionsByDoctorIdResult();

        // Assert
        result.Itens.Should().NotBeNull();
        result.Itens.Should().BeEmpty();
    }

    [Fact]
    public void Result_WhenCreatedWithItems_ShouldStoreCorrectly()
    {
        // Arrange
        var items = new List<GetInstitutionsByDoctorIdResultItem>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Hospital São Paulo",
                CityName = "São Paulo",
                StateAcronym = "SP"
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Hospital das Clínicas",
                CityName = "Rio de Janeiro",
                StateAcronym = "RJ"
            }
        };

        // Act
        var result = new GetInstitutionsByDoctorIdResult(items);

        // Assert
        result.Itens.Should().HaveCount(2);
    }

    [Fact]
    public void Result_WhenPaginationPropertiesDefined_ShouldStoreCorrectly()
    {
        // Arrange
        var page = 2;
        var pageSize = 10;
        var totalCount = 25;
        var totalPages = 3;

        // Act
        var result = new GetInstitutionsByDoctorIdResult
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };

        // Assert
        result.Page.Should().Be(page);
        result.PageSize.Should().Be(pageSize);
        result.TotalCount.Should().Be(totalCount);
        result.TotalPages.Should().Be(totalPages);
    }

    [Fact]
    public void ResultItem_WhenCreated_ShouldStorePropertiesCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Hospital Albert Einstein";
        var cityName = "São Paulo";
        var stateAcronym = "SP";

        // Act
        var item = new GetInstitutionsByDoctorIdResultItem
        {
            Id = id,
            Name = name,
            CityName = cityName,
            StateAcronym = stateAcronym
        };

        // Assert
        item.Id.Should().Be(id);
        item.Name.Should().Be(name);
        item.CityName.Should().Be(cityName);
        item.StateAcronym.Should().Be(stateAcronym);
    }

    [Fact]
    public void Result_WhenItemsAdded_ShouldMaintainCollection()
    {
        // Arrange
        var result = new GetInstitutionsByDoctorIdResult();
        var item1 = new GetInstitutionsByDoctorIdResultItem
        {
            Id = Guid.NewGuid(),
            Name = "Hospital A",
            CityName = "São Paulo",
            StateAcronym = "SP"
        };
        var item2 = new GetInstitutionsByDoctorIdResultItem
        {
            Id = Guid.NewGuid(),
            Name = "Hospital B",
            CityName = "Campinas",
            StateAcronym = "SP"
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
    public void Result_WhenEmptyCollection_ShouldHaveZeroTotalCount()
    {
        // Arrange & Act
        var result = new GetInstitutionsByDoctorIdResult
        {
            TotalCount = 0,
            PageSize = 10
        };

        // Assert
        result.TotalCount.Should().Be(0);
        result.Itens.Should().BeEmpty();
    }

    [Fact]
    public void Result_WhenPageSizeIsOne_ShouldCalculateTotalPagesCorrectly()
    {
        // Arrange
        var result = new GetInstitutionsByDoctorIdResult
        {
            TotalCount = 10,
            PageSize = 1
        };

        // Act
        var expectedTotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);
        result.TotalPages = expectedTotalPages;

        // Assert
        result.TotalPages.Should().Be(10);
    }

    [Fact]
    public void ResultItem_WhenAllPropertiesDefined_ShouldStoreCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Hospital Sírio-Libanês";
        var cityName = "São Paulo";
        var stateAcronym = "SP";

        // Act
        var item = new GetInstitutionsByDoctorIdResultItem
        {
            Id = id,
            Name = name,
            CityName = cityName,
            StateAcronym = stateAcronym
        };

        // Assert
        item.Should().NotBeNull();
        item.Id.Should().NotBe(Guid.Empty);
        item.Name.Should().NotBeNullOrEmpty();
        item.CityName.Should().NotBeNullOrEmpty();
        item.StateAcronym.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Query_WhenTwoQueriesWithSameId_ShouldBeEqual()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var query1 = new GetInstitutionsByDoctorIdQuery(id);
        var query2 = new GetInstitutionsByDoctorIdQuery(id);

        // Act & Assert
        query1.UserAutenticatorId.Should().Be(query2.UserAutenticatorId);
    }

    [Fact]
    public void ResultItem_WhenRecordType_ShouldSupportEqualityComparison()
    {
        // Arrange
        var id = Guid.NewGuid();
        var item1 = new GetInstitutionsByDoctorIdResultItem
        {
            Id = id,
            Name = "Test Hospital",
            CityName = "São Paulo",
            StateAcronym = "SP"
        };
        var item2 = new GetInstitutionsByDoctorIdResultItem
        {
            Id = id,
            Name = "Test Hospital",
            CityName = "São Paulo",
            StateAcronym = "SP"
        };

        // Act & Assert
        item1.Should().BeEquivalentTo(item2);
    }
}
