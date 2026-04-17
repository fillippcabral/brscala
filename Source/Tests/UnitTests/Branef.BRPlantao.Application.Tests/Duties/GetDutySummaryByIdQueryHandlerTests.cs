using Branef.BRPlantao.Application.Duties.QueryHandlers;
using Branef.BRPlantao.Application.Shifts.DTOs;
using FluentAssertions;

namespace Branef.BRPlantao.Application.Tests.Duties;

public class GetDutySummaryByIdQueryHandlerTests
{
    #region Query Tests

    [Fact]
    public void Query_WhenCreated_ShouldHaveDefaultIdValues()
    {
        // Arrange & Act
        var query = new GetDutySummaryByIdQuery();

        // Assert
        query.Id.Should().Be(Guid.Empty);
        query.ScheduleId.Should().Be(Guid.Empty);
    }

    [Fact]
    public void Query_WhenSetIdsCalled_ShouldStoreCorrectly()
    {
        // Arrange
        var scheduleId = Guid.NewGuid();
        var id = Guid.NewGuid();
        var query = new GetDutySummaryByIdQuery();

        // Act
        query.SetIds(scheduleId, id);

        // Assert
        query.ScheduleId.Should().Be(scheduleId);
        query.Id.Should().Be(id);
    }

    #endregion

    #region Result Tests

    [Fact]
    public void Result_WhenCreated_ShouldStoreBasicPropertiesCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var institutionId = Guid.NewGuid();
        var sectorId = Guid.NewGuid();
        var executionDate = new DateTime(2025, 1, 15);

        // Act
        var result = new GetDutySummaryByIdResult
        {
            Id = id,
            InstitutionId = institutionId,
            SectorId = sectorId,
            InstitutionName = "Hospital Central",
            DutyDefinitionName = "Plantão UTI",
            ExecutionDate = executionDate,
            SectorName = "UTI",
            DutyDefinitionValue = 1234.56,
            SpecialtyName = "Cardiologia"
        };

        // Assert
        result.Id.Should().Be(id);
        result.InstitutionId.Should().Be(institutionId);
        result.SectorId.Should().Be(sectorId);
        result.InstitutionName.Should().Be("Hospital Central");
        result.DutyDefinitionName.Should().Be("Plantão UTI");
        result.ExecutionDate.Should().Be(executionDate);
        result.SectorName.Should().Be("UTI");
        result.DutyDefinitionValue.Should().Be(1234.56);
        result.SpecialtyName.Should().Be("Cardiologia");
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
        var result = new GetDutySummaryByIdResult
        {
            Id = Guid.NewGuid(),
            InstitutionId = Guid.NewGuid(),
            SectorId = Guid.NewGuid(),
            InstitutionName = "Hospital Central",
            DutyDefinitionName = "Plantão UTI",
            ExecutionDate = DateTime.Today,
            SectorName = "UTI",
            DutyDefinitionValue = 1000,
            SpecialtyName = null,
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

    #endregion
}
