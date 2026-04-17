using Branef.BRPlantao.Application.Reports.QueryHandlers;
using Branef.BRPlantao.SharedKernel.Utils.CsvUtils;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.Reports;

public class ExportDutyHistoryQueryHandlerTests
{
    #region Query Tests

    [Fact]
    public void ExportDutyHistoryQuery_ShouldHaveDefaultValues()
    {
        // Arrange & Act
        var query = new ExportDutyHistoryQuery();

        // Assert
        query.Month.Should().BeNull();
        query.Year.Should().BeNull();
        query.Search.Should().BeNull();
        query.UserDoctorId.Should().BeNull();
        query.ShiftId.Should().BeNull();
        query.SpecialtyId.Should().BeNull();
        query.SectorId.Should().BeNull();
    }

    [Fact]
    public void ExportDutyHistoryQuery_ShouldNotHavePaginationProperties()
    {
        // Assert — ExportDutyHistoryQuery não herda PaginationCriteriaRecordModel
        var queryType = typeof(ExportDutyHistoryQuery);
        queryType.GetProperty("Page").Should().BeNull();
        queryType.GetProperty("PageSize").Should().BeNull();
        queryType.GetProperty("FirstResult").Should().BeNull();
        queryType.GetProperty("LastResult").Should().BeNull();
    }

    [Fact]
    public void ExportDutyHistoryQuery_SearchFormatted_ShouldWrapWithPercent()
    {
        // Arrange & Act
        var query = new ExportDutyHistoryQuery { Search = "Lucas" };

        // Assert
        query.SearchFormatted.Should().Be("%Lucas%");
    }

    [Fact]
    public void ExportDutyHistoryQuery_SearchFormatted_WhenNull_ShouldReturnNull()
    {
        // Arrange & Act
        var query = new ExportDutyHistoryQuery { Search = null };

        // Assert
        query.SearchFormatted.Should().BeNull();
    }

    [Fact]
    public void ExportDutyHistoryQuery_SearchFormatted_WhenEmpty_ShouldReturnNull()
    {
        // Arrange & Act
        var query = new ExportDutyHistoryQuery { Search = string.Empty };

        // Assert
        query.SearchFormatted.Should().BeNull();
    }

    [Fact]
    public void ExportDutyHistoryQuery_WithFilters_ShouldSetAllValues()
    {
        // Arrange
        var institutionId = Guid.NewGuid();
        var shiftId       = Guid.NewGuid();
        var sectorId      = Guid.NewGuid();

        // Act
        var query = new ExportDutyHistoryQuery
        {
            Month         = 3,
            Year          = 2026,
            Search        = "Ana",
            UserDoctorId  = "doctor-123",
            ShiftId       = shiftId,
            SpecialtyId   = 5,
            SectorId      = sectorId
        };
        query.InstitutionId = institutionId;

        // Assert
        query.Month.Should().Be(3);
        query.Year.Should().Be(2026);
        query.Search.Should().Be("Ana");
        query.UserDoctorId.Should().Be("doctor-123");
        query.ShiftId.Should().Be(shiftId);
        query.SpecialtyId.Should().Be(5);
        query.SectorId.Should().Be(sectorId);
        query.InstitutionId.Should().Be(institutionId);
    }

    #endregion
}
