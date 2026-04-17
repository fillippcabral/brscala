using Branef.BRPlantao.Application.MedicalSpecialties.QueryHandlers;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.MedicalSpecialties;

public class GetMedicalSpecialtiesQueryHandlerTests
{
    [Fact]
    public void Result_WhenCreated_ShouldInitializeItemsList()
    {
        // Act
        var result = new GetMedicalSpecialtiesResult();

        // Assert
        result.Itens.Should().NotBeNull();
        result.Itens.Should().BeEmpty();
    }

    [Fact]
    public void Result_WhenAddingItems_ShouldContainTheItems()
    {
        // Arrange
        var item1 = new GetMedicalSpecialtiesResultItem
        {
            Id = 1,
            Name = "Cardiologia"
        };

        var item2 = new GetMedicalSpecialtiesResultItem
        {
            Id = 2,
            Name = "Pediatria"
        };

        // Act
        var result = new GetMedicalSpecialtiesResult
        {
            Itens = [item1, item2]
        };

        // Assert
        result.Itens.Should().HaveCount(2);
        result.Itens.Should().Contain(item1);
        result.Itens.Should().Contain(item2);
    }

    [Fact]
    public void ResultItem_WhenCreated_ShouldStorePropertiesCorrectly()
    {
        // Arrange
        var id = 1;
        var name = "Ortopedia";

        // Act
        var item = new GetMedicalSpecialtiesResultItem
        {
            Id = id,
            Name = name
        };

        // Assert
        item.Id.Should().Be(id);
        item.Name.Should().Be(name);
    }
}
