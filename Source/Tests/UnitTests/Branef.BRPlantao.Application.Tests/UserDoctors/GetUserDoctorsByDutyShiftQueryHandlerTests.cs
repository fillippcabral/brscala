using Branef.BRPlantao.Application.UserDoctors.DTOs;
using Branef.BRPlantao.Application.UserDoctors.QueryHandlers;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.UserDoctors;

public class GetUserDoctorsByDutyShiftQueryHandlerTests
{
    #region Query Tests

    [Fact]
    public void Query_WhenDutyIdIsProvided_ShouldStoreCorrectly()
    {
        // Arrange
        var dutyId = Guid.NewGuid();

        // Act
        var query = new GetUserDoctorsByDutyShiftQuery(dutyId);

        // Assert
        query.DutyId.Should().Be(dutyId);
    }

    [Fact]
    public void Query_WhenCreatedWithDifferentGuids_ShouldStoreDifferentValues()
    {
        // Arrange
        var dutyId1 = Guid.NewGuid();
        var dutyId2 = Guid.NewGuid();

        // Act
        var query1 = new GetUserDoctorsByDutyShiftQuery(dutyId1);
        var query2 = new GetUserDoctorsByDutyShiftQuery(dutyId2);

        // Assert
        query1.DutyId.Should().NotBe(query2.DutyId);
        query1.DutyId.Should().Be(dutyId1);
        query2.DutyId.Should().Be(dutyId2);
    }

    #endregion

    #region Result Tests

    [Fact]
    public void Result_WhenCreatedEmpty_ShouldBeEmpty()
    {
        // Arrange & Act
        var result = new GetUserDoctorsByDutyShiftResult();

        // Assert
        result.Itens.Should().BeEmpty();
    }

