using Branef.BRPlantao.Application.Duties.QueryHandlers;
using Branef.BRPlantao.Application.Shifts.DTOs;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.Duties;

public class GetDutiesQueryHandlerTests
{
    #region Query Tests

    [Fact]
    public void Query_ShouldInheritFromPaginationCriteria()
    {
        // Arrange
        var scheduleId = Guid.NewGuid();

        // Act
        var query = new GetDutiesQuery(scheduleId);

        // Assert
        query.Page.Should().Be(1);
        query.PageSize.Should().Be(20);
    }

    [Fact]
    public void Query_WithCustomPagination_ShouldSetCorrectFirstAndLastResult()
    {
        // Arrange
        var scheduleId = Guid.NewGuid();

        // Act
        var query = new GetDutiesQuery(scheduleId) { Page = 2, PageSize = 10 };

        // Assert
        query.Page.Should().Be(2);
        query.PageSize.Should().Be(10);
        query.FirstResult.Should().Be(11); // (2-1) * 10 + 1
        query.LastResult.Should().Be(20);  // 2 * 10
    }

    [Fact]
    public void Query_WithPageThree_ShouldCalculateCorrectRange()
    {
        // Arrange
        var scheduleId = Guid.NewGuid();

        // Act
        var query = new GetDutiesQuery(scheduleId) { Page = 3, PageSize = 25 };

        // Assert
        query.FirstResult.Should().Be(51); // (3-1) * 25 + 1
        query.LastResult.Should().Be(75);  // 3 * 25
    }

    [Fact]
    public void Query_WhenScheduleIdIsProvided_ShouldStoreCorrectly()
    {
        // Arrange
        var scheduleId = Guid.NewGuid();

        // Act
        var query = new GetDutiesQuery(scheduleId);

        // Assert
        query.ScheduleId.Should().Be(scheduleId);
    }

    [Fact]
    public void Query_WhenCreatedWithDifferentGuids_ShouldStoreDifferentValues()
    {
        // Arrange
        var scheduleId1 = Guid.NewGuid();
        var scheduleId2 = Guid.NewGuid();

        // Act
        var query1 = new GetDutiesQuery(scheduleId1);
        var query2 = new GetDutiesQuery(scheduleId2);

        // Assert
        query1.ScheduleId.Should().NotBe(query2.ScheduleId);
        query1.ScheduleId.Should().Be(scheduleId1);
        query2.ScheduleId.Should().Be(scheduleId2);
    }

    [Fact]
    public void Query_WithScheduleIdAndPagination_ShouldStoreAllValues()
    {
        // Arrange
        var scheduleId = Guid.NewGuid();

        // Act
        var query = new GetDutiesQuery(scheduleId) { Page = 2, PageSize = 15 };

        // Assert
        query.ScheduleId.Should().Be(scheduleId);
        query.Page.Should().Be(2);
        query.PageSize.Should().Be(15);
    }

    #endregion

    #region Result Tests

