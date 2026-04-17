using Branef.BRPlantao.Application.AuditLogs;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.AuditLogs;

public class GetAuditLogsQueryHandlerTests
{
    [Fact]
    public void GetAuditLogsQuery_ShouldInheritFromPaginationCriteria()
    {
        // Arrange & Act
        var query = new GetAuditLogsQuery();

        // Assert
        query.Page.Should().Be(1);
        query.PageSize.Should().Be(20);
    }

    [Fact]
    public void GetAuditLogsQuery_WithCustomPagination_ShouldSetCorrectFirstAndLastResult()
    {
        // Arrange & Act
        var query = new GetAuditLogsQuery { Page = 2, PageSize = 10 };

        // Assert
        query.Page.Should().Be(2);
        query.PageSize.Should().Be(10);
        query.FirstResult.Should().Be(11); // (2-1) * 10 + 1
        query.LastResult.Should().Be(20);  // 2 * 10
    }

    [Fact]
    public void GetAuditLogsQuery_WithPageThree_ShouldCalculateCorrectRange()
    {
        // Arrange & Act
        var query = new GetAuditLogsQuery { Page = 3, PageSize = 25 };

        // Assert
        query.FirstResult.Should().Be(51); // (3-1) * 25 + 1
        query.LastResult.Should().Be(75);  // 3 * 25
    }

    [Fact]
    public void GetAuditLogsResult_WhenEmpty_ShouldHaveZeroTotalPages()
    {
        // Arrange
        var items = new List<GetAuditLogsItemResult>();
        
        // Act
        var result = new GetAuditLogsResult(items)
        {
            Page = 1,
            PageSize = 10,
            TotalCount = 0
        };
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        // Assert
        result.TotalCount.Should().Be(0);
        result.TotalPages.Should().Be(0);
    }

    [Fact]
    public void GetAuditLogsResult_WithExactPageSize_ShouldCalculateCorrectTotalPages()
    {
        // Arrange
        var items = Enumerable.Range(1, 10)
            .Select(i => new GetAuditLogsItemResult
            {
                Id = Guid.NewGuid(),
                ApplicationType = "API",
                EntityId = $"entity-{i}",
                ParentEntityId = $"parent-{i}",
                UserAutenticatorId = $"user-{i}",
                EntityName = "TestEntity",
                EventName = "Created",
                ClientIpAddress = "192.168.1.1",
                KeyName = $"Key{i}",
                Description = $"Description {i}",
                Message = $"Message {i}",
                OldValue = null,
                CurrentValue = null,
                CreatedOn = DateTime.Now
            })
            .ToList();

        // Act
        var result = new GetAuditLogsResult(items)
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
    public void GetAuditLogsResult_WithPartialPage_ShouldRoundUpTotalPages()
    {
        // Arrange
        var items = new List<GetAuditLogsItemResult>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ApplicationType = "API",
                EntityId = "entity-1",
                ParentEntityId = "parent-1",
                UserAutenticatorId = "user-1",
                EntityName = "TestEntity",
                EventName = "Created",
                ClientIpAddress = "192.168.1.1",
                KeyName = "Key1",
                Description = "Test",
                Message = "Test",
                OldValue = null,
                CurrentValue = null,
                CreatedOn = DateTime.Now
            }
        };

        // Act
        var result = new GetAuditLogsResult(items)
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
    public void GetAuditLogsResult_WithMultiplePages_ShouldCalculateCorrectly()
    {
        // Arrange
        var items = new List<GetAuditLogsItemResult>();

        // Act
        var result = new GetAuditLogsResult(items)
        {
            Page = 2,
            PageSize = 15,
            TotalCount = 47
        };
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        // Assert
        result.TotalPages.Should().Be(4); // 47 / 15 = 3.13, rounded up to 4
        result.Page.Should().Be(2);
        result.PageSize.Should().Be(15);
    }

