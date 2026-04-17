using Branef.BRPlantao.Domain.DutySchedules.Entities.Services;
using Branef.BRPlantao.Domain.DutySchedules;
using Branef.BRPlantao.Domain.Institutions.ValueObjects;
using Conecti.Common.Exceptions;
using FluentAssertions;
using Moq;
using Branef.BRPlantao.Domain.DutySchedules.Entities.DTOs;

namespace Branef.BRPlantao.Domain.Tests.Duties
{
    public class HandleDutyConflictServiceTests
    {
        private readonly Mock<IDutyScheduleRepository> _repoMock;
        private readonly HandleDutyConflictService _service;

        public HandleDutyConflictServiceTests()
        {
            _repoMock = new Mock<IDutyScheduleRepository>();
            _service = new HandleDutyConflictService(_repoMock.Object);
        }

        [Fact]
        public async Task Validate_ShouldThrow_WhenHoursOverlap()
        {
            // Arrange
            var targetDate = new DateTime(2026, 1, 15);

            var existingDto = new AssignedDutyDto(Guid.NewGuid(), targetDate,
                HourRange.Create(new TimeSpan(7, 0, 0), new TimeSpan(19, 0, 0)));

            _repoMock.Setup(r => r.GetAssignedDutiesByDoctorAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ReturnsAsync([existingDto]);

            var candidateHours = HourRange.Create(new TimeSpan(8, 0, 0), new TimeSpan(12, 0, 0));

            // Act
            Func<Task> act = async () => await _service.ValidateDoctorAvailabilityAsync(Guid.NewGuid(), "doc1", targetDate, candidateHours);

            // Assert
            await act.Should().ThrowAsync<BusinessException>().WithMessage("*Choque de horário*");
        }

        [Fact]
        public async Task Validate_ShouldPass_WithNightShiftTransition()
        {
            // Arrange
            var dutyDate = new DateTime(2026, 1, 14);
            var existingDto = new AssignedDutyDto(Guid.NewGuid(), dutyDate,
                HourRange.Create(new TimeSpan(19, 0, 0), new TimeSpan(7, 0, 0)));

            _repoMock.Setup(r => r.GetAssignedDutiesByDoctorAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ReturnsAsync([existingDto]);

            var targetDate = new DateTime(2026, 1, 15);
            var candidateHours = HourRange.Create(new TimeSpan(7, 0, 0), new TimeSpan(19, 0, 0));

            // Act & Assert
            await _service.ValidateDoctorAvailabilityAsync(Guid.NewGuid(), "doc1", targetDate, candidateHours);
        }
    }
}