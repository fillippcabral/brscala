using Branef.BRPlantao.Application.Reports.QueryHandlers;
using Branef.BRPlantao.SharedKernel.Utils.CsvUtils;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.Reports;

public class ExportDutyAnnouncementHistoryQueryHandlerTests
{
    #region Query Tests

    [Fact]
    public void ExportDutyAnnouncementHistoryQuery_ShouldHaveDefaultValues()
    {
        // Arrange & Act
        var query = new ExportDutyAnnouncementHistoryQuery();

        // Assert
        query.Month.Should().BeNull();
        query.Year.Should().BeNull();
        query.Search.Should().BeNull();
        query.UserDoctorId.Should().BeNull();
        query.ShiftId.Should().BeNull();
        query.SectorId.Should().BeNull();
    }

    [Fact]
    public void ExportDutyAnnouncementHistoryQuery_ShouldNotHavePaginationProperties()
    {
        // Assert — ExportDutyAnnouncementHistoryQuery não herda PaginationCriteriaRecordModel
        var queryType = typeof(ExportDutyAnnouncementHistoryQuery);
        queryType.GetProperty("Page").Should().BeNull();
        queryType.GetProperty("PageSize").Should().BeNull();
        queryType.GetProperty("FirstResult").Should().BeNull();
        queryType.GetProperty("LastResult").Should().BeNull();
    }

    [Fact]
    public void ExportDutyAnnouncementHistoryQuery_SearchFormatted_ShouldWrapWithPercent()
    {
        // Arrange & Act
        var query = new ExportDutyAnnouncementHistoryQuery { Search = "Maria" };

        // Assert
        query.SearchFormatted.Should().Be("%Maria%");
    }

    [Fact]
    public void ExportDutyAnnouncementHistoryQuery_SearchFormatted_WhenNull_ShouldReturnNull()
    {
        // Arrange & Act
        var query = new ExportDutyAnnouncementHistoryQuery { Search = null };

        // Assert
        query.SearchFormatted.Should().BeNull();
    }

    [Fact]
    public void ExportDutyAnnouncementHistoryQuery_SearchFormatted_WhenEmpty_ShouldReturnNull()
    {
        // Arrange & Act
        var query = new ExportDutyAnnouncementHistoryQuery { Search = string.Empty };

        // Assert
        query.SearchFormatted.Should().BeNull();
    }

    [Fact]
    public void ExportDutyAnnouncementHistoryQuery_WithFilters_ShouldSetAllValues()
    {
        // Arrange
        var institutionId = Guid.NewGuid();
        var shiftId       = Guid.NewGuid();
        var sectorId      = Guid.NewGuid();

        // Act
        var query = new ExportDutyAnnouncementHistoryQuery
        {
            Month        = 5,
            Year         = 2026,
            Search       = "João",
            UserDoctorId = "doctor-456",
            ShiftId      = shiftId,
            SectorId     = sectorId
        };
        query.InstitutionId = institutionId;

        // Assert
        query.Month.Should().Be(5);
        query.Year.Should().Be(2026);
        query.Search.Should().Be("João");
        query.UserDoctorId.Should().Be("doctor-456");
        query.ShiftId.Should().Be(shiftId);
        query.SectorId.Should().Be(sectorId);
        query.InstitutionId.Should().Be(institutionId);
    }

    #endregion
}
