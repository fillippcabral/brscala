using Branef.BRPlantao.Application.UserDoctors.QueryHandlers;
using Conecti.Common.Exceptions;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;

namespace Branef.BRPlantao.Application.Tests.UserDoctors;

public class SearchUserDoctorsQueryHandlerTests
{
    private readonly SearchUserDoctorsQueryHandler _handler;

    public SearchUserDoctorsQueryHandlerTests()
    {
        var configMock = new Mock<IConfiguration>();
        _handler = new SearchUserDoctorsQueryHandler(configMock.Object);
    }

    #region Handler Tests

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task HandleAsync_WhenNameIsNullOrEmpty_ShouldThrowBusinessException(string? name)
    {
        // Arrange
        var query = new SearchUserDoctorsQuery { Name = name };

        // Act
        var act = () => _handler.HandleAsync(query);

        // Assert
        await act.Should().ThrowAsync<BusinessException>()
            .WithMessage("*nome*");
    }

    #endregion

    #region Query Tests

    [Fact]
    public void Query_WhenNameIsProvided_NameFormattedShouldWrapWithWildcards()
    {
        // Arrange & Act
        var query = new SearchUserDoctorsQuery { Name = "Silva" };

        // Assert
        query.NameFormatted.Should().Be("%Silva%");
    }

    #endregion

    #region ItemResult Tests

    [Fact]
    public void ItemResult_WhenAllPropertiesProvided_ShouldStoreCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var name = "Dr. Carlos Alberto";
        var crm = "98765-RJ";
        var profileUrl = "https://example.com/carlos.jpg";

        // Act
        var item = new SearchUserDoctorsItemResult
        {
            Id = id,
            Name = name,
            CRM = crm,
            ProfilePictureUrl = profileUrl
        };

        // Assert
        item.Id.Should().Be(id);
        item.Name.Should().Be(name);
        item.CRM.Should().Be(crm);
        item.ProfilePictureUrl.Should().Be(profileUrl);
    }

    [Fact]
    public void ItemResult_WhenProfilePictureUrlIsNull_ShouldStoreNull()
    {
        // Arrange & Act
        var item = new SearchUserDoctorsItemResult
        {
            Id = Guid.NewGuid().ToString(),
            Name = "Dr. Fernanda Lima",
            CRM = "55555-BA",
            ProfilePictureUrl = null
        };

        // Assert
        item.ProfilePictureUrl.Should().BeNull();
    }

    #endregion
}
