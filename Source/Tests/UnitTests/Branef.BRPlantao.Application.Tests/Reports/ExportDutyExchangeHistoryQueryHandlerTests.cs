using Branef.BRPlantao.Application.Reports.QueryHandlers;
using Branef.BRPlantao.SharedKernel.Utils.CsvUtils;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.Reports;

public class ExportDutyExchangeHistoryQueryHandlerTests
{
    #region Query Tests

    [Fact]
    public void ExportDutyExchangeHistoryQuery_ShouldHaveDefaultValues()
    {
        // Arrange & Act
        var query = new ExportDutyExchangeHistoryQuery();

        // Assert
        query.Month.Should().BeNull();
        query.Year.Should().BeNull();
        query.Search.Should().BeNull();
        query.UserDoctorId.Should().BeNull();
        query.ShiftId.Should().BeNull();
        query.SectorId.Should().BeNull();
    }

    [Fact]
    public void ExportDutyExchangeHistoryQuery_ShouldNotHavePaginationProperties()
    {
        // Assert — ExportDutyExchangeHistoryQuery não herda PaginationCriteriaRecordModel
        var queryType = typeof(ExportDutyExchangeHistoryQuery);
        queryType.GetProperty("Page").Should().BeNull();
        queryType.GetProperty("PageSize").Should().BeNull();
        queryType.GetProperty("FirstResult").Should().BeNull();
        queryType.GetProperty("LastResult").Should().BeNull();
    }

    [Fact]
    public void ExportDutyExchangeHistoryQuery_SearchFormatted_ShouldWrapWithPercent()
    {
        // Arrange & Act
        var query = new ExportDutyExchangeHistoryQuery { Search = "Pedro" };

        // Assert
        query.SearchFormatted.Should().Be("%Pedro%");
    }

    [Fact]
    public void ExportDutyExchangeHistoryQuery_SearchFormatted_WhenNull_ShouldReturnNull()
    {
        // Arrange & Act
        var query = new ExportDutyExchangeHistoryQuery { Search = null };

        // Assert
        query.SearchFormatted.Should().BeNull();
    }

    [Fact]
    public void ExportDutyExchangeHistoryQuery_SearchFormatted_WhenEmpty_ShouldReturnNull()
    {
        // Arrange & Act
        var query = new ExportDutyExchangeHistoryQuery { Search = string.Empty };

        // Assert
        query.SearchFormatted.Should().BeNull();
    }

    [Fact]
    public void ExportDutyExchangeHistoryQuery_WithFilters_ShouldSetAllValues()
    {
        // Arrange
        var institutionId = Guid.NewGuid();
        var shiftId       = Guid.NewGuid();
        var sectorId      = Guid.NewGuid();

        // Act
        var query = new ExportDutyExchangeHistoryQuery
        {
            Month        = 7,
            Year         = 2026,
            Search       = "Carlos",
            UserDoctorId = "doctor-789",
            ShiftId      = shiftId,
            SectorId     = sectorId
        };
        query.InstitutionId = institutionId;

        // Assert
        query.Month.Should().Be(7);
        query.Year.Should().Be(2026);
        query.Search.Should().Be("Carlos");
        query.UserDoctorId.Should().Be("doctor-789");
        query.ShiftId.Should().Be(shiftId);
        query.SectorId.Should().Be(sectorId);
        query.InstitutionId.Should().Be(institutionId);
    }

    #endregion
}
