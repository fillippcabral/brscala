using Branef.BRPlantao.Application.Duties.QueryHandlers;
using Branef.BRPlantao.Application.Shifts.DTOs;
using Branef.BRPlantao.Application.UserDoctors.DTOs;
using Branef.BRPlantao.Domain.DutySchedules.Enums;
using Branef.BRPlantao.SharedKernel.Enums;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.Duties;

public class GetDutyByIdQueryHandlerTests
{
    #region Query Tests

    [Fact]
    public void Query_WhenIdsProvided_ShouldStoreCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var scheduleId = Guid.NewGuid();

        // Act
        var query = new GetDutyByIdQuery
        {
            Id = id,
            ScheduleId = scheduleId
        };

        // Assert
        query.Id.Should().Be(id);
        query.ScheduleId.Should().Be(scheduleId);
    }

    [Fact]
    public void Query_WhenCreated_ShouldHaveDefaultIdValues()
    {
        // Arrange & Act
        var query = new GetDutyByIdQuery();

        // Assert
        query.Id.Should().Be(Guid.Empty);
        query.ScheduleId.Should().Be(Guid.Empty);
    }

    #endregion

    #region Result Tests

    [Fact]
    public void Result_WhenCreated_ShouldStoreBasicPropertiesCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var doctorAssignmentType = DutyDoctorAssignmentTypeEnum.ByDay;
        var executionDate = DateTime.Today.AddDays(7);
        var blocked = true;

        // Act
        var result = new GetDutyByIdResult
        {
            Id = id,
            DoctorAssignmentType = doctorAssignmentType,
            ExecutionDate = executionDate,
            Blocked = blocked
        };

        // Assert
        result.Id.Should().Be(id);
        result.DoctorAssignmentType.Should().Be(doctorAssignmentType);
        result.ExecutionDate.Should().Be(executionDate);
        result.Blocked.Should().Be(blocked);
    }

    [Fact]
    public void Result_WhenDoctorAssigned_ShouldStoreDoctorCorrectly()
    {
        // Arrange
        var doctor = new UserDoctorDto
        {
            Id = Guid.NewGuid().ToString(),
            Name = "Dr. João Silva",
            CRM = "12345-SP",
            ProfilePictureUrl = "https://example.com/profile.jpg",
            SpecialtyName = "Cardiologia, Clínica Médica"
        };

        // Act
        var result = new GetDutyByIdResult
        {
            Id = Guid.NewGuid(),
            DoctorAssignmentType = DutyDoctorAssignmentTypeEnum.Fixed,
            ExecutionDate = DateTime.Today,
            Blocked = false,
            Doctor = doctor
        };

        // Assert
        result.Doctor.Should().NotBeNull();
        result.Doctor!.Id.Should().Be(doctor.Id);
        result.Doctor.Name.Should().Be(doctor.Name);
        result.Doctor.CRM.Should().Be(doctor.CRM);
        result.Doctor.ProfilePictureUrl.Should().Be(doctor.ProfilePictureUrl);
        result.Doctor.SpecialtyName.Should().Be(doctor.SpecialtyName);
    }

    [Fact]
    public void Result_WhenNoDoctorAssigned_ShouldAllowNullDoctor()
    {
        // Arrange & Act
        var result = new GetDutyByIdResult
        {
            Id = Guid.NewGuid(),
            DoctorAssignmentType = DutyDoctorAssignmentTypeEnum.ByDay,
            ExecutionDate = DateTime.Today,
            Blocked = false,
            Doctor = null
        };

        // Assert
        result.Doctor.Should().BeNull();
    }

    [Fact]
    public void Result_WhenDutyDefinitionProvided_ShouldStoreCorrectly()
    {
        // Arrange
        var dutyDefinition = new DutyDefinitionDto
        {
            Id = Guid.NewGuid(),
            Name = "Plantão UTI",
            Value = 1500.00m,
            SectorName = "Unidade de Terapia Intensiva",
            Description = "Plantão de cuidados intensivos",
            IsCriticalCare = true,
            Day = DayOfWeek.Monday
        };

        // Act
        var result = new GetDutyByIdResult
        {
            Id = Guid.NewGuid(),
            DoctorAssignmentType = DutyDoctorAssignmentTypeEnum.ByDay,
            ExecutionDate = DateTime.Today,
            Blocked = false,
            DutyDefinition = dutyDefinition
        };

        // Assert
        result.DutyDefinition.Should().NotBeNull();
        result.DutyDefinition.Id.Should().Be(dutyDefinition.Id);
        result.DutyDefinition.Name.Should().Be(dutyDefinition.Name);
        result.DutyDefinition.Value.Should().Be(dutyDefinition.Value);
        result.DutyDefinition.SectorName.Should().Be(dutyDefinition.SectorName);
        result.DutyDefinition.Description.Should().Be(dutyDefinition.Description);
        result.DutyDefinition.IsCriticalCare.Should().BeTrue();
        result.DutyDefinition.Day.Should().Be(DayOfWeek.Monday);
    }

    [Fact]
    public void Result_WhenRecurrenceProvided_ShouldStoreCorrectly()
    {
        // Arrange
        var recurrence = new DutyRecurrenceDto
        {
            Id = Guid.NewGuid(),
            RecurrenceType = RecurrenceTypeEnum.Weekly
        };

        // Act
        var result = new GetDutyByIdResult
        {
            Id = Guid.NewGuid(),
            DoctorAssignmentType = DutyDoctorAssignmentTypeEnum.Fixed,
            ExecutionDate = DateTime.Today,
            Blocked = false,
            Recurrence = recurrence
        };

        // Assert
        result.Recurrence.Should().NotBeNull();
        result.Recurrence!.Id.Should().Be(recurrence.Id);
        result.Recurrence.RecurrenceType.Should().Be(RecurrenceTypeEnum.Weekly);
    }

    [Fact]
    public void Result_WhenNoRecurrence_ShouldAllowNullRecurrence()
    {
        // Arrange & Act
        var result = new GetDutyByIdResult
        {
            Id = Guid.NewGuid(),
            DoctorAssignmentType = DutyDoctorAssignmentTypeEnum.ByDay,
            ExecutionDate = DateTime.Today,
            Blocked = false,
            Recurrence = null
        };

        // Assert
        result.Recurrence.Should().BeNull();
    }

    [Fact]
    public void Result_WhenShiftProvided_ShouldStoreCorrectly()
    {
        // Arrange
        var shift = new ShiftDto
        {
            Id = Guid.NewGuid(),
            Name = "Diurno",
            StartTime = new TimeSpan(8, 0, 0),
            EndTime = new TimeSpan(18, 0, 0),
            ColorHex = "#FF5733"
        };

        // Act
        var result = new GetDutyByIdResult
        {
            Id = Guid.NewGuid(),
            DoctorAssignmentType = DutyDoctorAssignmentTypeEnum.ByDay,
            ExecutionDate = DateTime.Today,
            Blocked = false,
            Shift = shift
        };

        // Assert
        result.Shift.Should().NotBeNull();
        result.Shift.Id.Should().Be(shift.Id);
        result.Shift.Name.Should().Be(shift.Name);
        result.Shift.StartTime.Should().Be(shift.StartTime);
        result.Shift.EndTime.Should().Be(shift.EndTime);
        result.Shift.ColorHex.Should().Be(shift.ColorHex);
    }

    [Fact]
    public void Result_WhenBlockedIsTrue_ShouldIndicateBlockedStatus()
    {
        // Arrange & Act
        var result = new GetDutyByIdResult
        {
            Id = Guid.NewGuid(),
            DoctorAssignmentType = DutyDoctorAssignmentTypeEnum.ByDay,
            ExecutionDate = DateTime.Today,
            Blocked = true
        };

        // Assert
        result.Blocked.Should().BeTrue();
    }

    [Fact]
    public void Result_WhenAllPropertiesDefined_ShouldStoreCompletelyCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var doctorAssignmentType = DutyDoctorAssignmentTypeEnum.Fixed;
        var executionDate = new DateTime(2024, 6, 15, 14, 30, 0);
        var blocked = false;

        var doctor = new UserDoctorDto
        {
            Id = Guid.NewGuid().ToString(),
            Name = "Dra. Ana Beatriz Costa",
            CRM = "98765-RJ",
            ProfilePictureUrl = "https://example.com/ana.jpg",
            SpecialtyName = "Pediatria, Neonatologia"
        };

        var dutyDefinition = new DutyDefinitionDto
        {
            Id = Guid.NewGuid(),
            Name = "Plantão Emergência",
            Value = 2000.00m,
            SectorName = "Pronto Socorro",
            Description = "Plantão de emergência 24h",
            IsCriticalCare = false,
            Day = DayOfWeek.Saturday
        };

        var recurrence = new DutyRecurrenceDto
        {
            Id = Guid.NewGuid(),
            RecurrenceType = RecurrenceTypeEnum.Monthly
        };

        var shift = new ShiftDto
        {
            Id = Guid.NewGuid(),
            Name = "Noturno",
            StartTime = new TimeSpan(19, 0, 0),
            EndTime = new TimeSpan(7, 0, 0),
            ColorHex = "#2C3E50"
        };

        // Act
        var result = new GetDutyByIdResult
        {
            Id = id,
            DoctorAssignmentType = doctorAssignmentType,
            ExecutionDate = executionDate,
            Blocked = blocked,
            Doctor = doctor,
            DutyDefinition = dutyDefinition,
            Recurrence = recurrence,
            Shift = shift
        };

        // Assert
        result.Id.Should().Be(id);
        result.DoctorAssignmentType.Should().Be(doctorAssignmentType);
        result.ExecutionDate.Should().Be(executionDate);
        result.Blocked.Should().BeFalse();
        result.Doctor.Should().NotBeNull();
        result.Doctor!.Name.Should().Be("Dra. Ana Beatriz Costa");
        result.DutyDefinition.Should().NotBeNull();
        result.DutyDefinition.Name.Should().Be("Plantão Emergência");
        result.DutyDefinition.Value.Should().Be(2000.00m);
        result.Recurrence.Should().NotBeNull();
        result.Recurrence!.RecurrenceType.Should().Be(RecurrenceTypeEnum.Monthly);
        result.Shift.Should().NotBeNull();
        result.Shift.Name.Should().Be("Noturno");
    }

    #endregion

    #region DutyDoctorDto Tests

    [Fact]
    public void DutyDoctorDto_WhenCreated_ShouldStorePropertiesCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var profilePictureUrl = "https://example.com/doctor.jpg";
        var name = "Dr. Carlos Alberto";
        var crm = "54321-MG";
        var specialtyName = "Ortopedia, Traumatologia";

        // Act
        var dto = new UserDoctorDto
        {
            Id = id,
            ProfilePictureUrl = profilePictureUrl,
            Name = name,
            CRM = crm,
            SpecialtyName = specialtyName
        };

        // Assert
        dto.Id.Should().Be(id);
        dto.ProfilePictureUrl.Should().Be(profilePictureUrl);
        dto.Name.Should().Be(name);
        dto.CRM.Should().Be(crm);
        dto.SpecialtyName.Should().Be(specialtyName);
    }

    [Fact]
    public void DutyDoctorDto_WhenCreated_ShouldAllowNullableProperties()
    {
        // Arrange & Act
        var dto = new UserDoctorDto
        {
            Id = null,
            ProfilePictureUrl = null,
            Name = null,
            CRM = null,
            SpecialtyName = null
        };

        // Assert
        dto.Id.Should().BeNull();
        dto.ProfilePictureUrl.Should().BeNull();
        dto.Name.Should().BeNull();
        dto.CRM.Should().BeNull();
        dto.SpecialtyName.Should().BeNull();
    }

    [Fact]
    public void DutyDoctorDto_WhenMultipleSpecialties_ShouldStoreAggregatedString()
    {
        // Arrange
        var specialtyName = "Cardiologia, Clínica Médica, Geriatria";

        // Act
        var dto = new UserDoctorDto
        {
            Id = Guid.NewGuid().ToString(),
            Name = "Dr. José Silva",
            CRM = "11111-SP",
            SpecialtyName = specialtyName
        };

        // Assert
        dto.SpecialtyName.Should().Be(specialtyName);
        dto.SpecialtyName.Should().Contain("Cardiologia");
        dto.SpecialtyName.Should().Contain("Clínica Médica");
        dto.SpecialtyName.Should().Contain("Geriatria");
    }

    #endregion

    #region DutyDefinitionDto Tests

    [Fact]
    public void DutyDefinitionDto_WhenCreated_ShouldStorePropertiesCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Plantão Pronto Socorro";
        var value = 1800.50m;
        var sectorName = "Emergência";
        var description = "Atendimento de emergência";
        var isCriticalCare = false;
        var day = DayOfWeek.Wednesday;

        // Act
        var dto = new DutyDefinitionDto
        {
            Id = id,
            Name = name,
            Value = value,
            SectorName = sectorName,
            Description = description,
            IsCriticalCare = isCriticalCare,
            Day = day
        };

        // Assert
        dto.Id.Should().Be(id);
        dto.Name.Should().Be(name);
        dto.Value.Should().Be(value);
        dto.SectorName.Should().Be(sectorName);
        dto.Description.Should().Be(description);
        dto.IsCriticalCare.Should().BeFalse();
        dto.Day.Should().Be(DayOfWeek.Wednesday);
    }

    [Fact]
    public void DutyDefinitionDto_WhenDescriptionIsNull_ShouldAllowNullValue()
    {
        // Arrange & Act
        var dto = new DutyDefinitionDto
        {
            Id = Guid.NewGuid(),
            Name = "Plantão",
            Value = 1000.00m,
            SectorName = "Setor A",
            Description = null,
            IsCriticalCare = false,
            Day = DayOfWeek.Monday
        };

        // Assert
        dto.Description.Should().BeNull();
    }

    [Fact]
    public void DutyDefinitionDto_WhenIsCriticalCare_ShouldIndicateCorrectly()
    {
        // Arrange & Act
        var dto = new DutyDefinitionDto
        {
            Id = Guid.NewGuid(),
            Name = "Plantão UTI Coronariana",
            Value = 3000.00m,
            SectorName = "UTI Coronariana",
            IsCriticalCare = true,
            Day = DayOfWeek.Thursday
        };

        // Assert
        dto.IsCriticalCare.Should().BeTrue();
    }

    [Fact]
    public void DutyDefinitionDto_WhenValueIsDecimal_ShouldStorePreciseValue()
    {
        // Arrange
        var value = 1234.56m;

        // Act
        var dto = new DutyDefinitionDto
        {
            Id = Guid.NewGuid(),
            Name = "Plantão",
            Value = value,
            SectorName = "Setor",
            Day = DayOfWeek.Friday
        };

        // Assert
        dto.Value.Should().Be(value);
        dto.Value.Should().BeApproximately(1234.56m, 0.001m);
    }

    #endregion

    #region DutyRecurrenceDto Tests

    [Fact]
    public void DutyRecurrenceDto_WhenCreated_ShouldStorePropertiesCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var recurrenceType = RecurrenceTypeEnum.Weekly;

        // Act
        var dto = new DutyRecurrenceDto
        {
            Id = id,
            RecurrenceType = recurrenceType
        };

        // Assert
        dto.Id.Should().Be(id);
        dto.RecurrenceType.Should().Be(RecurrenceTypeEnum.Weekly);
    }

    [Fact]
    public void DutyRecurrenceDto_WhenCreated_ShouldAllowNullableProperties()
    {
        // Arrange & Act
        var dto = new DutyRecurrenceDto
        {
            Id = null,
            RecurrenceType = null
        };

        // Assert
        dto.Id.Should().BeNull();
        dto.RecurrenceType.Should().BeNull();
    }

    [Fact]
    public void DutyRecurrenceDto_WhenRecurrenceTypeIsMonthly_ShouldStoreCorrectly()
    {
        // Arrange & Act
        var dto = new DutyRecurrenceDto
        {
            Id = Guid.NewGuid(),
            RecurrenceType = RecurrenceTypeEnum.Monthly
        };

        // Assert
        dto.RecurrenceType.Should().Be(RecurrenceTypeEnum.Monthly);
    }

    #endregion

    #region Integration Tests Scenarios

    [Fact]
    public void Result_WhenDutyIsFixed_ShouldHaveDoctorAndRecurrence()
    {
        // Arrange - Simulating a fixed duty assignment
        var result = new GetDutyByIdResult
        {
            Id = Guid.NewGuid(),
            DoctorAssignmentType = DutyDoctorAssignmentTypeEnum.Fixed,
            ExecutionDate = DateTime.Today,
            Blocked = false,
            Doctor = new UserDoctorDto
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Dr. Pedro Santos",
                CRM = "11223-SP"
            },
            Recurrence = new DutyRecurrenceDto
            {
                Id = Guid.NewGuid(),
                RecurrenceType = RecurrenceTypeEnum.Weekly
            }
        };

        // Act & Assert
        result.DoctorAssignmentType.Should().Be(DutyDoctorAssignmentTypeEnum.Fixed);
        result.Doctor.Should().NotBeNull();
        result.Recurrence.Should().NotBeNull();
    }

    [Fact]
    public void Result_WhenDutyIsByDay_ShouldAllowNoRecurrence()
    {
        // Arrange - Simulating a by-day duty assignment without doctor assigned
        var result = new GetDutyByIdResult
        {
            Id = Guid.NewGuid(),
            DoctorAssignmentType = DutyDoctorAssignmentTypeEnum.ByDay,
            ExecutionDate = DateTime.Today,
            Blocked = false,
            Doctor = new UserDoctorDto
            {
                Id = Guid.NewGuid().ToString(),
                Name = "Dr. Pedro Santos",
                CRM = "11223-SP"
            },
            Recurrence = null
        };

        // Act & Assert
        result.DoctorAssignmentType.Should().Be(DutyDoctorAssignmentTypeEnum.ByDay);
        result.Doctor.Should().NotBeNull();
        result.Recurrence.Should().BeNull();
    }

    #endregion
}
