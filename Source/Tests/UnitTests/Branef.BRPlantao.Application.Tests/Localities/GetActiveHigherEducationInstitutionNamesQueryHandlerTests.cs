using Branef.BRPlantao.Application.Localities.QueryHandlers;
using Branef.BRPlantao.Integration.Emec.Dtos;
using Branef.BRPlantao.Integration.Emec.Services;
using FluentAssertions;
using Moq;

namespace Branef.BRPlantao.Application.Tests.Localities;

public class GetActiveHigherEducationInstitutionNamesQueryHandlerTests
{
    [Fact]
    public async Task HandleAsync_WhenNoSearchAndDefaultPagination_ShouldReturnSortedPagedNames()
    {
        // Arrange
        var mockService = new Mock<IGetHigherEducationDataService>();

        var institutions = new List<HigherEducationInstitutionDto>
        {
            new() { Name = "Universidade B" },
            new() { Name = "Faculdade A" },
            new() { Name = "Instituto C" }
        };

        mockService.Setup(s => s.GetActiveHigherEducationInstitutionsAsync())
            .ReturnsAsync(institutions);

        var handler = new GetActiveHigherEducationInstitutionNamesQueryHandler(mockService.Object);

        var query = new GetActiveHigherEducationInstitutionNamesQuery();

        // Act
        var result = await handler.HandleAsync(query);

        // Assert
        result.Should().NotBeNull();
        var items = result.Itens.ToList();
        items.Should().HaveCount(3);
        items[0].Should().Be("Faculdade A");
        items[1].Should().Be("Instituto C");
        items[2].Should().Be("Universidade B");

        result.TotalCount.Should().Be(3);
        result.Page.Should().Be(1);
        result.PageSize.Should().Be(20);
        result.TotalPages.Should().Be(1);
    }

    [Fact]
    public async Task HandleAsync_WhenSearchInputProvided_ShouldFilterCaseInsensitive()
    {
        // Arrange
        var mockService = new Mock<IGetHigherEducationDataService>();

        var institutions = new List<HigherEducationInstitutionDto>
        {
            new() { Name = "Universidade de São Paulo" },
            new() { Name = "Faculdade de Medicina" },
            new() { Name = "Instituto de Tecnologia" }
        };

        mockService.Setup(s => s.GetActiveHigherEducationInstitutionsAsync())
            .ReturnsAsync(institutions);

        var handler = new GetActiveHigherEducationInstitutionNamesQueryHandler(mockService.Object);

        var query = new GetActiveHigherEducationInstitutionNamesQuery { SearchInput = "medicina" };

        // Act
        var result = await handler.HandleAsync(query);

        // Assert
        result.Itens.Should().HaveCount(1);
        result.Itens.Should().Contain("Faculdade de Medicina");
    }

    [Fact]
    public async Task HandleAsync_WhenPaginationApplied_ShouldReturnCorrectPage()
    {
        // Arrange
        var mockService = new Mock<IGetHigherEducationDataService>();

        var institutions = Enumerable.Range(1, 50)
            .Select(i => new HigherEducationInstitutionDto { Name = $"Inst {i:D2}" })
            .ToList();

        mockService.Setup(s => s.GetActiveHigherEducationInstitutionsAsync())
            .ReturnsAsync(institutions);

        var handler = new GetActiveHigherEducationInstitutionNamesQueryHandler(mockService.Object);

        var query = new GetActiveHigherEducationInstitutionNamesQuery { Page = 2, PageSize = 10 };

        // Act
        var result = await handler.HandleAsync(query);

        // Assert
        result.Itens.Should().HaveCount(10);
        result.Page.Should().Be(2);
        result.PageSize.Should().Be(10);
        result.TotalCount.Should().Be(50);
        result.TotalPages.Should().Be(5);

        var expectedFirstItem = institutions.Select(i => i.Name).OrderBy(n => n).Skip(10).First();
        result.Itens.First().Should().Be(expectedFirstItem);
    }
}