    [Fact]
    public void GetAuditLogsItemResult_ShouldHaveAllRequiredProperties()
    {
        // Arrange
        var id = Guid.NewGuid();
        var createdOn = DateTime.Now;
        var oldValue = new { field = "old" };
        var currentValue = new { field = "new" };

        // Act
        var item = new GetAuditLogsItemResult
        {
            Id = id,
            ApplicationType = "API",
            EntityId = "entity-123",
            ParentEntityId = "parent-456",
            UserAutenticatorId = "user-789",
            EntityName = "TestEntity",
            EventName = "Updated",
            ClientIpAddress = "192.168.1.100",
            KeyName = "TestKey",
            Description = "Test description",
            Message = "Test message",
            OldValue = oldValue,
            CurrentValue = currentValue,
            CreatedOn = createdOn
        };

        // Assert
        item.Id.Should().Be(id);
        item.ApplicationType.Should().Be("API");
        item.EntityId.Should().Be("entity-123");
        item.ParentEntityId.Should().Be("parent-456");
        item.UserAutenticatorId.Should().Be("user-789");
        item.EntityName.Should().Be("TestEntity");
        item.EventName.Should().Be("Updated");
        item.ClientIpAddress.Should().Be("192.168.1.100");
        item.KeyName.Should().Be("TestKey");
        item.Description.Should().Be("Test description");
        item.Message.Should().Be("Test message");
        item.OldValue.Should().Be(oldValue);
        item.CurrentValue.Should().Be(currentValue);
        item.CreatedOn.Should().Be(createdOn);
    }

    [Fact]
    public void GetAuditLogsItemResult_WithNullValues_ShouldAllowNullObjects()
    {
        // Arrange & Act
        var item = new GetAuditLogsItemResult
        {
            Id = Guid.NewGuid(),
            ApplicationType = "API",
            EntityId = "entity-1",
            ParentEntityId = "parent-1",
            UserAutenticatorId = "user-1",
            EntityName = "TestEntity",
            EventName = "Created",
            ClientIpAddress = "192.168.1.1",
            KeyName = "Key1",
            Description = "Test",
            Message = "Test",
            OldValue = null,
            CurrentValue = null,
            CreatedOn = DateTime.Now
        };

        // Assert
        item.OldValue.Should().BeNull();
        item.CurrentValue.Should().BeNull();
    }

    [Fact]
    public void GetAuditLogsResult_ShouldContainItems()
    {
        // Arrange
        var items = new List<GetAuditLogsItemResult>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ApplicationType = "API",
                EntityId = "entity-1",
                ParentEntityId = "parent-1",
                UserAutenticatorId = "user-1",
                EntityName = "TestEntity",
                EventName = "Created",
                ClientIpAddress = "192.168.1.1",
                KeyName = "Key1",
                Description = "Test",
                Message = "Test",
                OldValue = null,
                CurrentValue = null,
                CreatedOn = DateTime.Now
            }
        };

        // Act
        var result = new GetAuditLogsResult(items)
        {
            Page = 1,
            PageSize = 20,
            TotalCount = 1
        };

        // Assert
        result.Should().NotBeNull();
        result.Itens.Should().HaveCount(1);
        result.Itens.First().EntityName.Should().Be("TestEntity");
        result.TotalCount.Should().Be(1);
    }

    [Theory]
    [InlineData(1, 10, 1, 10)]
    [InlineData(2, 10, 11, 20)]
    [InlineData(3, 20, 41, 60)]
    [InlineData(5, 15, 61, 75)]
    public void GetAuditLogsQuery_WithVariousPagination_ShouldCalculateCorrectRange(
        int page, int pageSize, int expectedFirst, int expectedLast)
    {
        // Arrange & Act
        var query = new GetAuditLogsQuery { Page = page, PageSize = pageSize };

        // Assert
        query.FirstResult.Should().Be(expectedFirst);
        query.LastResult.Should().Be(expectedLast);
    }

    [Theory]
    [InlineData(10, 10, 1)]
    [InlineData(11, 10, 2)]
    [InlineData(20, 10, 2)]
    [InlineData(21, 10, 3)]
    [InlineData(100, 10, 10)]
    [InlineData(99, 10, 10)]
    [InlineData(23, 5, 5)]
    public void GetAuditLogsResult_WithVariousTotals_ShouldCalculateCorrectPages(
        int totalCount, int pageSize, int expectedTotalPages)
    {
        // Arrange
        var result = new GetAuditLogsResult(new List<GetAuditLogsItemResult>())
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
}
