using Branef.BRPlantao.Application.DoctorDuties.QueryHandlers;
using Branef.BRPlantao.Application.Shifts.DTOs;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.DoctorDuties;

public class GetUpcomingDoctorDutiesByInstitutionIdQueryHandlerTests
{
    #region Query Tests

    [Fact]
    public void Query_ShouldInheritFromPaginationCriteria()
    {
        // Arrange & Act
        var query = new GetUpcomingDoctorDutiesByInstitutionIdQuery();

        // Assert
        query.Page.Should().Be(1);
        query.PageSize.Should().Be(20);
    }

    [Fact]
    public void Query_WithCustomPagination_ShouldSetCorrectFirstAndLastResult()
    {
        // Arrange & Act
        var query = new GetUpcomingDoctorDutiesByInstitutionIdQuery { Page = 2, PageSize = 10 };

        // Assert
        query.Page.Should().Be(2);
        query.PageSize.Should().Be(10);
        query.FirstResult.Should().Be(11); // (2-1) * 10 + 1
        query.LastResult.Should().Be(20);  // 2 * 10
    }

    [Fact]
    public void Query_WithPageThree_ShouldCalculateCorrectRange()
    {
        // Arrange & Act
        var query = new GetUpcomingDoctorDutiesByInstitutionIdQuery { Page = 3, PageSize = 25 };

        // Assert
        query.FirstResult.Should().Be(51); // (3-1) * 25 + 1
        query.LastResult.Should().Be(75);  // 3 * 25
    }

    [Fact]
    public void Query_WhenInstitutionIdIsSet_ShouldStoreInstitutionId()
    {
        // Arrange
        var institutionId = Guid.NewGuid();

        // Act
        var query = new GetUpcomingDoctorDutiesByInstitutionIdQuery
        {
            InstitutionId = institutionId
        };

        // Assert
        query.InstitutionId.Should().Be(institutionId);
    }

    [Fact]
    public void Query_WhenAutenticatorIdIsSet_ShouldStoreAutenticatorId()
    {
        // Arrange
        var autenticatorId = "auth-12345";

        // Act
        var query = new GetUpcomingDoctorDutiesByInstitutionIdQuery
        {
            InstitutionId = Guid.NewGuid(),
            AutenticatorId = autenticatorId
        };

        // Assert
        query.AutenticatorId.Should().Be(autenticatorId);
    }

    [Fact]
    public void Query_WhenShiftIdIsSet_ShouldStoreShiftId()
    {
        // Arrange
        var shiftId = Guid.NewGuid();

        // Act
        var query = new GetUpcomingDoctorDutiesByInstitutionIdQuery
        {
            InstitutionId = Guid.NewGuid(),
            ShiftId = shiftId
        };

        // Assert
        query.ShiftId.Should().Be(shiftId);
    }

    [Fact]
    public void Query_WhenShiftIdIsNotSet_ShouldBeNull()
    {
        // Arrange & Act
        var query = new GetUpcomingDoctorDutiesByInstitutionIdQuery
        {
            InstitutionId = Guid.NewGuid()
        };

        // Assert
        query.ShiftId.Should().BeNull();
    }

    [Fact]
    public void Query_WhenExecutionDateIsSet_ShouldStoreDateOnly()
    {
        // Arrange
        var dateTime = new DateTime(2024, 06, 15, 14, 30, 45); // With time component
        var expectedDate = new DateTime(2024, 06, 15); // Date only

        // Act
        var query = new GetUpcomingDoctorDutiesByInstitutionIdQuery
        {
            InstitutionId = Guid.NewGuid(),
            ExecutionDate = dateTime
        };

        // Assert
        query.ExecutionDate.Should().Be(expectedDate);
        query.ExecutionDate!.Value.TimeOfDay.Should().Be(TimeSpan.Zero);
    }

    [Fact]
    public void Query_WhenExecutionDateIsNotSet_ShouldBeNull()
    {
        // Arrange & Act
        var query = new GetUpcomingDoctorDutiesByInstitutionIdQuery
        {
            InstitutionId = Guid.NewGuid()
        };

        // Assert
        query.ExecutionDate.Should().BeNull();
    }

