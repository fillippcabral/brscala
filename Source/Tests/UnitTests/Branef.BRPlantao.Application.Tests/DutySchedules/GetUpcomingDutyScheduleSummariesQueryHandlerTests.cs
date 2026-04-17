using Branef.BRPlantao.Application.DutySchedules.QueryHandlers;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.DutySchedules;

public class GetUpcomingDutyScheduleSummariesQueryHandlerTests
{
    #region Query Tests

    [Fact]
    public void Query_WhenSectorIdIsProvided_ShouldStoreCorrectly()
    {
        // Arrange
        var sectorId = Guid.NewGuid();

        // Act
        var query = new GetUpcomingDutyScheduleSummariesQuery(sectorId);

        // Assert
        query.SectorId.Should().Be(sectorId);
    }

    [Fact]
    public void Query_WhenCreatedWithDifferentGuids_ShouldStoreDifferentValues()
    {
        // Arrange
        var sectorId1 = Guid.NewGuid();
        var sectorId2 = Guid.NewGuid();

        // Act
        var query1 = new GetUpcomingDutyScheduleSummariesQuery(sectorId1);
        var query2 = new GetUpcomingDutyScheduleSummariesQuery(sectorId2);

        // Assert
        query1.SectorId.Should().NotBe(query2.SectorId);
        query1.SectorId.Should().Be(sectorId1);
        query2.SectorId.Should().Be(sectorId2);
    }

    #endregion

    #region Result Tests

    [Fact]
    public void Result_WhenCreatedEmpty_ShouldBeEmpty()
    {
        // Arrange & Act
        var result = new GetUpcomingDutyScheduleSummariesResult();

        // Assert
        result.Itens.Should().BeEmpty();
    }

    [Fact]
    public void Result_WhenItemsAddedManually_ShouldStoreItems()
    {
        // Arrange
        var result = new GetUpcomingDutyScheduleSummariesResult();
        var item = new GetUpcomingDutyScheduleSummariesItemResult(
            Id: Guid.NewGuid(),
            Month: 6,
            Year: 2024
        );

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
        var result = new GetUpcomingDutyScheduleSummariesResult();

        // Act
        for (int i = 1; i <= 12; i++)
        {
            result.Itens.Add(new GetUpcomingDutyScheduleSummariesItemResult(
                Id: Guid.NewGuid(),
                Month: i,
                Year: 2024
            ));
        }

        // Assert
        result.Itens.Should().HaveCount(12);
    }

    [Fact]
    public void Result_WhenMultipleMonthsAndYears_ShouldStoreCorrectly()
    {
        // Arrange
        var result = new GetUpcomingDutyScheduleSummariesResult();
        var item1 = new GetUpcomingDutyScheduleSummariesItemResult(Guid.NewGuid(), 12, 2023);
        var item2 = new GetUpcomingDutyScheduleSummariesItemResult(Guid.NewGuid(), 1, 2024);
        var item3 = new GetUpcomingDutyScheduleSummariesItemResult(Guid.NewGuid(), 2, 2024);

        // Act
        result.Itens.Add(item1);
        result.Itens.Add(item2);
        result.Itens.Add(item3);

        // Assert
        result.Itens.Should().HaveCount(3);
        result.Itens.ElementAt(0).Month.Should().Be(12);
        result.Itens.ElementAt(0).Year.Should().Be(2023);
        result.Itens.ElementAt(1).Month.Should().Be(1);
        result.Itens.ElementAt(1).Year.Should().Be(2024);
        result.Itens.ElementAt(2).Month.Should().Be(2);
        result.Itens.ElementAt(2).Year.Should().Be(2024);
    }

