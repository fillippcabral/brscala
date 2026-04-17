using Branef.BRPlantao.Application.DoctorDuties.QueryHandlers;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.DoctorDuties;

public class GetMonthlyDutyDatesByAutenticatorIdQueryHandlerTests
{
    #region Query Tests

    [Fact]
    public void Query_ShouldDefaultToCurrentMonthAndYear()
    {
        // Arrange & Act
        var query = new GetMonthlyDutyDatesByAutenticatorIdQuery();

        // Assert
        query.Month.Should().Be(DateTime.Today.Month);
        query.Year.Should().Be(DateTime.Today.Year);
    }

    [Fact]
    public void Query_WhenAutenticatorIdIsSet_ShouldStoreAutenticatorId()
    {
        // Arrange
        var autenticatorId = "auth-12345";

        // Act
        var query = new GetMonthlyDutyDatesByAutenticatorIdQuery
        {
            AutenticatorId = autenticatorId
        };

        // Assert
        query.AutenticatorId.Should().Be(autenticatorId);
    }

    [Fact]
    public void Query_WhenAutenticatorIdIsNotSet_ShouldBeNull()
    {
        // Arrange & Act
        var query = new GetMonthlyDutyDatesByAutenticatorIdQuery();

        // Assert
        query.AutenticatorId.Should().BeNull();
    }

    #endregion

    #region Result Tests

    [Fact]
    public void Result_WhenCreatedWithItems_ShouldExposeItems()
    {
        // Arrange
        var items = new List<GetMonthlyDutyDatesByAutenticatorIdItemResult>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ExecutionDate = DateTime.Today
            },
            new()
            {
                Id = Guid.NewGuid(),
                ExecutionDate = DateTime.Today.AddDays(1)
            }
        };

        // Act
        var result = new GetMonthlyDutyDatesByAutenticatorIdResult(items);

        // Assert
        result.Itens.Should().HaveCount(2);
        result.Itens.Should().BeEquivalentTo(items);
    }

    #endregion

    #region ItemResult Tests

    [Fact]
    public void ItemResult_WhenCreated_ShouldStoreAllPropertiesCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var executionDate = DateTime.Today.AddDays(7);

        // Act
        var itemResult = new GetMonthlyDutyDatesByAutenticatorIdItemResult
        {
            Id = id,
            ExecutionDate = executionDate
        };

        // Assert
        itemResult.Id.Should().Be(id);
        itemResult.ExecutionDate.Should().Be(executionDate);
    }

    #endregion
}