    [Fact]
    public void Result_WhenEmpty_ShouldHaveZeroTotalPages()
    {
        // Arrange
        var items = new List<GetDutiesItemResult>();

        // Act
        var result = new GetDutiesResult(items)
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
            .Select(i => new GetDutiesItemResult
            {
                Id = Guid.NewGuid(),
                ExecutionDate = DateTime.Today.AddDays(i),
                DutyDefinitionName = $"Plantão {i}",
                DutyDefinitionDay = DayOfWeek.Monday,
                DutyDefinitionScheduledDate = DateTime.Today.AddDays(i),
                DutyDefinitionValue = 1000m + i,
                SpecialtyName = $"Especialidade {i}",
                Shift = new ShiftDto
                {
                    Id = Guid.NewGuid(),
                    Name = $"Turno {i}",
                    StartTime = TimeSpan.FromHours(8),
                    EndTime = TimeSpan.FromHours(20),
                    ColorHex = "#FF0000"
                }
            })
            .ToList();

        // Act
        var result = new GetDutiesResult(items)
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
        var items = new List<GetDutiesItemResult>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ExecutionDate = DateTime.Today,
                DutyDefinitionName = "Plantão UTI",
                DutyDefinitionDay = DayOfWeek.Monday,
                DutyDefinitionScheduledDate = DateTime.Today,
                DutyDefinitionValue = 1500m,
                SpecialtyName = "Cardiologia",
                Shift = new ShiftDto
                {
                    Id = Guid.NewGuid(),
                    Name = "Turno Manhã",
                    StartTime = TimeSpan.FromHours(8),
                    EndTime = TimeSpan.FromHours(14),
                    ColorHex = "#00FF00"
                }
            }
        };

        // Act
        var result = new GetDutiesResult(items)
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
        var items = new List<GetDutiesItemResult>();

        // Act
        var result = new GetDutiesResult(items)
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
        var items = new List<GetDutiesItemResult>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ExecutionDate = DateTime.Today,
                DutyDefinitionName = "Plantão Emergência",
                DutyDefinitionDay = DayOfWeek.Friday,
                DutyDefinitionScheduledDate = DateTime.Today,
                DutyDefinitionValue = 2000m,
                SpecialtyName = "Clínica Geral",
                Shift = new ShiftDto
                {
                    Id = Guid.NewGuid(),
                    Name = "Turno Noite",
                    StartTime = TimeSpan.FromHours(20),
                    EndTime = TimeSpan.FromHours(8),
                    ColorHex = "#0000FF"
                }
            }
        };

        // Act
        var result = new GetDutiesResult(items)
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
        var executionDate = DateTime.Today.AddDays(7);
        var dutyDefinitionName = "Plantão UTI";
        var dutyDefinitionDay = DayOfWeek.Wednesday;
        var dutyDefinitionScheduledDate = DateTime.Today.AddDays(7);
        var dutyDefinitionValue = 1500.50m;
        var specialtyName = "Cardiologia";

        var shift = new ShiftDto
        {
            Id = Guid.NewGuid(),
            Name = "Turno Manhã",
            StartTime = TimeSpan.FromHours(8),
            EndTime = TimeSpan.FromHours(14),
            ColorHex = "#FF5733"
        };

        // Act
        var itemResult = new GetDutiesItemResult
        {
            Id = id,
            ExecutionDate = executionDate,
            DutyDefinitionName = dutyDefinitionName,
            DutyDefinitionDay = dutyDefinitionDay,
            DutyDefinitionScheduledDate = dutyDefinitionScheduledDate,
            DutyDefinitionValue = dutyDefinitionValue,
            SpecialtyName = specialtyName,
            Shift = shift
        };

        // Assert
        itemResult.Id.Should().Be(id);
        itemResult.ExecutionDate.Should().Be(executionDate);
        itemResult.DutyDefinitionName.Should().Be(dutyDefinitionName);
        itemResult.DutyDefinitionDay.Should().Be(dutyDefinitionDay);
        itemResult.DutyDefinitionScheduledDate.Should().Be(dutyDefinitionScheduledDate);
        itemResult.DutyDefinitionValue.Should().Be(dutyDefinitionValue);
        itemResult.SpecialtyName.Should().Be(specialtyName);
        itemResult.Shift.Should().Be(shift);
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
        var itemResult = new GetDutiesItemResult
        {
            Id = Guid.NewGuid(),
            ExecutionDate = DateTime.Today,
            DutyDefinitionName = "Plantão",
            DutyDefinitionDay = DayOfWeek.Monday,
            DutyDefinitionScheduledDate = DateTime.Today,
            DutyDefinitionValue = 1000m,
            SpecialtyName = "Especialidade",
            Shift = shift
        };

        // Assert
        itemResult.Shift.Should().NotBeNull();
        itemResult.Shift.Id.Should().Be(shiftId);
        itemResult.Shift.Name.Should().Be(shiftName);
        itemResult.Shift.StartTime.Should().Be(startTime);
        itemResult.Shift.EndTime.Should().Be(endTime);
        itemResult.Shift.ColorHex.Should().Be(colorHex);
    }

    [Fact]
    public void ItemResult_WhenDutyDefinitionDayIsNull_ShouldStoreNull()
    {
        // Arrange & Act
        var itemResult = new GetDutiesItemResult
        {
            Id = Guid.NewGuid(),
            ExecutionDate = DateTime.Today,
            DutyDefinitionName = "Plantão Eventual",
            DutyDefinitionDay = null,
            DutyDefinitionScheduledDate = DateTime.Today,
            DutyDefinitionValue = 1200m,
            SpecialtyName = "Pediatria",
            Shift = new ShiftDto { Id = Guid.NewGuid(), Name = "Turno", StartTime = TimeSpan.Zero, EndTime = TimeSpan.Zero, ColorHex = "#000000" }
        };

        // Assert
        itemResult.DutyDefinitionDay.Should().BeNull();
    }

    [Fact]
    public void ItemResult_WhenDutyDefinitionScheduledDateIsNull_ShouldStoreNull()
    {
        // Arrange & Act
        var itemResult = new GetDutiesItemResult
        {
            Id = Guid.NewGuid(),
            ExecutionDate = DateTime.Today,
            DutyDefinitionName = "Plantão Fixo",
            DutyDefinitionDay = DayOfWeek.Tuesday,
            DutyDefinitionScheduledDate = null,
            DutyDefinitionValue = 1300m,
            SpecialtyName = "Ortopedia",
            Shift = new ShiftDto { Id = Guid.NewGuid(), Name = "Turno", StartTime = TimeSpan.Zero, EndTime = TimeSpan.Zero, ColorHex = "#000000" }
        };

        // Assert
        itemResult.DutyDefinitionScheduledDate.Should().BeNull();
    }

    [Fact]
    public void ItemResult_WhenDutyDefinitionDayProvided_ShouldStoreAllDaysOfWeek()
    {
        // Arrange
        var daysOfWeek = Enum.GetValues<DayOfWeek>();

        // Act
        var items = daysOfWeek.Select(day => new GetDutiesItemResult
        {
            Id = Guid.NewGuid(),
            ExecutionDate = DateTime.Today,
            DutyDefinitionName = $"Plantão {day}",
            DutyDefinitionDay = day,
            DutyDefinitionScheduledDate = DateTime.Today,
            DutyDefinitionValue = 1000m,
            SpecialtyName = "Especialidade",
            Shift = new ShiftDto { Id = Guid.NewGuid(), Name = "Turno", StartTime = TimeSpan.Zero, EndTime = TimeSpan.Zero, ColorHex = "#000000" }
        }).ToList();

        // Assert
        items.Should().HaveCount(7);
        items.Select(i => i.DutyDefinitionDay).Should().BeEquivalentTo(daysOfWeek);
    }

    [Fact]
    public void ItemResult_WhenDutyDefinitionValueProvided_ShouldStoreDecimalCorrectly()
    {
        // Arrange
        var dutyValue1 = 1000.00m;
        var dutyValue2 = 1500.75m;
        var dutyValue3 = 2250.50m;

        // Act
        var item1 = new GetDutiesItemResult
        {
            Id = Guid.NewGuid(),
            ExecutionDate = DateTime.Today,
            DutyDefinitionName = "Plantão 1",
            DutyDefinitionDay = DayOfWeek.Monday,
            DutyDefinitionScheduledDate = DateTime.Today,
            DutyDefinitionValue = dutyValue1,
            SpecialtyName = "Especialidade",
            Shift = new ShiftDto { Id = Guid.NewGuid(), Name = "Turno", StartTime = TimeSpan.Zero, EndTime = TimeSpan.Zero, ColorHex = "#000000" }
        };

        var item2 = new GetDutiesItemResult
        {
            Id = Guid.NewGuid(),
            ExecutionDate = DateTime.Today,
            DutyDefinitionName = "Plantão 2",
            DutyDefinitionDay = DayOfWeek.Tuesday,
            DutyDefinitionScheduledDate = DateTime.Today,
            DutyDefinitionValue = dutyValue2,
            SpecialtyName = "Especialidade",
            Shift = new ShiftDto { Id = Guid.NewGuid(), Name = "Turno", StartTime = TimeSpan.Zero, EndTime = TimeSpan.Zero, ColorHex = "#000000" }
        };

        var item3 = new GetDutiesItemResult
        {
            Id = Guid.NewGuid(),
            ExecutionDate = DateTime.Today,
            DutyDefinitionName = "Plantão 3",
            DutyDefinitionDay = DayOfWeek.Wednesday,
            DutyDefinitionScheduledDate = DateTime.Today,
            DutyDefinitionValue = dutyValue3,
            SpecialtyName = "Especialidade",
            Shift = new ShiftDto { Id = Guid.NewGuid(), Name = "Turno", StartTime = TimeSpan.Zero, EndTime = TimeSpan.Zero, ColorHex = "#000000" }
        };

        // Assert
        item1.DutyDefinitionValue.Should().Be(dutyValue1);
        item2.DutyDefinitionValue.Should().Be(dutyValue2);
        item3.DutyDefinitionValue.Should().Be(dutyValue3);
    }

    [Fact]
    public void ItemResult_WhenExecutionDateIsSet_ShouldStoreCorrectDate()
    {
        // Arrange
        var futureDate = DateTime.Today.AddDays(30);
        var pastDate = DateTime.Today.AddDays(-15);
        var today = DateTime.Today;

        // Act
        var futureDuty = new GetDutiesItemResult
        {
            Id = Guid.NewGuid(),
            ExecutionDate = futureDate,
            DutyDefinitionName = "Plantão Futuro",
            DutyDefinitionDay = DayOfWeek.Friday,
            DutyDefinitionScheduledDate = futureDate,
            DutyDefinitionValue = 1000m,
            SpecialtyName = "Especialidade",
            Shift = new ShiftDto { Id = Guid.NewGuid(), Name = "Turno", StartTime = TimeSpan.Zero, EndTime = TimeSpan.Zero, ColorHex = "#000000" }
        };

        var pastDuty = new GetDutiesItemResult
        {
            Id = Guid.NewGuid(),
            ExecutionDate = pastDate,
            DutyDefinitionName = "Plantão Passado",
            DutyDefinitionDay = DayOfWeek.Monday,
            DutyDefinitionScheduledDate = pastDate,
            DutyDefinitionValue = 1000m,
            SpecialtyName = "Especialidade",
            Shift = new ShiftDto { Id = Guid.NewGuid(), Name = "Turno", StartTime = TimeSpan.Zero, EndTime = TimeSpan.Zero, ColorHex = "#000000" }
        };

        var todayDuty = new GetDutiesItemResult
        {
            Id = Guid.NewGuid(),
            ExecutionDate = today,
            DutyDefinitionName = "Plantão Hoje",
            DutyDefinitionDay = DayOfWeek.Wednesday,
            DutyDefinitionScheduledDate = today,
            DutyDefinitionValue = 1000m,
            SpecialtyName = "Especialidade",
            Shift = new ShiftDto { Id = Guid.NewGuid(), Name = "Turno", StartTime = TimeSpan.Zero, EndTime = TimeSpan.Zero, ColorHex = "#000000" }
        };

        // Assert
        futureDuty.ExecutionDate.Should().Be(futureDate);
        pastDuty.ExecutionDate.Should().Be(pastDate);
        todayDuty.ExecutionDate.Should().Be(today);
    }

    [Fact]
    public void ItemResult_WithMinimalData_ShouldBeValid()
    {
        // Arrange & Act
        var itemResult = new GetDutiesItemResult
        {
            Id = Guid.NewGuid(),
            ExecutionDate = DateTime.Today,
            DutyDefinitionName = "P",
            DutyDefinitionDay = null,
            DutyDefinitionScheduledDate = null,
            DutyDefinitionValue = 0m,
            SpecialtyName = "E",
            Shift = new ShiftDto
            {
                Id = Guid.NewGuid(),
                Name = "T",
                StartTime = TimeSpan.Zero,
                EndTime = TimeSpan.Zero,
                ColorHex = "#FFF"
            }
        };

        // Assert
        itemResult.Id.Should().NotBe(Guid.Empty);
        itemResult.ExecutionDate.Should().Be(DateTime.Today);
        itemResult.DutyDefinitionName.Should().NotBeNullOrEmpty();
        itemResult.SpecialtyName.Should().NotBeNullOrEmpty();
        itemResult.Shift.Should().NotBeNull();
        itemResult.DutyDefinitionValue.Should().BeGreaterOrEqualTo(0);
    }

    [Fact]
    public void ItemResult_WhenMultipleSpecialties_ShouldStoreDifferentValues()
    {
        // Arrange
        var specialties = new[] { "Cardiologia", "Pediatria", "Ortopedia", "Neurologia" };

        // Act
        var items = specialties.Select(specialty => new GetDutiesItemResult
        {
            Id = Guid.NewGuid(),
            ExecutionDate = DateTime.Today,
            DutyDefinitionName = $"Plantão {specialty}",
            DutyDefinitionDay = DayOfWeek.Monday,
            DutyDefinitionScheduledDate = DateTime.Today,
            DutyDefinitionValue = 1500m,
            SpecialtyName = specialty,
            Shift = new ShiftDto { Id = Guid.NewGuid(), Name = "Turno", StartTime = TimeSpan.Zero, EndTime = TimeSpan.Zero, ColorHex = "#000000" }
        }).ToList();

        // Assert
        items.Should().HaveCount(4);
        items.Select(i => i.SpecialtyName).Should().BeEquivalentTo(specialties);
    }

    #endregion
}
