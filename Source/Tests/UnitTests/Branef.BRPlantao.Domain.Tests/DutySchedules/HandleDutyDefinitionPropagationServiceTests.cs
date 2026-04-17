using Branef.BRPlantao.Domain.DutyDefinitions;
using Branef.BRPlantao.Domain.DutyDefinitions.Enums;
using Branef.BRPlantao.Domain.DutySchedules;
using Branef.BRPlantao.Domain.DutySchedules.Services;
using Branef.BRPlantao.SharedKernel.Providers;
using FluentAssertions;
using Moq;

namespace Branef.BRPlantao.Domain.Tests.DutySchedules;

public class HandleDutyDefinitionPropagationServiceTests
{
    private readonly Mock<IDateTimeProvider> _dateTimeProviderMock;
    private readonly HandleDutyDefinitionPropagationService _service;

    public HandleDutyDefinitionPropagationServiceTests()
    {
        _dateTimeProviderMock = new Mock<IDateTimeProvider>();
        _service = new HandleDutyDefinitionPropagationService(_dateTimeProviderMock.Object);
    }

    [Fact]
    public void Execute_WithFixedDefinition_ShouldCreateDutiesOnMatchingWeekdays()
    {
        // Arrange
        var sectorId = Guid.NewGuid();
        var definition = new DutyDefinition("Plantão Segunda", 100, false, DutyDefinitionTypeEnum.Fixed,
            Guid.NewGuid(), null, Guid.NewGuid(), sectorId, null, DayOfWeek.Monday, null);

        var schedule = new DutySchedule(Guid.NewGuid(), sectorId, 3, 2026);

        _dateTimeProviderMock.Setup(p => p.GetNow()).Returns(new DateTime(2026, 1, 1));

        // Act
        var result = _service.Execute(definition, [schedule]);

        // Assert
        result.Should().HaveCount(1);
        result.Single().Duties.Should().HaveCount(5);
        result.Single().Duties.Should().OnlyContain(d =>
            d.DutyDefinitionId == definition.Id &&
            d.ExecutionDate.DayOfWeek == DayOfWeek.Monday);
    }

    [Fact]
    public void Execute_WithExtraDefinition_ShouldCreateDutyOnScheduledDate()
    {
        // Arrange
        var sectorId = Guid.NewGuid();
        var scheduledDate = new DateTime(2026, 3, 15);
        var definition = new DutyDefinition("Plantão Extra", 100, false, DutyDefinitionTypeEnum.Extra,
            Guid.NewGuid(), null, Guid.NewGuid(), sectorId, null, null, scheduledDate);

        var schedule = new DutySchedule(Guid.NewGuid(), sectorId, 3, 2026);

        _dateTimeProviderMock.Setup(p => p.GetNow()).Returns(new DateTime(2026, 3, 10));

        // Act
        var result = _service.Execute(definition, [schedule]);

        // Assert
        result.Should().HaveCount(1);
        result.Single().Duties.Should().HaveCount(1);
        result.Single().Duties.Single().ExecutionDate.Date.Should().Be(scheduledDate.Date);
    }

    [Fact]
    public void Execute_ShouldRespectCutoffDate_AndExcludePastDates()
    {
        // Arrange
        var sectorId = Guid.NewGuid();
        var definition = new DutyDefinition("Plantão Segunda", 100, false, DutyDefinitionTypeEnum.Fixed,
            Guid.NewGuid(), null, Guid.NewGuid(), sectorId, null, DayOfWeek.Monday, null);

        var schedule = new DutySchedule(Guid.NewGuid(), sectorId, 3, 2026);

        _dateTimeProviderMock.Setup(p => p.GetNow()).Returns(new DateTime(2026, 3, 8));

        // Act
        var result = _service.Execute(definition, [schedule]);

        // Assert
        result.Single().Duties.Should().HaveCount(4);
        result.Single().Duties.Should().NotContain(d => d.ExecutionDate.Date == new DateTime(2026, 3, 2));
    }

    [Fact]
    public void Execute_WhenNoApplicableDates_ShouldNotReturnSchedule()
    {
        // Arrange
        var sectorId = Guid.NewGuid();
        var definition = new DutyDefinition("Plantão Segunda", 100, false, DutyDefinitionTypeEnum.Fixed,
            Guid.NewGuid(), null, Guid.NewGuid(), sectorId, null, DayOfWeek.Monday, null);

        var schedule = new DutySchedule(Guid.NewGuid(), sectorId, 1, 2026);

        _dateTimeProviderMock.Setup(p => p.GetNow()).Returns(new DateTime(2026, 1, 31));

        // Act
        var result = _service.Execute(definition, [schedule]);

        // Assert
        result.Should().BeEmpty();
    }
}
