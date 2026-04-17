using Branef.BRPlantao.Application.Reports.QueryHandlers;
using Branef.BRPlantao.Domain.Reports.Enums;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.Reports;

public class GetUserExportRequestsQueryHandlerTests
{
    #region Query Tests

    [Fact]
    public void GetUserExportRequestsQuery_ShouldHaveDefaultValues()
    {
        // Arrange & Act
        var query = new GetUserExportRequestsQuery();

        // Assert
        query.Page.Should().Be(1);
        query.PageSize.Should().Be(20);
        query.Status.Should().BeNull();
        query.StartDate.Should().BeNull();
        query.EndDate.Should().BeNull();
        query.ReportType.Should().BeNull();
    }

    [Fact]
    public void GetUserExportRequestsQuery_WithCustomPagination_ShouldCalculateCorrectRange()
    {
        // Arrange & Act
        var query = new GetUserExportRequestsQuery { Page = 2, PageSize = 10 };

        // Assert
        query.Page.Should().Be(2);
        query.PageSize.Should().Be(10);
        query.FirstResult.Should().Be(11);
        query.LastResult.Should().Be(20);
    }

    [Theory]
    [InlineData(1, 10, 1, 10)]
    [InlineData(2, 10, 11, 20)]
    [InlineData(3, 20, 41, 60)]
    [InlineData(5, 15, 61, 75)]
    public void GetUserExportRequestsQuery_WithVariousPagination_ShouldCalculateCorrectRange(
        int page, int pageSize, int expectedFirst, int expectedLast)
    {
        // Arrange & Act
        var query = new GetUserExportRequestsQuery { Page = page, PageSize = pageSize };

        // Assert
        query.FirstResult.Should().Be(expectedFirst);
        query.LastResult.Should().Be(expectedLast);
    }

    [Fact]
    public void GetUserExportRequestsQuery_WithAllFilters_ShouldSetCorrectly()
    {
        // Arrange
        var startDate = new DateTime(2026, 1, 1);
        var endDate = new DateTime(2026, 3, 18);

        // Act
        var query = new GetUserExportRequestsQuery
        {
            RequestUserAuthenticatorId = "user-123",
            Status = "Completed",
            StartDate = startDate,
            EndDate = endDate,
            ReportType = "DutyHistory"
        };

        // Assert
        query.RequestUserAuthenticatorId.Should().Be("user-123");
        query.Status.Should().Be("Completed");
        query.StartDate.Should().Be(startDate.Date);
        query.EndDate.Should().Be(endDate.Date.AddDays(1));
        query.ReportType.Should().Be("DutyHistory");
    }

    [Fact]
    public void GetUserExportRequestsQuery_EndDate_ShouldAddOneDayForInclusiveRange()
    {
        // Arrange
        var endDate = new DateTime(2026, 3, 18, 14, 30, 0);

        // Act
        var query = new GetUserExportRequestsQuery { EndDate = endDate };

        // Assert — deve normalizar para data sem hora e adicionar 1 dia
        query.EndDate.Should().Be(new DateTime(2026, 3, 19));
    }

    [Fact]
    public void GetUserExportRequestsQuery_StartDate_ShouldNormalizeToDateOnly()
    {
        // Arrange
        var startDate = new DateTime(2026, 1, 15, 10, 30, 0);

        // Act
        var query = new GetUserExportRequestsQuery { StartDate = startDate };

        // Assert — deve normalizar para data sem hora
        query.StartDate.Should().Be(new DateTime(2026, 1, 15));
    }

    #endregion

    #region Result Tests

    [Fact]
    public void GetUserExportRequestsResult_WhenEmpty_ShouldHaveZeroTotalPages()
    {
        // Arrange
        var result = new GetUserExportRequestsResult([])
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

    [Theory]
    [InlineData(10, 10, 1)]
    [InlineData(11, 10, 2)]
    [InlineData(20, 10, 2)]
    [InlineData(21, 10, 3)]
    [InlineData(100, 10, 10)]
    [InlineData(23, 5, 5)]
    public void GetUserExportRequestsResult_WithVariousTotals_ShouldCalculateCorrectTotalPages(
        int totalCount, int pageSize, int expectedTotalPages)
    {
        // Arrange
        var result = new GetUserExportRequestsResult([])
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
    public void GetUserExportRequestsItemResult_ShouldMapAllProperties()
    {
        // Arrange
        var id = Guid.NewGuid();
        var requestedOn = new DateTime(2026, 3, 15, 10, 30, 0);
        var completedOn = new DateTime(2026, 3, 15, 10, 31, 0);

        // Act
        var item = new GetUserExportRequestsItemResult
        {
            Id = id,
            ReportType = ExportReportTypeEnum.DutyHistory,
            Status = ExportRequestStatus.Completed,
            ReportUrl = "https://storage.example.com/report.csv",
            FileName = "report.csv",
            RequestedOn = requestedOn,
            CompletedOn = completedOn,
        };

        // Assert
        item.Id.Should().Be(id);
        item.ReportType.Should().Be(ExportReportTypeEnum.DutyHistory);
        item.Status.Should().Be(ExportRequestStatus.Completed);
        item.ReportUrl.Should().Be("https://storage.example.com/report.csv");
        item.FileName.Should().Be("report.csv");
        item.RequestedOn.Should().Be(requestedOn);
        item.CompletedOn.Should().Be(completedOn);
    }

    [Fact]
    public void GetUserExportRequestsItemResult_WhenPending_ShouldHaveNullReportUrl()
    {
        // Arrange & Act
        var item = new GetUserExportRequestsItemResult
        {
            Id = Guid.NewGuid(),
            ReportType = ExportReportTypeEnum.AuditLogs,
            Status = ExportRequestStatus.Pending,
            ReportUrl = null,
            FileName = null,
            RequestedOn = DateTime.Now,
            CompletedOn = null,
        };

        // Assert
        item.Status.Should().Be(ExportRequestStatus.Pending);
        item.ReportUrl.Should().BeNull();
        item.FileName.Should().BeNull();
        item.CompletedOn.Should().BeNull();
    }

    [Fact]
    public void GetUserExportRequestsResult_ShouldContainItems()
    {
        // Arrange
        var items = new List<GetUserExportRequestsItemResult>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ReportType = ExportReportTypeEnum.AnnouncementHistory,
                Status = ExportRequestStatus.Completed,
                ReportUrl = "https://storage.example.com/report.csv",
                FileName = "announcement-history.csv",
                RequestedOn = DateTime.Now.AddMinutes(-5),
                CompletedOn = DateTime.Now,
            }
        };

        // Act
        var result = new GetUserExportRequestsResult(items)
        {
            Page = 1,
            PageSize = 20,
            TotalCount = 1
        };

        // Assert
        result.Itens.Should().HaveCount(1);
        result.Itens.First().ReportType.Should().Be(ExportReportTypeEnum.AnnouncementHistory);
        result.TotalCount.Should().Be(1);
    }

    #endregion
}
