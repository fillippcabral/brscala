using Branef.BRPlantao.Application.Shifts.DTOs;
using Branef.BRPlantao.Application.DutyDefinitions.QueryHandlers;
using Branef.BRPlantao.Domain.DutyDefinitions.Enums;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.DutyDefinitions;

public class GetActiveDutyDefinitionsByInstitutionIdQueryHandlerTests
{
    [Fact]
    public void Query_WhenInstitutionIdIsSet_ShouldStoreInstitutionId()
    {
        // Arrange
        var institutionId = Guid.NewGuid();

        // Act
        var query = new GetActiveDutyDefinitionsByInstitutionIdQuery
        {
            InstitutionId = institutionId,
            SectorId = Guid.NewGuid()
        };

        // Assert
        query.InstitutionId.Should().Be(institutionId);
    }

    [Fact]
    public void Query_WhenSectorIdIsSet_ShouldStoreSectorId()
    {
        // Arrange
        var sectorId = Guid.NewGuid();

        // Act
        var query = new GetActiveDutyDefinitionsByInstitutionIdQuery
        {
            InstitutionId = Guid.NewGuid(),
            SectorId = sectorId
        };

        // Assert
        query.SectorId.Should().Be(sectorId);
    }

    [Fact]
    public void Query_WhenTypeIsFixed_ShouldSetCorrectly()
    {
        // Arrange & Act
        var query = new GetActiveDutyDefinitionsByInstitutionIdQuery
        {
            InstitutionId = Guid.NewGuid(),
            SectorId = Guid.NewGuid(),
            Type = DutyDefinitionTypeEnum.Fixed
        };

        // Assert
        query.Type.Should().Be(DutyDefinitionTypeEnum.Fixed);
    }

    [Fact]
    public void Query_WhenTypeIsNotSpecified_ShouldDefaultToFixed()
    {
        // Arrange & Act
        var query = new GetActiveDutyDefinitionsByInstitutionIdQuery
        {
            InstitutionId = Guid.NewGuid(),
            SectorId = Guid.NewGuid()
        };

        // Assert
        query.Type.Should().Be(DutyDefinitionTypeEnum.Fixed);
    }

    [Fact]
    public void Query_WhenMultipleFiltersAreSet_ShouldHaveAllFiltersDefined()
    {
        // Arrange
        var institutionId = Guid.NewGuid();
        var sectorId = Guid.NewGuid();

        // Act
        var query = new GetActiveDutyDefinitionsByInstitutionIdQuery
        {
            InstitutionId = institutionId,
            SectorId = sectorId,
            Type = DutyDefinitionTypeEnum.Fixed,
            Page = 2,
            PageSize = 15
        };

        // Assert
        query.InstitutionId.Should().Be(institutionId);
        query.SectorId.Should().Be(sectorId);
        query.Type.Should().Be(DutyDefinitionTypeEnum.Fixed);
        query.Page.Should().Be(2);
        query.PageSize.Should().Be(15);
    }

