using Branef.BRPlantao.Application.UserDoctors.QueryHandlers;
using Branef.BRPlantao.Domain.Users.DTOs;
using Branef.BRPlantao.Domain.Users.Enums;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.UserDoctors;

public class GetUserDoctorByIdQueryHandlerTests
{
    [Fact]
    public void Query_WhenIdProvided_ShouldStoreCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();

        // Act
        var query = new GetUserDoctorByIdQuery(id);

        // Assert
        query.Id.Should().Be(id);
    }

    [Fact]
    public void Result_WhenCreated_ShouldStorePropertiesCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var name = "Dr. João Silva";
        var crm = "12345";
        var email = "joao.silva@example.com";
        var phone = "+55 11 98765-4321";
        var profilePictureUrl = "https://example.com/profile.jpg";
        var stateName = "São Paulo";
        var cityName = "São Paulo";

        // Act
        var result = new GetUserDoctorByIdResult
        {
            Id = id,
            Name = name,
            CRM = crm,
            Email = email,
            Phone = phone,
            ProfilePictureUrl = profilePictureUrl,
            StateName = stateName,
            CityName = cityName
        };

        // Assert
        result.Id.Should().Be(id);
        result.Name.Should().Be(name);
        result.CRM.Should().Be(crm);
        result.Email.Should().Be(email);
        result.Phone.Should().Be(phone);
        result.ProfilePictureUrl.Should().Be(profilePictureUrl);
        result.StateName.Should().Be(stateName);
        result.CityName.Should().Be(cityName);
    }

    [Fact]
    public void Result_WhenCreated_ShouldHaveEmptyProfessionalRecords()
    {
        // Arrange & Act
        var result = new GetUserDoctorByIdResult();

        // Assert
        result.ProfessionalRecords.Should().NotBeNull();
        result.ProfessionalRecords.Should().BeEmpty();
    }

    [Fact]
    public void Result_WhenProfessionalRecordsDefined_ShouldStoreCorrectly()
    {
        // Arrange
        var professionalRecords = new List<DoctorProfessionalRecordDto>
        {
            new() {
                EducationalInstitution = "Universidade de São Paulo",
                IsCompleted = true,
                Type = ProfessionalRecordTypeEnum.HigherEducation,
                Course = "Medicina",
                RQE = "12345",
                ProfessionalRecordName = "Graduação",
                SpecialtyName = "Cardiologia",
                YearCompleted = "2020"
            }
        };

        // Act
        var result = new GetUserDoctorByIdResult
        {
            Id = Guid.NewGuid().ToString(),
            ProfessionalRecords = professionalRecords
        };

        // Assert
        result.ProfessionalRecords.Should().HaveCount(1);
        result.ProfessionalRecords.First().EducationalInstitution.Should().Be("Universidade de São Paulo");
    }

    [Fact]
    public void Result_WhenAllPropertiesDefined_ShouldStoreCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var name = "Dr. Maria Santos";
        var crm = "54321";
        var email = "maria.santos@example.com";
        var phone = "+55 21 99999-8888";
        var profilePictureUrl = "https://example.com/maria.jpg";
        var stateName = "Rio de Janeiro";
        var cityName = "Rio de Janeiro";
        var professionalRecords = new List<DoctorProfessionalRecordDto>
        {
            new()
            {
                EducationalInstitution = "UFRJ",
                IsCompleted = true,
                Type = ProfessionalRecordTypeEnum.Specialization,
                SpecialtyName = "Pediatria"
            }
        };

        // Act
        var result = new GetUserDoctorByIdResult
        {
            Id = id,
            Name = name,
            CRM = crm,
            Email = email,
            Phone = phone,
            ProfilePictureUrl = profilePictureUrl,
            StateName = stateName,
            CityName = cityName,
            ProfessionalRecords = professionalRecords
        };

        // Assert
        result.Id.Should().Be(id);
        result.Name.Should().Be(name);
        result.CRM.Should().Be(crm);
        result.Email.Should().Be(email);
        result.Phone.Should().Be(phone);
        result.ProfilePictureUrl.Should().Be(profilePictureUrl);
        result.StateName.Should().Be(stateName);
        result.CityName.Should().Be(cityName);
        result.ProfessionalRecords.Should().HaveCount(1);
    }

    [Fact]
    public void DoctorProfessionalRecordDto_WhenCreated_ShouldStorePropertiesCorrectly()
    {
        // Arrange
        var educationalInstitution = "USP";
        var isCompleted = true;
        var type = ProfessionalRecordTypeEnum.HigherEducation;
        var course = "Medicina";
        var rqe = "98765";
        var professionalRecordName = "Residência";
        var specialtyName = "Ortopedia";
        var yearCompleted = "2022";

        // Act
        var dto = new DoctorProfessionalRecordDto
        {
            EducationalInstitution = educationalInstitution,
            IsCompleted = isCompleted,
            Type = type,
            Course = course,
            RQE = rqe,
            ProfessionalRecordName = professionalRecordName,
            SpecialtyName = specialtyName,
            YearCompleted = yearCompleted
        };

        // Assert
        dto.EducationalInstitution.Should().Be(educationalInstitution);
        dto.IsCompleted.Should().Be(isCompleted);
        dto.Type.Should().Be(type);
        dto.Course.Should().Be(course);
        dto.RQE.Should().Be(rqe);
        dto.ProfessionalRecordName.Should().Be(professionalRecordName);
        dto.SpecialtyName.Should().Be(specialtyName);
        dto.YearCompleted.Should().Be(yearCompleted);
    }

    [Fact]
    public void DoctorProfessionalRecordDto_WhenOptionalFieldsAreNull_ShouldAllowNullValues()
    {
        // Arrange & Act
        var dto = new DoctorProfessionalRecordDto
        {
            EducationalInstitution = "UNICAMP",
            IsCompleted = false,
            Type = ProfessionalRecordTypeEnum.HigherEducation,
            Course = null,
            RQE = null,
            ProfessionalRecordName = null,
            SpecialtyName = null,
            YearCompleted = null
        };

        // Assert
        dto.Course.Should().BeNull();
        dto.RQE.Should().BeNull();
        dto.ProfessionalRecordName.Should().BeNull();
        dto.SpecialtyName.Should().BeNull();
        dto.YearCompleted.Should().BeNull();
    }

    [Fact]
    public void DoctorProfessionalRecordDto_WhenIsCompletedIsTrue_ShouldReflectCompleteStatus()
    {
        // Arrange & Act
        var dto = new DoctorProfessionalRecordDto
        {
            EducationalInstitution = "UFMG",
            IsCompleted = true,
            Type = ProfessionalRecordTypeEnum.HigherEducation
        };

        // Assert
        dto.IsCompleted.Should().BeTrue();
    }

    [Fact]
    public void DoctorProfessionalRecordDto_WhenIsCompletedIsFalse_ShouldReflectIncompleteStatus()
    {
        // Arrange & Act
        var dto = new DoctorProfessionalRecordDto
        {
            EducationalInstitution = "UFBA",
            IsCompleted = false,
            Type = ProfessionalRecordTypeEnum.Specialization
        };

        // Assert
        dto.IsCompleted.Should().BeFalse();
    }

    [Fact]
    public void Result_WhenMultipleProfessionalRecords_ShouldStoreAll()
    {
        // Arrange
        var professionalRecords = new List<DoctorProfessionalRecordDto>
        {
            new()
            {
                EducationalInstitution = "USP",
                IsCompleted = true,
                Type = ProfessionalRecordTypeEnum.HigherEducation,
                Course = "Medicina"
            },
            new()
            {
                EducationalInstitution = "UNIFESP",
                IsCompleted = true,
                Type = ProfessionalRecordTypeEnum.Specialization,
                SpecialtyName = "Cirurgia Geral"
            },
            new()
            {
                EducationalInstitution = "UFRJ",
                IsCompleted = false,
                Type = ProfessionalRecordTypeEnum.Postgraduate,
                SpecialtyName = "Neurocirurgia"
            }
        };

        // Act
        var result = new GetUserDoctorByIdResult
        {
            Id = Guid.NewGuid().ToString(),
            ProfessionalRecords = professionalRecords
        };

        // Assert
        result.ProfessionalRecords.Should().HaveCount(3);
        result.ProfessionalRecords.ElementAt(0).EducationalInstitution.Should().Be("USP");
        result.ProfessionalRecords.ElementAt(1).EducationalInstitution.Should().Be("UNIFESP");
        result.ProfessionalRecords.ElementAt(2).EducationalInstitution.Should().Be("UFRJ");
    }

    [Fact]
    public void Result_WhenStringPropertiesEmpty_ShouldAllowEmptyValues()
    {
        // Arrange & Act
        var result = new GetUserDoctorByIdResult
        {
            Id = string.Empty,
            Name = string.Empty,
            CRM = string.Empty,
            Email = string.Empty,
            StateName = string.Empty,
            CityName = string.Empty
        };

        // Assert
        result.Id.Should().BeEmpty();
        result.Name.Should().BeEmpty();
        result.CRM.Should().BeEmpty();
        result.Email.Should().BeEmpty();
        result.StateName.Should().BeEmpty();
        result.CityName.Should().BeEmpty();
    }
}
