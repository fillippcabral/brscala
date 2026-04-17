using Branef.BRPlantao.Application.DutyDefinitions.QueryHandlers;
using Branef.BRPlantao.Application.Shifts.DTOs;
using FluentAssertions;
using Branef.BRPlantao.Domain.DutyDefinitions.Enums;

namespace Branef.BRPlantao.Application.Tests.DutyDefinitions;

public class GetDutyDefinitionByIdQueryHandlerTests
{
    [Fact]
    public void Query_WhenIdProvided_ShouldStoreCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        var query = new GetDutyDefinitionByIdQuery
        {
            Id = id
        };

        // Assert
        query.Id.Should().Be(id);
    }

    [Fact]
    public void Query_WhenCreated_ShouldHaveDefaultIdValue()
    {
        // Arrange & Act
        var query = new GetDutyDefinitionByIdQuery();

        // Assert
        query.Id.Should().Be(Guid.Empty);
    }

    [Fact]
    public void Result_WhenCreated_ShouldStorePropertiesCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Plantão UTI";
        var value = 1500.00m;
        var isCriticalCare = true;
        var type = DutyDefinitionTypeEnum.Fixed;
        var active = true;
        var description = "Plantão de cuidados intensivos";
        var scheduledDate = DateTime.Today.AddDays(7);

        // Act
        var result = new GetDutyDefinitionByIdResult
        {
            Id = id,
            Name = name,
            Value = value,
            IsCriticalCare = isCriticalCare,
            Type = type,
            Active = active,
            Description = description,
            ScheduledDate = scheduledDate
        };

        // Assert
        result.Id.Should().Be(id);
        result.Name.Should().Be(name);
        result.Value.Should().Be(value);
        result.IsCriticalCare.Should().Be(isCriticalCare);
        result.Type.Should().Be(type);
        result.Active.Should().Be(active);
        result.Description.Should().Be(description);
        result.ScheduledDate.Should().Be(scheduledDate);
    }

    [Fact]
    public void Result_WhenCreated_ShouldHaveDayAsNull()
    {
        // Arrange & Act
        var result = new GetDutyDefinitionByIdResult();

        // Assert
        result.Day.Should().BeNull();
    }

    [Fact]
    public void Result_WhenScheduledDateIsNull_ShouldAllowNullValue()
    {
        // Arrange & Act
        var result = new GetDutyDefinitionByIdResult
        {
            Id = Guid.NewGuid(),
            Name = "Plantão Fixo",
            Value = 1000.00m,
            IsCriticalCare = false,
            Type = DutyDefinitionTypeEnum.Fixed,
            ScheduledDate = null
        };

        // Assert
        result.ScheduledDate.Should().BeNull();
    }

    [Fact]
    public void Result_WhenIsCriticalCareIsTrue_ShouldReflectCriticalCareStatus()
    {
        // Arrange & Act
        var result = new GetDutyDefinitionByIdResult
        {
            Id = Guid.NewGuid(),
            Name = "Plantão UTI",
            Value = 2000.00m,
            IsCriticalCare = true,
            Type = DutyDefinitionTypeEnum.Fixed
        };

        // Assert
        result.IsCriticalCare.Should().BeTrue();
    }

    [Fact]
    public void Result_WhenIsCriticalCareIsFalse_ShouldReflectNonCriticalCareStatus()
    {
        // Arrange & Act
        var result = new GetDutyDefinitionByIdResult
        {
            Id = Guid.NewGuid(),
            Name = "Plantão Enfermaria",
            Value = 800.00m,
            IsCriticalCare = false,
            Type = DutyDefinitionTypeEnum.Fixed
        };

        // Assert
        result.IsCriticalCare.Should().BeFalse();
    }

    [Fact]
    public void Result_WhenSectorDefined_ShouldStoreSectorCorrectly()
    {
        // Arrange
        var sectorId = Guid.NewGuid();
        var sectorName = "UTI Geral";
        var sector = new DutyDefinitionSectorDto(sectorId, sectorName);

        // Act
        var result = new GetDutyDefinitionByIdResult
        {
            Id = Guid.NewGuid(),
            Name = "Plantão",
            Value = 1500.00m,
            Sector = sector
        };

        // Assert
        result.Sector.Should().NotBeNull();
        result.Sector.Id.Should().Be(sectorId);
        result.Sector.Name.Should().Be(sectorName);
    }

    [Fact]
    public void Result_WhenSpecialtyDefined_ShouldStoreSpecialtyCorrectly()
    {
        // Arrange
        var specialtyId = 1;
        var specialtyName = "Cardiologia";
        var specialty = new DutyDefinitionSpecialtyDto(specialtyId, specialtyName);

        // Act
        var result = new GetDutyDefinitionByIdResult
        {
            Id = Guid.NewGuid(),
            Name = "Plantão Cardiologia",
            Value = 2000.00m,
            Specialty = specialty
        };

        // Assert
        result.Specialty.Should().NotBeNull();
        result.Specialty.Id.Should().Be(specialtyId);
        result.Specialty.Name.Should().Be(specialtyName);
    }

    [Fact]
    public void Result_WhenShiftDefined_ShouldStoreShiftCorrectly()
    {
        // Arrange
        var shiftId = Guid.NewGuid();
        var shiftName = "Plantão Dia";
        var startTime = new TimeSpan(8, 0, 0);
        var endTime = new TimeSpan(16, 0, 0);
        var colorHex = "#FF5733";
        var shift = new ShiftDto
        {
            Id = shiftId,
            Name = shiftName,
            StartTime = startTime,
            EndTime = endTime,
            ColorHex = colorHex
        };

        // Act
        var result = new GetDutyDefinitionByIdResult
        {
            Id = Guid.NewGuid(),
            Name = "Plantão Diurno",
            Value = 1200.00m,
            Shift = shift
        };

        // Assert
        result.Shift.Should().NotBeNull();
        result.Shift.Id.Should().Be(shiftId);
        result.Shift.Name.Should().Be(shiftName);
        result.Shift.StartTime.Should().Be(startTime);
        result.Shift.EndTime.Should().Be(endTime);
        result.Shift.ColorHex.Should().Be(colorHex);
    }

    [Fact]
    public void Result_WhenDayDefined_ShouldStoreDayCorrectly()
    {
        // Arrange
        var day = DayOfWeek.Monday;

        // Act
        var result = new GetDutyDefinitionByIdResult
        {
            Id = Guid.NewGuid(),
            Name = "Plantão Segunda",
            Value = 1500.00m,
            Day = day
        };

        // Assert
        result.Day.Should().Be(day);
    }

    [Fact]
    public void Result_WhenAllPropertiesDefined_ShouldStoreCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var name = "Plantão Completo";
        var value = 2500.00m;
        var isCriticalCare = true;
        var type = DutyDefinitionTypeEnum.Fixed;
        var active = true;
        var description = "Plantão completo com todos os detalhes";
        var scheduledDate = DateTime.Today.AddDays(10);
        var sector = new DutyDefinitionSectorDto(Guid.NewGuid(), "UTI Cardiológica");
        var specialty = new DutyDefinitionSpecialtyDto(2, "Pediatria");
        var shift = new ShiftDto
        {
            Id = Guid.NewGuid(),
            Name = "Plantão Noite",
            StartTime = new TimeSpan(20, 0, 0),
            EndTime = new TimeSpan(8, 0, 0),
            ColorHex = "#0000FF"
        };
        var day = DayOfWeek.Tuesday;

        // Act
        var result = new GetDutyDefinitionByIdResult
        {
            Id = id,
            Name = name,
            Value = value,
            IsCriticalCare = isCriticalCare,
            Type = type,
            Active = active,
            Description = description,
            ScheduledDate = scheduledDate,
            Sector = sector,
            Specialty = specialty,
            Shift = shift,
            Day = day
        };

        // Assert
        result.Id.Should().Be(id);
        result.Name.Should().Be(name);
        result.Value.Should().Be(value);
        result.IsCriticalCare.Should().Be(isCriticalCare);
        result.Type.Should().Be(type);
        result.Active.Should().Be(active);
        result.Description.Should().Be(description);
        result.ScheduledDate.Should().Be(scheduledDate);
        result.Sector.Should().Be(sector);
        result.Specialty.Should().Be(specialty);
        result.Shift.Should().Be(shift);
        result.Day.Should().Be(day);
    }

    [Fact]
    public void Result_WhenValueHasDecimalPlaces_ShouldStoreCorrectly()
    {
        // Arrange & Act
        var result = new GetDutyDefinitionByIdResult
        {
            Id = Guid.NewGuid(),
            Name = "Plantão Preciso",
            Value = 1234.56m,
            IsCriticalCare = false,
            Type = DutyDefinitionTypeEnum.Fixed
        };

        // Assert
        result.Value.Should().Be(1234.56m);
    }

    [Theory]
    [InlineData(DayOfWeek.Monday)]
    [InlineData(DayOfWeek.Tuesday)]
    [InlineData(DayOfWeek.Wednesday)]
    [InlineData(DayOfWeek.Thursday)]
    [InlineData(DayOfWeek.Friday)]
    [InlineData(DayOfWeek.Saturday)]
    [InlineData(DayOfWeek.Sunday)]
    public void Result_WhenDifferentDays_ShouldStoreCorrectly(DayOfWeek day)
    {
        // Arrange & Act
        var result = new GetDutyDefinitionByIdResult
        {
            Id = Guid.NewGuid(),
            Name = $"Plantão {day}",
            Value = 1500.00m,
            Day = day
        };

        // Assert
        result.Day.Should().Be(day);
    }

    [Fact]
    public void Result_WhenTypeIsExtra_ShouldStoreTypeCorrectly()
    {
        // Arrange
        var type = DutyDefinitionTypeEnum.Extra;

        // Act
        var result = new GetDutyDefinitionByIdResult
        {
            Id = Guid.NewGuid(),
            Name = "Plantão Extra",
            Value = 2500.00m,
            Type = type,
            ScheduledDate = DateTime.Today.AddDays(5)
        };

        // Assert
        result.Type.Should().Be(type);
    }

    [Fact]
    public void Result_WhenTypeIsFixed_ShouldStoreTypeCorrectly()
    {
        // Arrange
        var type = DutyDefinitionTypeEnum.Fixed;

        // Act
        var result = new GetDutyDefinitionByIdResult
        {
            Id = Guid.NewGuid(),
            Name = "Plantão Fixo",
            Value = 1800.00m,
            Type = type
        };

        // Assert
        result.Type.Should().Be(type);
    }

    [Fact]
    public void Result_WhenDescriptionIsNull_ShouldAllowNullDescription()
    {
        // Arrange & Act
        var result = new GetDutyDefinitionByIdResult
        {
            Id = Guid.NewGuid(),
            Name = "Plantão",
            Value = 1000.00m,
            Description = null
        };

        // Assert
        result.Description.Should().BeNull();
    }

    [Fact]
    public void Result_WhenDayIsNull_ShouldAllowNullDay()
    {
        // Arrange & Act
        var result = new GetDutyDefinitionByIdResult
        {
            Id = Guid.NewGuid(),
            Name = "Plantão Extra",
            Value = 2000.00m,
            Type = DutyDefinitionTypeEnum.Extra,
            Day = null,
            ScheduledDate = DateTime.Today.AddDays(5)
        };

        // Assert
        result.Day.Should().BeNull();
    }

    [Fact]
    public void Result_WhenSettingRelatedEntities_ShouldReplaceExistingValues()
    {
        // Arrange
        var result = new GetDutyDefinitionByIdResult
        {
            Id = Guid.NewGuid(),
            Name = "Plantão",
            Value = 1500.00m,
            Sector = new DutyDefinitionSectorDto(Guid.NewGuid(), "Setor Antigo"),
            Specialty = new DutyDefinitionSpecialtyDto(1, "Especialidade Antiga"),
            Shift = new ShiftDto
            {
                Id = Guid.NewGuid(),
                Name = "Turno Antigo",
                StartTime = new TimeSpan(8, 0, 0),
                EndTime = new TimeSpan(16, 0, 0)
            }
        };

        var newSector = new DutyDefinitionSectorDto(Guid.NewGuid(), "Setor Novo");
        var newSpecialty = new DutyDefinitionSpecialtyDto(2, "Especialidade Nova");
        var newShift = new ShiftDto
        {
            Id = Guid.NewGuid(),
            Name = "Turno Novo",
            StartTime = new TimeSpan(20, 0, 0),
            EndTime = new TimeSpan(8, 0, 0)
        };

        // Act
        result.Sector = newSector;
        result.Specialty = newSpecialty;
        result.Shift = newShift;

        // Assert
        result.Sector.Should().Be(newSector);
        result.Sector.Name.Should().Be("Setor Novo");
        result.Specialty.Should().Be(newSpecialty);
        result.Specialty.Name.Should().Be("Especialidade Nova");
        result.Shift.Should().Be(newShift);
        result.Shift.Name.Should().Be("Turno Novo");
    }
}