    [Fact]
    public void Result_WhenAddingItems_ShouldContainTheItems()
    {
        // Arrange
        var result = new GetActiveDutyDefinitionsByInstitutionIdResult
        {
            Page = 1,
            PageSize = 20
        };

        var shift1 = new ShiftDto
        {
            Id = Guid.NewGuid(),
            Name = "Morning Shift",
            StartTime = new TimeSpan(8, 0, 0),
            EndTime = new TimeSpan(14, 0, 0),
            ColorHex = "#FF5733"
        };

        var shift2 = new ShiftDto
        {
            Id = Guid.NewGuid(),
            Name = "Night Shift",
            StartTime = new TimeSpan(20, 0, 0),
            EndTime = new TimeSpan(8, 0, 0),
            ColorHex = "#3357FF"
        };

        var item1 = new GetActiveDutyDefinitionsByInstitutionIdResultItem
        {
            Id = Guid.NewGuid(),
            Name = "Emergency Duty",
            Shift = shift1
        };

        var item2 = new GetActiveDutyDefinitionsByInstitutionIdResultItem
        {
            Id = Guid.NewGuid(),
            Name = "ICU Duty",
            Shift = shift2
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
    public void Result_WhenSettingTotalCount_ShouldStoreCorrectly()
    {
        // Arrange
        var result = new GetActiveDutyDefinitionsByInstitutionIdResult
        {
            Page = 1,
            PageSize = 10,
            TotalCount = 50
        };

        // Assert
        result.TotalCount.Should().Be(50);
    }

    [Theory]
    [InlineData(100, 10, 10)]
    [InlineData(95, 10, 10)]
    [InlineData(25, 20, 2)]
    [InlineData(50, 25, 2)]
    [InlineData(1, 10, 1)]
    public void Result_WhenCalculatingTotalPages_ShouldCalculateCorrectlyForDifferentValues(
        int totalCount, int pageSize, int expectedTotalPages)
    {
        // Arrange
        var result = new GetActiveDutyDefinitionsByInstitutionIdResult
        {
            Page = 1,
            PageSize = pageSize,
            TotalCount = totalCount
        };

        // Act
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        // Assert
        result.TotalPages.Should().Be(expectedTotalPages);
    }

    [Fact]
    public void ResultItem_WhenCreated_ShouldStorePropertiesCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Cardiology Duty";
        var shift = new ShiftDto
        {
            Id = Guid.NewGuid(),
            Name = "Afternoon Shift",
            StartTime = new TimeSpan(14, 0, 0),
            EndTime = new TimeSpan(20, 0, 0),
            ColorHex = "#33FF57"
        };
        var day = DayOfWeek.Monday;

        // Act
        var item = new GetActiveDutyDefinitionsByInstitutionIdResultItem
        {
            Id = id,
            Name = name,
            Shift = shift,
            Day = day
        };

        // Assert
        item.Id.Should().Be(id);
        item.Name.Should().Be(name);
        item.Shift.Should().Be(shift);
        item.Day.Should().Be(day);
    }

    [Fact]
    public void DutyDefinitionShiftDto_WhenCreated_ShouldStoreAllPropertiesCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Morning Shift";
        var startTime = new TimeSpan(6, 0, 0);
        var endTime = new TimeSpan(12, 0, 0);
        var colorHex = "#FF0000";

        // Act
        var shift = new ShiftDto
        {
            Id = id,
            Name = name,
            StartTime = startTime,
            EndTime = endTime,
            ColorHex = colorHex
        };

        // Assert
        shift.Id.Should().Be(id);
        shift.Name.Should().Be(name);
        shift.StartTime.Should().Be(startTime);
        shift.EndTime.Should().Be(endTime);
        shift.ColorHex.Should().Be(colorHex);
    }

    [Fact]
    public void Result_WhenSettingPageAndPageSize_ShouldStoreCorrectly()
    {
        // Arrange & Act
        var result = new GetActiveDutyDefinitionsByInstitutionIdResult
        {
            Page = 3,
            PageSize = 25
        };

        // Assert
        result.Page.Should().Be(3);
        result.PageSize.Should().Be(25);
    }

    [Fact]
    public void Result_WhenInitialized_ShouldHaveEmptyItemsCollection()
    {
        // Arrange & Act
        var result = new GetActiveDutyDefinitionsByInstitutionIdResult
        {
            Page = 1,
            PageSize = 10
        };

        // Assert
        result.Itens.Should().NotBeNull();
        result.Itens.Should().BeEmpty();
    }

    [Fact]
    public void ResultItem_WhenDayIsSet_ShouldStoreDay()
    {
        // Arrange
        var day = DayOfWeek.Monday;

        // Act
        var item = new GetActiveDutyDefinitionsByInstitutionIdResultItem
        {
            Id = Guid.NewGuid(),
            Name = "Weekend Duty",
            Shift = new ShiftDto
            {
                Id = Guid.NewGuid(),
                Name = "Night Shift",
                StartTime = new TimeSpan(20, 0, 0),
                EndTime = new TimeSpan(8, 0, 0),
                ColorHex = "#3357FF"
            },
            Day = day
        };

        // Assert
        item.Day.Should().Be(day);
    }

