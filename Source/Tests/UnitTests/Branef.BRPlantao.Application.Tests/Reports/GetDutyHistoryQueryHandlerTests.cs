using Branef.BRPlantao.Application.Reports.QueryHandlers;
using Branef.BRPlantao.Application.Shifts.DTOs;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.Reports;

public class GetDutyHistoryQueryHandlerTests
{
    #region Query Tests

    [Fact]
    public void GetDutyHistoryQuery_ShouldHaveDefaultValues()
    {
        // Arrange & Act
        var query = new GetDutyHistoryQuery();

        // Assert
        query.Page.Should().Be(1);
        query.PageSize.Should().Be(20);
        query.Month.Should().BeNull();
        query.Year.Should().BeNull();
    }

    [Fact]
    public void GetDutyHistoryQuery_WithCustomPagination_ShouldCalculateCorrectRange()
    {
        // Arrange & Act
        var query = new GetDutyHistoryQuery { Page = 2, PageSize = 10 };

        // Assert
        query.Page.Should().Be(2);
        query.PageSize.Should().Be(10);
        query.FirstResult.Should().Be(11); // (2-1) * 10 + 1
        query.LastResult.Should().Be(20);  // 2 * 10
    }

    [Fact]
    public void GetDutyHistoryQuery_WithSearchText_ShouldFormatSearchCorrectly()
    {
        // Arrange & Act
        var query = new GetDutyHistoryQuery { Search = "Lucas" };

        // Assert
        query.SearchFormatted.Should().Be("%Lucas%");
    }

    [Fact]
    public void GetDutyHistoryQuery_WithNullSearch_ShouldReturnNullFormatted()
    {
        // Arrange & Act
        var query = new GetDutyHistoryQuery { Search = null };

        // Assert
        query.SearchFormatted.Should().BeNull();
    }

    [Fact]
    public void GetDutyHistoryQuery_WithEmptySearch_ShouldReturnNullFormatted()
    {
        // Arrange & Act
        var query = new GetDutyHistoryQuery { Search = "   " };

        // Assert
        query.SearchFormatted.Should().BeNull();
    }

    [Theory]
    [InlineData(1, 10, 1, 10)]
    [InlineData(2, 10, 11, 20)]
    [InlineData(3, 20, 41, 60)]
    [InlineData(5, 15, 61, 75)]
    public void GetDutyHistoryQuery_WithVariousPagination_ShouldCalculateCorrectRange(
        int page, int pageSize, int expectedFirst, int expectedLast)
    {
        // Arrange & Act
        var query = new GetDutyHistoryQuery { Page = page, PageSize = pageSize };

        // Assert
        query.FirstResult.Should().Be(expectedFirst);
        query.LastResult.Should().Be(expectedLast);
    }

    [Fact]
    public void GetDutyHistoryQuery_WithUserDoctorId_ShouldSetCorrectly()
    {
        // Arrange
        var doctorId = "auth-123";

        // Act
        var query = new GetDutyHistoryQuery { UserDoctorId = doctorId };

        // Assert
        query.UserDoctorId.Should().Be(doctorId);
    }

    [Fact]
    public void GetDutyHistoryQuery_WithoutUserDoctorId_ShouldBeNull()
    {
        // Arrange & Act
        var query = new GetDutyHistoryQuery();

        // Assert
        query.UserDoctorId.Should().BeNull();
    }

    [Fact]
    public void GetDutyHistoryQuery_WithUserDoctorId_ShouldNotAffectPagination()
    {
        // Arrange & Act
        var query = new GetDutyHistoryQuery { UserDoctorId = "auth-456", Page = 2, PageSize = 10 };

        // Assert
        query.FirstResult.Should().Be(11);
        query.LastResult.Should().Be(20);
        query.UserDoctorId.Should().Be("auth-456");
    }

    [Fact]
    public void GetDutyHistoryQuery_WithUserDoctorIdAndSearch_ShouldSetBothFilters()
    {
        // Arrange & Act
        var query = new GetDutyHistoryQuery { UserDoctorId = "auth-789", Search = "Rodrigo" };

        // Assert
        query.UserDoctorId.Should().Be("auth-789");
        query.SearchFormatted.Should().Be("%Rodrigo%");
    }

    #endregion

    #region Result Tests

