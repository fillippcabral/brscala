using Branef.BRPlantao.Domain.DutyDefinitions;
using Branef.BRPlantao.Domain.DutyRecurrences;
using Branef.BRPlantao.Domain.DutySchedules;
using Branef.BRPlantao.Domain.DutySchedules.Services;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Institutions.Entities;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Providers;
using Moq;

namespace Branef.BRPlantao.Domain.Tests.DutySchedules
{
    public class HandleScheduleRecurrenceCoordinatorTests
    {
        private readonly Mock<IDutyRecurrenceRepository> _recurrenceRepoMock;
        private readonly Mock<IDutyScheduleRepository> _scheduleRepoMock;
        private readonly Mock<IDutyDefinitionRepository> _definitionRepoMock;
        private readonly Mock<IInstitutionRepository> _institutionRepoMock;
        private readonly Mock<IDateTimeProvider> _timeProviderMock;

        private readonly HandleScheduleRecurrenceCoordinator _coordinator;

        public HandleScheduleRecurrenceCoordinatorTests()
        {
            _recurrenceRepoMock = new Mock<IDutyRecurrenceRepository>();
            _scheduleRepoMock = new Mock<IDutyScheduleRepository>();
            _definitionRepoMock = new Mock<IDutyDefinitionRepository>();
            _institutionRepoMock = new Mock<IInstitutionRepository>();
            _timeProviderMock = new Mock<IDateTimeProvider>();

            _coordinator = new HandleScheduleRecurrenceCoordinator(
                _recurrenceRepoMock.Object,
                _scheduleRepoMock.Object,
                _definitionRepoMock.Object,
                _institutionRepoMock.Object,
                _timeProviderMock.Object
            );
        }

        [Fact]
        public async Task ApplyRecurrence_ShouldUseCorrectTime_FromProvider()
        {
            // Arrange
            var sectorId = Guid.NewGuid();
            var recurrenceId = Guid.NewGuid();
            var defId = Guid.NewGuid();
            var shiftId = Guid.NewGuid();
            var scheduleId = Guid.NewGuid();

            _recurrenceRepoMock.Setup(r => r.GetAsyncById(recurrenceId))
                .ReturnsAsync(new DutyRecurrence("doc1", defId, sectorId, DateTime.Today, DateTime.Today.AddDays(30), RecurrenceTypeEnum.Weekly));

            _definitionRepoMock.Setup(d => d.GetAsyncById(defId))
                .ReturnsAsync(new DutyDefinition { InstitutionId = Guid.NewGuid(), ShiftId = shiftId });

            _institutionRepoMock.Setup(i => i.GetEntityAsync<Shift>(It.IsAny<System.Linq.Expressions.Expression<Func<Shift, bool>>>()))
                .ReturnsAsync(new Shift(Guid.NewGuid(), "Dia", new TimeSpan(7, 0, 0), new TimeSpan(19, 0, 0), "#241F17"));

            var schedule = new DutySchedule(Guid.NewGuid(), sectorId, 1, 2026);
            _scheduleRepoMock.Setup(s => s.GetUpcomingAsyncBySectorId(sectorId))
                .ReturnsAsync([schedule]);

            var simulatedTime = new DateTime(2026, 1, 15, 8, 0, 0);
            _timeProviderMock.Setup(t => t.GetUtcNow()).Returns(simulatedTime);

            // Act
            await _coordinator.ApplyRecurrenceToUpcomingSchedulesAsync(recurrenceId, sectorId);

            // Assert
            _timeProviderMock.Verify(t => t.GetUtcNow(), Times.Once);

            _scheduleRepoMock.Verify(s => s.UpdateAsync(schedule), Times.Once);
        }
    }
}