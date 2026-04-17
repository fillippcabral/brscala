using Branef.BRPlantao.Application.AuditLogs;
using Branef.BRPlantao.SharedKernel.Utils.CsvUtils;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.AuditLogs;

public class ExportAuditLogsQueryHandlerTests
{
    #region Query Tests

    [Fact]
    public void ExportAuditLogsQuery_ShouldHaveNullDefaultFilters()
    {
        // Arrange & Act
        var query = new ExportAuditLogsQuery();

        // Assert
        query.StartDate.Should().BeNull();
        query.EndDate.Should().BeNull();
    }

    [Fact]
    public void ExportAuditLogsQuery_ShouldNotHavePaginationProperties()
    {
        // Assert
        var queryType = typeof(ExportAuditLogsQuery);
        queryType.GetProperty("Page").Should().BeNull();
        queryType.GetProperty("PageSize").Should().BeNull();
        queryType.GetProperty("FirstResult").Should().BeNull();
        queryType.GetProperty("LastResult").Should().BeNull();
    }

    [Fact]
    public void ExportAuditLogsQuery_WithFilters_ShouldSetAllValues()
    {
        // Arrange
        var startDate = new DateTime(2026, 1, 1);
        var endDate = new DateTime(2026, 3, 31);

        // Act
        var query = new ExportAuditLogsQuery
        {
            StartDate = startDate,
            EndDate = endDate
        };

        // Assert
        query.StartDate.Should().Be(startDate);
        query.EndDate.Should().Be(endDate);
    }

    #endregion
}