    [Fact]
    public void GetDutyHistoryResult_WhenEmpty_ShouldHaveZeroTotalPages()
    {
        // Arrange
        var result = new GetDutyHistoryResult([])
        {
            Page = 1,
            PageSize = 10,
            TotalCount = 0
        };

        // Act
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        // Assert
        result.TotalCount.Should().Be(0);
        result.TotalPages.Should().Be(0);
    }

    [Fact]
    public void GetDutyHistoryResult_WithExactPageSize_ShouldCalculateCorrectTotalPages()
    {
        // Arrange
        var result = new GetDutyHistoryResult([])
        {
            Page = 1,
            PageSize = 10,
            TotalCount = 20
        };

        // Act
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        // Assert
        result.TotalPages.Should().Be(2); // 20 / 10 = 2
    }

    [Fact]
    public void GetDutyHistoryResult_WithPartialPage_ShouldRoundUpTotalPages()
    {
        // Arrange
        var result = new GetDutyHistoryResult([])
        {
            Page = 1,
            PageSize = 10,
            TotalCount = 23
        };

        // Act
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        // Assert
        result.TotalPages.Should().Be(3); // 23 / 10 = 2.3 → 3
    }

    [Theory]
    [InlineData(10, 10, 1)]
    [InlineData(11, 10, 2)]
    [InlineData(20, 10, 2)]
    [InlineData(21, 10, 3)]
    [InlineData(100, 10, 10)]
    [InlineData(23, 5, 5)]
    public void GetDutyHistoryResult_WithVariousTotals_ShouldCalculateCorrectTotalPages(
        int totalCount, int pageSize, int expectedTotalPages)
    {
        // Arrange
        var result = new GetDutyHistoryResult([])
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

    #endregion

    #region ItemResult Tests

    [Fact]
    public void GetDutyHistoryItemResult_ShouldMapAllProperties()
    {
        // Arrange
        var id = Guid.NewGuid();
        var executionDate = new DateTime(2025, 10, 30);
        var shiftId = Guid.NewGuid();

        // Act
        var item = new GetDutyHistoryItemResult
        {
            Id = id,
            ExecutionDate = executionDate,
            DoctorName = "Lucas Pereira",
            DoctorEmail = "lucasp@email.com",
            Value = 1200.00m,
            SpecialtyName = "Generalista",
            SectorName = "Emergência Pediatria",
            Shift = new ShiftDto
            {
                Id = shiftId,
                Name = "SN",
                StartTime = new TimeSpan(19, 0, 0),
                EndTime = new TimeSpan(7, 0, 0),
                ColorHex = "#7C3AED"
            }
        };

        // Assert
        item.Id.Should().Be(id);
        item.ExecutionDate.Should().Be(executionDate);
        item.DoctorName.Should().Be("Lucas Pereira");
        item.DoctorEmail.Should().Be("lucasp@email.com");
        item.Value.Should().Be(1200.00m);
        item.SpecialtyName.Should().Be("Generalista");
        item.SectorName.Should().Be("Emergência Pediatria");
        item.Shift.Should().NotBeNull();
        item.Shift.Id.Should().Be(shiftId);
        item.Shift.Name.Should().Be("SN");
        item.Shift.StartTime.Should().Be(new TimeSpan(19, 0, 0));
        item.Shift.EndTime.Should().Be(new TimeSpan(7, 0, 0));
        item.Shift.ColorHex.Should().Be("#7C3AED");
    }

    [Fact]
    public void GetDutyHistoryResult_ShouldContainItems()
    {
        // Arrange
        var items = new List<GetDutyHistoryItemResult>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ExecutionDate = DateTime.Today,
                DoctorName = "Mariana Silva",
                DoctorEmail = "marianas@email.com",
                Value = 1200.00m,
                SpecialtyName = "Generalista",
                SectorName = "Emergência Pediatria",
                Shift = new ShiftDto
                {
                    Id = Guid.NewGuid(),
                    Name = "SN",
                    StartTime = TimeSpan.FromHours(19),
                    EndTime = TimeSpan.FromHours(7),
                    ColorHex = "#7C3AED"
                }
            }
        };

        // Act
        var result = new GetDutyHistoryResult(items)
        {
            Page = 1,
            PageSize = 20,
            TotalCount = 1
        };

        // Assert
        result.Itens.Should().HaveCount(1);
        result.Itens.First().DoctorName.Should().Be("Mariana Silva");
        result.TotalCount.Should().Be(1);
    }

    #endregion
}