    [Fact]
    public void Result_WhenItemsCleared_ShouldBeEmpty()
    {
        // Arrange
        var result = new GetUpcomingDutyScheduleSummariesResult();
        result.Itens.Add(new GetUpcomingDutyScheduleSummariesItemResult(Guid.NewGuid(), 6, 2024));
        result.Itens.Add(new GetUpcomingDutyScheduleSummariesItemResult(Guid.NewGuid(), 7, 2024));

        // Act
        result.Itens.Clear();

        // Assert
        result.Itens.Should().BeEmpty();
    }

    #endregion

    #region ItemResult Tests

    [Fact]
    public void ItemResult_WhenCreatedWithAllProperties_ShouldStoreCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var month = 6;
        var year = 2024;

        // Act
        var itemResult = new GetUpcomingDutyScheduleSummariesItemResult(id, month, year);

        // Assert
        itemResult.Id.Should().Be(id);
        itemResult.Month.Should().Be(month);
        itemResult.Year.Should().Be(year);
    }

    [Fact]
    public void ItemResult_WhenCreatedWithDifferentMonths_ShouldStoreDifferentValues()
    {
        // Arrange & Act
        var january = new GetUpcomingDutyScheduleSummariesItemResult(Guid.NewGuid(), 1, 2024);
        var december = new GetUpcomingDutyScheduleSummariesItemResult(Guid.NewGuid(), 12, 2024);

        // Assert
        january.Month.Should().Be(1);
        december.Month.Should().Be(12);
        january.Month.Should().NotBe(december.Month);
    }

    [Fact]
    public void ItemResult_WhenCreatedWithDifferentYears_ShouldStoreDifferentValues()
    {
        // Arrange & Act
        var year2023 = new GetUpcomingDutyScheduleSummariesItemResult(Guid.NewGuid(), 6, 2023);
        var year2024 = new GetUpcomingDutyScheduleSummariesItemResult(Guid.NewGuid(), 6, 2024);
        var year2025 = new GetUpcomingDutyScheduleSummariesItemResult(Guid.NewGuid(), 6, 2025);

        // Assert
        year2023.Year.Should().Be(2023);
        year2024.Year.Should().Be(2024);
        year2025.Year.Should().Be(2025);
    }

    [Fact]
    public void ItemResult_WhenCreatedWithAllMonths_ShouldStoreCorrectly()
    {
        // Arrange & Act
        var items = new List<GetUpcomingDutyScheduleSummariesItemResult>();
        for (int month = 1; month <= 12; month++)
        {
            items.Add(new GetUpcomingDutyScheduleSummariesItemResult(Guid.NewGuid(), month, 2024));
        }

        // Assert
        items.Should().HaveCount(12);
        items.Select(i => i.Month).Should().BeEquivalentTo(Enumerable.Range(1, 12));
        items.All(i => i.Year == 2024).Should().BeTrue();
    }

    [Fact]
    public void ItemResult_WhenCreatedWithEdgeCaseMonths_ShouldStoreCorrectly()
    {
        // Arrange & Act
        var minMonth = new GetUpcomingDutyScheduleSummariesItemResult(Guid.NewGuid(), 1, 2024);
        var maxMonth = new GetUpcomingDutyScheduleSummariesItemResult(Guid.NewGuid(), 12, 2024);

        // Assert
        minMonth.Month.Should().Be(1);
        maxMonth.Month.Should().Be(12);
    }

    [Fact]
    public void ItemResult_WhenUsingRecordEquality_ShouldCompareByValue()
    {
        // Arrange
        var id = Guid.NewGuid();
        var month = 6;
        var year = 2024;

        // Act
        var item1 = new GetUpcomingDutyScheduleSummariesItemResult(id, month, year);
        var item2 = new GetUpcomingDutyScheduleSummariesItemResult(id, month, year);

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
        var item1 = new GetUpcomingDutyScheduleSummariesItemResult(id1, 6, 2024);
        var item2 = new GetUpcomingDutyScheduleSummariesItemResult(id2, 6, 2024);

        // Assert
        item1.Should().NotBe(item2);
    }

    #endregion
}