    [Fact]
    public void Result_WhenCreatedWithItems_ShouldStoreItems()
    {
        // Arrange
        var items = new List<GetUserDoctorsByDutyShiftItemResult>
        {
            new()
            {
                UserDoctor = new UserDoctorDto
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "Dr. João Silva",
                    CRM = "12345-SP",
                    ProfilePictureUrl = "https://example.com/profile1.jpg"
                }
            },
            new()
            {
                UserDoctor = new UserDoctorDto
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "Dr. Maria Santos",
                    CRM = "67890-RJ",
                    ProfilePictureUrl = "https://example.com/profile2.jpg"
                }
            }
        };

        // Act
        var result = new GetUserDoctorsByDutyShiftResult(items);

        // Assert
        result.Itens.Should().HaveCount(2);
        result.Itens.Should().BeEquivalentTo(items);
    }

    [Fact]
    public void Result_WhenCreatedWithSingleItem_ShouldStoreSingleItem()
    {
        // Arrange
        var items = new List<GetUserDoctorsByDutyShiftItemResult>
        {
            new()
            {
                UserDoctor = new UserDoctorDto
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = "Dr. Pedro Costa",
                    CRM = "11111-MG",
                    ProfilePictureUrl = "https://example.com/profile.jpg"
                }
            }
        };

        // Act
        var result = new GetUserDoctorsByDutyShiftResult(items);

        // Assert
        result.Itens.Should().HaveCount(1);
        result.Itens.First().UserDoctor.Name.Should().Be("Dr. Pedro Costa");
    }

    [Fact]
    public void Result_WhenItemsAddedManually_ShouldStoreItems()
    {
        // Arrange
        var result = new GetUserDoctorsByDutyShiftResult();
        var item = new GetUserDoctorsByDutyShiftItemResult
        {
            UserDoctor = new UserDoctorDto
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Dr. Ana Paula",
                CRM = "22222-SP",
                ProfilePictureUrl = "https://example.com/profile3.jpg"
            }
        };

        // Act
        result.Itens.Add(item);

        // Assert
        result.Itens.Should().HaveCount(1);
        result.Itens.First().Should().Be(item);
    }

    [Fact]
    public void Result_WhenMultipleItemsAddedManually_ShouldStoreAllItems()
    {
        // Arrange
        var result = new GetUserDoctorsByDutyShiftResult();

        // Act
        for (int i = 1; i <= 5; i++)
        {
            result.Itens.Add(new GetUserDoctorsByDutyShiftItemResult
            {
                UserDoctor = new UserDoctorDto
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = $"Dr. Doctor {i}",
                    CRM = $"{10000 + i}-SP",
                    ProfilePictureUrl = $"https://example.com/profile{i}.jpg"
                }
            });
        }

        // Assert
        result.Itens.Should().HaveCount(5);
    }

    #endregion

    #region ItemResult Tests

    [Fact]
    public void ItemResult_WhenUserDoctorProvided_ShouldStoreCorrectly()
    {
        // Arrange
        var doctorId = Guid.NewGuid().ToString();
        var name = "Dr. Carlos Alberto";
        var crm = "98765-RJ";
        var profileUrl = "https://example.com/carlos.jpg";

        var userDoctor = new UserDoctorDto
        {
            Id = doctorId,
            Name = name,
            CRM = crm,
            ProfilePictureUrl = profileUrl
        };

        // Act
        var itemResult = new GetUserDoctorsByDutyShiftItemResult
        {
            UserDoctor = userDoctor
        };

        // Assert
        itemResult.UserDoctor.Should().NotBeNull();
        itemResult.UserDoctor.Id.Should().Be(doctorId);
        itemResult.UserDoctor.Name.Should().Be(name);
        itemResult.UserDoctor.CRM.Should().Be(crm);
        itemResult.UserDoctor.ProfilePictureUrl.Should().Be(profileUrl);
    }

    [Fact]
    public void ItemResult_WhenUserDoctorWithNullProfilePicture_ShouldStoreNullProfilePicture()
    {
        // Arrange
        var userDoctor = new UserDoctorDto
        {
            Id = Guid.NewGuid().ToString(),
            Name = "Dr. Fernanda Lima",
            CRM = "55555-BA",
            ProfilePictureUrl = null
        };

        // Act
        var itemResult = new GetUserDoctorsByDutyShiftItemResult
        {
            UserDoctor = userDoctor
        };

        // Assert
        itemResult.UserDoctor.ProfilePictureUrl.Should().BeNull();
    }

    [Fact]
    public void ItemResult_WhenUserDoctorWithAllProperties_ShouldStoreAllProperties()
    {
        // Arrange
        var doctorId = Guid.NewGuid().ToString();
        var name = "Dr. Roberto Dias";
        var crm = "33333-RS";
        var profileUrl = "https://example.com/roberto.jpg";
        var specialtyName = "Cardiologia";

        var userDoctor = new UserDoctorDto
        {
            Id = doctorId,
            Name = name,
            CRM = crm,
            ProfilePictureUrl = profileUrl,
            SpecialtyName = specialtyName
        };

        // Act
        var itemResult = new GetUserDoctorsByDutyShiftItemResult
        {
            UserDoctor = userDoctor
        };

        // Assert
        itemResult.UserDoctor.Should().NotBeNull();
        itemResult.UserDoctor.Id.Should().Be(doctorId);
        itemResult.UserDoctor.Name.Should().Be(name);
        itemResult.UserDoctor.CRM.Should().Be(crm);
        itemResult.UserDoctor.ProfilePictureUrl.Should().Be(profileUrl);
        itemResult.UserDoctor.SpecialtyName.Should().Be(specialtyName);
    }

    [Fact]
    public void ItemResult_WhenMultipleItemsCreated_ShouldHaveDifferentDoctors()
    {
        // Arrange
        var doctor1 = new UserDoctorDto
        {
            Id = Guid.NewGuid().ToString(),
            Name = "Dr. Lucas Souza",
            CRM = "11111-SP",
            ProfilePictureUrl = "https://example.com/lucas.jpg"
        };

        var doctor2 = new UserDoctorDto
        {
            Id = Guid.NewGuid().ToString(),
            Name = "Dr. Patricia Rocha",
            CRM = "22222-RJ",
            ProfilePictureUrl = "https://example.com/patricia.jpg"
        };

        // Act
        var item1 = new GetUserDoctorsByDutyShiftItemResult { UserDoctor = doctor1 };
        var item2 = new GetUserDoctorsByDutyShiftItemResult { UserDoctor = doctor2 };

        // Assert
        item1.UserDoctor.Id.Should().NotBe(item2.UserDoctor.Id);
        item1.UserDoctor.Name.Should().NotBe(item2.UserDoctor.Name);
        item1.UserDoctor.CRM.Should().NotBe(item2.UserDoctor.CRM);
    }

    [Fact]
    public void ItemResult_WhenUserDoctorWithMinimalData_ShouldBeValid()
    {
        // Arrange
        var userDoctor = new UserDoctorDto
        {
            Id = Guid.NewGuid().ToString(),
            Name = "Dr. X",
            CRM = "1-SP",
            ProfilePictureUrl = null
        };

        // Act
        var itemResult = new GetUserDoctorsByDutyShiftItemResult
        {
            UserDoctor = userDoctor
        };

        // Assert
        itemResult.UserDoctor.Should().NotBeNull();
        itemResult.UserDoctor.Id.Should().NotBeNullOrEmpty();
        itemResult.UserDoctor.Name.Should().NotBeNullOrEmpty();
        itemResult.UserDoctor.CRM.Should().NotBeNullOrEmpty();
    }

    #endregion
}