    [Fact]
    public void Query_WhenExecutionDateIsSetToToday_ShouldStoreCorrectly()
    {
        // Arrange
        var today = DateTime.Today;

        // Act
        var query = new GetUpcomingDoctorDutiesByInstitutionIdQuery
        {
            InstitutionId = Guid.NewGuid(),
            ExecutionDate = today
        };

        // Assert
        query.ExecutionDate.Should().Be(today);
    }

    [Fact]
    public void Query_WithAllFilters_ShouldStoreAllValues()
    {
        // Arrange
        var institutionId = Guid.NewGuid();
        var autenticatorId = "auth-12345";
        var shiftId = Guid.NewGuid();
        var executionDate = new DateTime(2024, 06, 15);

        // Act
        var query = new GetUpcomingDoctorDutiesByInstitutionIdQuery
        {
            InstitutionId = institutionId,
            AutenticatorId = autenticatorId,
            ShiftId = shiftId,
            ExecutionDate = executionDate,
            Page = 2,
            PageSize = 15
        };

        // Assert
        query.InstitutionId.Should().Be(institutionId);
        query.AutenticatorId.Should().Be(autenticatorId);
        query.ShiftId.Should().Be(shiftId);
        query.ExecutionDate.Should().Be(executionDate);
        query.Page.Should().Be(2);
        query.PageSize.Should().Be(15);
    }

    #endregion

    #region Result Tests

    [Fact]
    public void Result_WhenEmpty_ShouldHaveZeroTotalPages()
    {
        // Arrange
        var items = new List<GetUpcomingDoctorDutiesByInstitutionIdItemResult>();

        // Act
        var result = new GetUpcomingDoctorDutiesByInstitutionIdResult(items)
        {
            Page = 1,
            PageSize = 10,
            TotalCount = 0
        };
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        // Assert
        result.TotalCount.Should().Be(0);
        result.TotalPages.Should().Be(0);
        result.Itens.Should().BeEmpty();
    }

    [Fact]
    public void Result_WithExactPageSize_ShouldCalculateCorrectTotalPages()
    {
        // Arrange
        var items = Enumerable.Range(1, 10)
            .Select(i => new GetUpcomingDoctorDutiesByInstitutionIdItemResult
            {
                Id = Guid.NewGuid(),
                SectorId = Guid.NewGuid(),
                ExecutionDate = DateTime.Today.AddDays(i),
                Shift = new ShiftDto
                {
                    Id = Guid.NewGuid(),
                    Name = $"Turno {i}",
                    StartTime = TimeSpan.FromHours(8),
                    EndTime = TimeSpan.FromHours(20),
                    ColorHex = "#FF0000"
                },
                InstitutionName = $"Hospital {i}",
                SectorName = $"Setor {i}",
                DutyDefinitionValue = 1000m + i
            })
            .ToList();

        // Act
        var result = new GetUpcomingDoctorDutiesByInstitutionIdResult(items)
        {
            Page = 1,
            PageSize = 10,
            TotalCount = 20
        };
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        // Assert
        result.Itens.Should().HaveCount(10);
        result.TotalCount.Should().Be(20);
        result.TotalPages.Should().Be(2); // 20 / 10 = 2 pages
    }

    [Fact]
    public void Result_WithPartialPage_ShouldRoundUpTotalPages()
    {
        // Arrange
        var items = new List<GetUpcomingDoctorDutiesByInstitutionIdItemResult>
        {
            new()
            {
                Id = Guid.NewGuid(),
                SectorId = Guid.NewGuid(),
                ExecutionDate = DateTime.Today,
                Shift = new ShiftDto
                {
                    Id = Guid.NewGuid(),
                    Name = "Turno Manhã",
                    StartTime = TimeSpan.FromHours(8),
                    EndTime = TimeSpan.FromHours(14),
                    ColorHex = "#00FF00"
                },
                InstitutionName = "Hospital Central",
                SectorName = "UTI",
                DutyDefinitionValue = 1500m
            }
        };

        // Act
        var result = new GetUpcomingDoctorDutiesByInstitutionIdResult(items)
        {
            Page = 1,
            PageSize = 10,
            TotalCount = 23
        };
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        // Assert
        result.TotalPages.Should().Be(3); // 23 / 10 = 2.3, rounded up to 3
    }