    [Fact]
    public void ResultItem_WhenDayIsNull_ShouldAllowNullValue()
    {
        // Arrange & Act
        var item = new GetActiveDutyDefinitionsByInstitutionIdResultItem
        {
            Id = Guid.NewGuid(),
            Name = "On-Call Duty",
            Shift = new ShiftDto
            {
                Id = Guid.NewGuid(),
                Name = "Morning Shift",
                StartTime = new TimeSpan(8, 0, 0),
                EndTime = new TimeSpan(14, 0, 0),
                ColorHex = "#FF5733"
            },
            Day = null,
            ScheduledDate = DateTime.Today.AddDays(5)
        };

        // Assert
        item.Day.Should().BeNull();
    }

    [Theory]
    [InlineData(DayOfWeek.Monday)]
    [InlineData(DayOfWeek.Tuesday)]
    [InlineData(DayOfWeek.Wednesday)]
    [InlineData(DayOfWeek.Thursday)]
    [InlineData(DayOfWeek.Friday)]
    [InlineData(DayOfWeek.Saturday)]
    [InlineData(DayOfWeek.Sunday)]
    public void ResultItem_WhenDifferentDaysAreSet_ShouldStoreCorrectly(DayOfWeek day)
    {
        // Arrange
        var shift = new ShiftDto
        {
            Id = Guid.NewGuid(),
            Name = "Morning Shift",
            StartTime = new TimeSpan(8, 0, 0),
            EndTime = new TimeSpan(14, 0, 0),
            ColorHex = "#FF5733"
        };

        // Act
        var item = new GetActiveDutyDefinitionsByInstitutionIdResultItem
        {
            Id = Guid.NewGuid(),
            Name = $"Duty for {day}",
            Shift = shift,
            Day = day
        };

        // Assert
        item.Day.Should().Be(day);
    }

    [Fact]
    public void Result_WhenAddingItemsWithDays_ShouldContainTheItemsWithCorrectDays()
    {
        // Arrange
        var result = new GetActiveDutyDefinitionsByInstitutionIdResult
        {
            Page = 1,
            PageSize = 20
        };

        var shift1 = new ShiftDto
        {
            Id = Guid.NewGuid(),
            Name = "Morning Shift",
            StartTime = new TimeSpan(8, 0, 0),
            EndTime = new TimeSpan(14, 0, 0),
            ColorHex = "#FF5733"
        };

        var item1 = new GetActiveDutyDefinitionsByInstitutionIdResultItem
        {
            Id = Guid.NewGuid(),
            Name = "Emergency Duty",
            Shift = shift1,
            Day = DayOfWeek.Monday
        };

        var item2 = new GetActiveDutyDefinitionsByInstitutionIdResultItem
        {
            Id = Guid.NewGuid(),
            Name = "ICU Duty",
            Shift = shift1,
            Day = DayOfWeek.Saturday
        };

        // Act
        result.Itens.Add(item1);
        result.Itens.Add(item2);

        // Assert
        result.Itens.Should().HaveCount(2);
        result.Itens.First().Day.Should().Be(DayOfWeek.Monday);
        result.Itens.Last().Day.Should().Be(DayOfWeek.Saturday);
    }

    [Fact]
    public void ResultItem_WhenScheduledDateIsSet_ShouldStoreScheduledDate()
    {
        // Arrange
        var scheduledDate = DateTime.Today.AddDays(10);

        // Act
        var item = new GetActiveDutyDefinitionsByInstitutionIdResultItem
        {
            Id = Guid.NewGuid(),
            Name = "Extra Duty",
            Shift = new ShiftDto
            {
                Id = Guid.NewGuid(),
                Name = "Evening Shift",
                StartTime = new TimeSpan(14, 0, 0),
                EndTime = new TimeSpan(22, 0, 0),
                ColorHex = "#00FF00"
            },
            Day = null,
            ScheduledDate = scheduledDate
        };

        // Assert
        item.ScheduledDate.Should().Be(scheduledDate);
    }
}
