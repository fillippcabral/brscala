using Branef.BRPlantao.Application.Reports.QueryHandlers;
using Branef.BRPlantao.Application.Shifts.DTOs;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.Reports;

public class GetDutyAnnouncementHistoryQueryHandlerTests
{
    #region Query Tests

    [Fact]
    public void GetDutyAnnouncementHistoryQuery_ShouldHaveDefaultValues()
    {
        // Arrange & Act
        var query = new GetDutyAnnouncementHistoryQuery();

        // Assert
        query.Page.Should().Be(1);
        query.PageSize.Should().Be(20);
        query.Month.Should().BeNull();
        query.Year.Should().BeNull();
    }

    [Fact]
    public void GetDutyAnnouncementHistoryQuery_WithCustomPagination_ShouldCalculateCorrectRange()
    {
        // Arrange & Act
        var query = new GetDutyAnnouncementHistoryQuery { Page = 2, PageSize = 10 };

        // Assert
        query.Page.Should().Be(2);
        query.PageSize.Should().Be(10);
        query.FirstResult.Should().Be(11); // (2-1) * 10 + 1
        query.LastResult.Should().Be(20);  // 2 * 10
    }

    [Fact]
    public void GetDutyAnnouncementHistoryQuery_WithSearchText_ShouldFormatSearchCorrectly()
    {
        // Arrange & Act
        var query = new GetDutyAnnouncementHistoryQuery { Search = "Lucas" };

        // Assert
        query.SearchFormatted.Should().Be("%Lucas%");
    }

    [Fact]
    public void GetDutyAnnouncementHistoryQuery_WithNullSearch_ShouldReturnNullFormatted()
    {
        // Arrange & Act
        var query = new GetDutyAnnouncementHistoryQuery { Search = null };

        // Assert
        query.SearchFormatted.Should().BeNull();
    }

    [Fact]
    public void GetDutyAnnouncementHistoryQuery_WithEmptySearch_ShouldReturnNullFormatted()
    {
        // Arrange & Act
        var query = new GetDutyAnnouncementHistoryQuery { Search = "   " };

        // Assert
        query.SearchFormatted.Should().BeNull();
    }

    [Theory]
    [InlineData(1, 10, 1, 10)]
    [InlineData(2, 10, 11, 20)]
    [InlineData(3, 20, 41, 60)]
    [InlineData(5, 15, 61, 75)]
    public void GetDutyAnnouncementHistoryQuery_WithVariousPagination_ShouldCalculateCorrectRange(
        int page, int pageSize, int expectedFirst, int expectedLast)
    {
        // Arrange & Act
        var query = new GetDutyAnnouncementHistoryQuery { Page = page, PageSize = pageSize };

        // Assert
        query.FirstResult.Should().Be(expectedFirst);
        query.LastResult.Should().Be(expectedLast);
    }

    [Fact]
    public void GetDutyAnnouncementHistoryQuery_WithUserDoctorId_ShouldSetCorrectly()
    {
        // Arrange
        var doctorId = "auth-123";

        // Act
        var query = new GetDutyAnnouncementHistoryQuery { UserDoctorId = doctorId };

        // Assert
        query.UserDoctorId.Should().Be(doctorId);
    }

    [Fact]
    public void GetDutyAnnouncementHistoryQuery_WithoutUserDoctorId_ShouldBeNull()
    {
        // Arrange & Act
        var query = new GetDutyAnnouncementHistoryQuery();

        // Assert
        query.UserDoctorId.Should().BeNull();
    }

    [Fact]
    public void GetDutyAnnouncementHistoryQuery_WithAllFilters_ShouldSetAllValues()
    {
        // Arrange
        var shiftId  = Guid.NewGuid();
        var sectorId = Guid.NewGuid();

        // Act
        var query = new GetDutyAnnouncementHistoryQuery
        {
            Month       = 10,
            Year        = 2025,
            Search      = "Rodrigo",
            UserDoctorId = "auth-789",
            ShiftId     = shiftId,
            SectorId    = sectorId,
            Page        = 2,
            PageSize    = 15
        };

        // Assert
        query.Month.Should().Be(10);
        query.Year.Should().Be(2025);
        query.SearchFormatted.Should().Be("%Rodrigo%");
        query.UserDoctorId.Should().Be("auth-789");
        query.ShiftId.Should().Be(shiftId);
        query.SectorId.Should().Be(sectorId);
        query.FirstResult.Should().Be(16);
        query.LastResult.Should().Be(30);
    }

    #endregion

    #region Result Tests

    [Fact]
    public void GetDutyAnnouncementHistoryResult_WhenEmpty_ShouldHaveZeroTotalPages()
    {
        // Arrange
        var result = new GetDutyAnnouncementHistoryResult([])
        {
            Page      = 1,
            PageSize  = 10,
            TotalCount = 0
        };

        // Act
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        // Assert
        result.TotalCount.Should().Be(0);
        result.TotalPages.Should().Be(0);
    }

    [Fact]
    public void GetDutyAnnouncementHistoryResult_WithExactPageSize_ShouldCalculateCorrectTotalPages()
    {
        // Arrange
        var result = new GetDutyAnnouncementHistoryResult([])
        {
            Page      = 1,
            PageSize  = 10,
            TotalCount = 20
        };

        // Act
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        // Assert
        result.TotalPages.Should().Be(2);
    }

    [Fact]
    public void GetDutyAnnouncementHistoryResult_WithPartialPage_ShouldRoundUpTotalPages()
    {
        // Arrange
        var result = new GetDutyAnnouncementHistoryResult([])
        {
            Page      = 1,
            PageSize  = 10,
            TotalCount = 23
        };

        // Act
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        // Assert
        result.TotalPages.Should().Be(3);
    }