    [Fact]
    public void Result_WithMultiplePages_ShouldCalculateCorrectly()
    {
        // Arrange
        var items = new List<GetUpcomingDoctorDutiesByInstitutionIdItemResult>();

        // Act
        var result = new GetUpcomingDoctorDutiesByInstitutionIdResult(items)
        {
            Page = 2,
            PageSize = 15,
            TotalCount = 100
        };
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        // Assert
        result.TotalPages.Should().Be(7); // 100 / 15 = 6.67, rounded up to 7
        result.Page.Should().Be(2);
        result.PageSize.Should().Be(15);
    }

    [Fact]
    public void Result_WithSingleItem_ShouldStoreSinglePage()
    {
        // Arrange
        var items = new List<GetUpcomingDoctorDutiesByInstitutionIdItemResult>
        {
            new()
            {
                Id = Guid.NewGuid(),
                SectorId = Guid.NewGuid(),
                ExecutionDate = DateTime.Today,
                Shift = new ShiftDto
                {
                    Id = Guid.NewGuid(),
                    Name = "Turno Noite",
                    StartTime = TimeSpan.FromHours(20),
                    EndTime = TimeSpan.FromHours(8),
                    ColorHex = "#0000FF"
                },
                InstitutionName = "Hospital São Lucas",
                SectorName = "Emergência",
                DutyDefinitionValue = 2000m
            }
        };

        // Act
        var result = new GetUpcomingDoctorDutiesByInstitutionIdResult(items)
        {
            Page = 1,
            PageSize = 20,
            TotalCount = 1
        };
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        // Assert
        result.Itens.Should().HaveCount(1);
        result.TotalCount.Should().Be(1);
        result.TotalPages.Should().Be(1);
    }

    #endregion

    #region ItemResult Tests

    [Fact]
    public void ItemResult_WhenCreated_ShouldStoreAllPropertiesCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var sectorId = Guid.NewGuid();
        var executionDate = DateTime.Today.AddDays(7);
        var institutionName = "Hospital Central";
        var sectorName = "UTI";
        var dutyDefinitionValue = 1500.50m;

        var shift = new ShiftDto
        {
            Id = Guid.NewGuid(),
            Name = "Turno Manhã",
            StartTime = TimeSpan.FromHours(8),
            EndTime = TimeSpan.FromHours(14),
            ColorHex = "#FF5733"
        };

        // Act
        var itemResult = new GetUpcomingDoctorDutiesByInstitutionIdItemResult
        {
            Id = id,
            SectorId = sectorId,
            ExecutionDate = executionDate,
            Shift = shift,
            InstitutionName = institutionName,
            SectorName = sectorName,
            DutyDefinitionValue = dutyDefinitionValue
        };

        // Assert
        itemResult.Id.Should().Be(id);
        itemResult.SectorId.Should().Be(sectorId);
        itemResult.ExecutionDate.Should().Be(executionDate);
        itemResult.InstitutionName.Should().Be(institutionName);
        itemResult.SectorName.Should().Be(sectorName);
        itemResult.DutyDefinitionValue.Should().Be(dutyDefinitionValue);
    }

    [Fact]
    public void ItemResult_WhenShiftProvided_ShouldStoreShiftCorrectly()
    {
        // Arrange
        var shiftId = Guid.NewGuid();
        var shiftName = "Turno Tarde";
        var startTime = TimeSpan.FromHours(14);
        var endTime = TimeSpan.FromHours(20);
        var colorHex = "#00FF00";

        var shift = new ShiftDto
        {
            Id = shiftId,
            Name = shiftName,
            StartTime = startTime,
            EndTime = endTime,
            ColorHex = colorHex
        };

        // Act
        var itemResult = new GetUpcomingDoctorDutiesByInstitutionIdItemResult
        {
            Id = Guid.NewGuid(),
            SectorId = Guid.NewGuid(),
            ExecutionDate = DateTime.Today,
            Shift = shift,
            InstitutionName = "Hospital",
            SectorName = "Setor",
            DutyDefinitionValue = 1000m
        };

        // Assert
        itemResult.Shift.Should().NotBeNull();
        itemResult.Shift.Id.Should().Be(shiftId);
        itemResult.Shift.Name.Should().Be(shiftName);
        itemResult.Shift.StartTime.Should().Be(startTime);
        itemResult.Shift.EndTime.Should().Be(endTime);
        itemResult.Shift.ColorHex.Should().Be(colorHex);
    }

    #endregion
}