    [Theory]
    [InlineData(10, 10, 1)]
    [InlineData(11, 10, 2)]
    [InlineData(20, 10, 2)]
    [InlineData(21, 10, 3)]
    [InlineData(100, 10, 10)]
    [InlineData(23, 5, 5)]
    public void GetDutyAnnouncementHistoryResult_WithVariousTotals_ShouldCalculateCorrectTotalPages(
        int totalCount, int pageSize, int expectedTotalPages)
    {
        // Arrange
        var result = new GetDutyAnnouncementHistoryResult([])
        {
            Page      = 1,
            PageSize  = pageSize,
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
    public void GetDutyAnnouncementHistoryItemResult_ShouldMapAllProperties()
    {
        // Arrange
        var id      = Guid.NewGuid();
        var date    = new DateTime(2025, 10, 30);
        var shiftId = Guid.NewGuid();

        // Act
        var item = new GetDutyAnnouncementHistoryItemResult
        {
            Id                     = id,
            DutyExecutionDate      = date,
            AnnouncementTargetType = "Public",
            Value                  = 1050.00m,
            SectorName             = "Emergência Pediatria",
            DoctorName             = "Caio Andrade",
            DoctorEmail            = "caio@email.com",
            DoctorId               = "auth-caio-123",
            DoctorCRM              = "12345",
            DoctorState            = "BA",
            ResponsibleUserName    = "Gestor Silva",
            ResponsibleUserEmail   = "gestor@email.com",
            Shift = new ShiftDto
            {
                Id        = shiftId,
                Name      = "SN",
                StartTime = new TimeSpan(19, 0, 0),
                EndTime   = new TimeSpan(7, 0, 0),
                ColorHex  = "#7C3AED"
            }
        };

        // Assert
        item.Id.Should().Be(id);
        item.DutyExecutionDate.Should().Be(date);
        item.AnnouncementTargetType.Should().Be("Public");
        item.Value.Should().Be(1050.00m);
        item.SectorName.Should().Be("Emergência Pediatria");
        item.DoctorName.Should().Be("Caio Andrade");
        item.DoctorEmail.Should().Be("caio@email.com");
        item.DoctorId.Should().Be("auth-caio-123");
        item.DoctorCRM.Should().Be("12345");
        item.DoctorState.Should().Be("BA");
        item.ResponsibleUserName.Should().Be("Gestor Silva");
        item.ResponsibleUserEmail.Should().Be("gestor@email.com");
        item.Shift.Should().NotBeNull();
        item.Shift.Id.Should().Be(shiftId);
        item.Shift.Name.Should().Be("SN");
        item.Shift.StartTime.Should().Be(new TimeSpan(19, 0, 0));
        item.Shift.EndTime.Should().Be(new TimeSpan(7, 0, 0));
        item.Shift.ColorHex.Should().Be("#7C3AED");
    }

    [Fact]
    public void GetDutyAnnouncementHistoryItemResult_WithNullDoctorFields_ShouldAllowNulls()
    {
        // Arrange & Act
        var item = new GetDutyAnnouncementHistoryItemResult
        {
            Id                     = Guid.NewGuid(),
            DutyExecutionDate      = DateTime.Today,
            AnnouncementTargetType = "Group",
            Value                  = 525.00m,
            SectorName             = "UTI",
            DoctorName             = null,
            DoctorEmail            = null,
            DoctorId               = null,
            DoctorCRM              = null,
            DoctorState            = null,
            ResponsibleUserName    = null,
            ResponsibleUserEmail   = null,
            Shift = new ShiftDto
            {
                Id        = Guid.NewGuid(),
                Name      = "Tarde",
                StartTime = new TimeSpan(13, 0, 0),
                EndTime   = new TimeSpan(19, 0, 0),
                ColorHex  = "#F59E0B"
            }
        };

        // Assert
        item.DoctorName.Should().BeNull();
        item.DoctorEmail.Should().BeNull();
        item.DoctorId.Should().BeNull();
        item.DoctorCRM.Should().BeNull();
        item.DoctorState.Should().BeNull();
        item.ResponsibleUserName.Should().BeNull();
        item.ResponsibleUserEmail.Should().BeNull();
    }

    [Fact]
    public void GetDutyAnnouncementHistoryResult_ShouldContainItems()
    {
        // Arrange
        var items = new List<GetDutyAnnouncementHistoryItemResult>
        {
            new()
            {
                Id                     = Guid.NewGuid(),
                DutyExecutionDate      = DateTime.Today,
                AnnouncementTargetType = "Public",
                Value                  = 525.00m,
                SectorName             = "Emergência Pediatria",
                DoctorName             = "Gabriel Barbosa",
                DoctorCRM              = "67890",
                DoctorState            = "BA",
                Shift = new ShiftDto
                {
                    Id        = Guid.NewGuid(),
                    Name      = "Manhã",
                    StartTime = TimeSpan.FromHours(7),
                    EndTime   = TimeSpan.FromHours(13),
                    ColorHex  = "#10B981"
                }
            }
        };

        // Act
        var result = new GetDutyAnnouncementHistoryResult(items)
        {
            Page      = 1,
            PageSize  = 20,
            TotalCount = 1
        };

        // Assert
        result.Itens.Should().HaveCount(1);
        result.Itens.First().DoctorName.Should().Be("Gabriel Barbosa");
        result.Itens.First().DoctorCRM.Should().Be("67890");
        result.TotalCount.Should().Be(1);
    }

    #endregion
}
