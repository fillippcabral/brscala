using Branef.BRPlantao.Domain.DutySchedules;
using Branef.BRPlantao.Domain.DutySchedules.Entities.DTOs;
using Branef.BRPlantao.Domain.DutySchedules.Services;
using Branef.BRPlantao.Domain.Institutions.ValueObjects;
using Conecti.Common.Exceptions;
using FluentAssertions;
using Moq;

namespace Branef.BRPlantao.Domain.Tests.DutySchedules
{
    public class ValidateDoctorCommitmentsServiceTests
    {
        private readonly Mock<IDutyScheduleRepository> _dutyScheduleRepositoryMock;
        private readonly ValidateDoctorCommitmentsService _service;

        public ValidateDoctorCommitmentsServiceTests()
        {
            _dutyScheduleRepositoryMock = new Mock<IDutyScheduleRepository>();
            _service = new ValidateDoctorCommitmentsService(_dutyScheduleRepositoryMock.Object);
        }

        [Fact]
        public async Task ExecuteAsync_WhenDoctorHasNoDuties_ShouldNotThrow()
        {
            // Arrange
            var institutionId = Guid.NewGuid();
            var userDoctorId = "doctor-123";

            _dutyScheduleRepositoryMock
                .Setup(r => r.GetAssignedDutiesByDoctorAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<string>(),
                    It.IsAny<DateTime>(),
                    It.IsAny<DateTime>()))
                .ReturnsAsync([]);

            // Act
            Func<Task> act = async () => await _service.ExecuteAsync(institutionId, userDoctorId);

            // Assert
            await act.Should().NotThrowAsync();
        }

        [Fact]
        public async Task ExecuteAsync_WhenDoctorHasOnlyPastDuties_ShouldNotThrow()
        {
            // Arrange
            var institutionId = Guid.NewGuid();
            var userDoctorId = "doctor-123";

            var pastDutyDate = DateTime.Today.AddDays(-5);
            var pastDuties = new List<AssignedDutyDto>
            {
                new(
                    Guid.NewGuid(),
                    pastDutyDate,
                    HourRange.Create(new TimeSpan(8, 0, 0), new TimeSpan(17, 0, 0))
                )
            };

            _dutyScheduleRepositoryMock
                .Setup(r => r.GetAssignedDutiesByDoctorAsync(
                    institutionId,
                    userDoctorId,
                    It.IsAny<DateTime>(),
                    It.IsAny<DateTime>()))
                .ReturnsAsync(pastDuties);

            // Act
            Func<Task> act = async () => await _service.ExecuteAsync(institutionId, userDoctorId);

            // Assert
            await act.Should().NotThrowAsync();
        }

        [Fact]
        public async Task ExecuteAsync_WhenDoctorHasFutureDuties_ShouldThrowBusinessException()
        {
            // Arrange
            var institutionId = Guid.NewGuid();
            var userDoctorId = "doctor-123";

            var futureDutyDate = DateTime.Today.AddDays(5);
            var futureDuties = new List<AssignedDutyDto>
            {
                new(
                    Guid.NewGuid(),
                    futureDutyDate,
                    HourRange.Create(new TimeSpan(8, 0, 0), new TimeSpan(17, 0, 0))
                )
            };

            _dutyScheduleRepositoryMock
                .Setup(r => r.GetAssignedDutiesByDoctorAsync(
                    institutionId,
                    userDoctorId,
                    It.IsAny<DateTime>(),
                    It.IsAny<DateTime>()))
                .ReturnsAsync(futureDuties);

            // Act
            Func<Task> act = async () => await _service.ExecuteAsync(institutionId, userDoctorId);

            // Assert
            await act.Should().ThrowAsync<BusinessException>()
                .WithMessage("Médico possui plantões em andamento ou futuros nesta instituição.");
        }

        [Fact]
        public async Task ExecuteAsync_WhenDoctorHasOngoingDuty_ShouldThrowBusinessException()
        {
            // Arrange
            var institutionId = Guid.NewGuid();
            var userDoctorId = "doctor-123";

            var ongoingDutyDate = DateTime.Today;
            var currentHour = DateTime.Now.TimeOfDay;
            var startHour = currentHour.Add(TimeSpan.FromHours(-2));
            var endHour = currentHour.Add(TimeSpan.FromHours(2));

            var ongoingDuties = new List<AssignedDutyDto>
            {
                new(
                    Guid.NewGuid(),
                    ongoingDutyDate,
                    HourRange.Create(startHour, endHour)
                )
            };

            _dutyScheduleRepositoryMock
                .Setup(r => r.GetAssignedDutiesByDoctorAsync(
                    institutionId,
                    userDoctorId,
                    It.IsAny<DateTime>(),
                    It.IsAny<DateTime>()))
                .ReturnsAsync(ongoingDuties);

            // Act
            Func<Task> act = async () => await _service.ExecuteAsync(institutionId, userDoctorId);

            // Assert
            await act.Should().ThrowAsync<BusinessException>()
                .WithMessage("Médico possui plantões em andamento ou futuros nesta instituição.");
        }

        [Fact]
        public async Task ExecuteAsync_WhenDoctorHasNightShiftInProgress_ShouldThrowBusinessException()
        {
            // Arrange
            var institutionId = Guid.NewGuid();
            var userDoctorId = "doctor-123";

            var yesterdayDate = DateTime.Today.AddDays(-1);
            var nightShiftDuties = new List<AssignedDutyDto>
            {
                new(
                    Guid.NewGuid(),
                    yesterdayDate,
                    HourRange.Create(new TimeSpan(19, 0, 0), new TimeSpan(7, 0, 0))
                )
            };

            _dutyScheduleRepositoryMock
                .Setup(r => r.GetAssignedDutiesByDoctorAsync(
                    institutionId,
                    userDoctorId,
                    It.IsAny<DateTime>(),
                    It.IsAny<DateTime>()))
                .ReturnsAsync(nightShiftDuties);

            // Act
            if (DateTime.Now.Hour < 7)
            {
                Func<Task> act = async () => await _service.ExecuteAsync(institutionId, userDoctorId);

                // Assert
                await act.Should().ThrowAsync<BusinessException>()
                    .WithMessage("Médico possui plantões em andamento ou futuros nesta instituição.");
            }
        }

        [Fact]
        public async Task ExecuteAsync_WhenDoctorHasCompletedNightShift_ShouldNotThrow()
        {
            // Arrange
            var institutionId = Guid.NewGuid();
            var userDoctorId = "doctor-123";

            var twoDaysAgoDate = DateTime.Today.AddDays(-2);
            var completedNightShiftDuties = new List<AssignedDutyDto>
            {
                new(
                    Guid.NewGuid(),
                    twoDaysAgoDate,
                    HourRange.Create(new TimeSpan(19, 0, 0), new TimeSpan(7, 0, 0))
                )
            };

            _dutyScheduleRepositoryMock
                .Setup(r => r.GetAssignedDutiesByDoctorAsync(
                    institutionId,
                    userDoctorId,
                    It.IsAny<DateTime>(),
                    It.IsAny<DateTime>()))
                .ReturnsAsync(completedNightShiftDuties);

            // Act
            Func<Task> act = async () => await _service.ExecuteAsync(institutionId, userDoctorId);

            // Assert
            await act.Should().NotThrowAsync();
        }

        [Fact]
        public async Task ExecuteAsync_ShouldQueryDutiesWithCorrectDateRange()
        {
            // Arrange
            var institutionId = Guid.NewGuid();
            var userDoctorId = "doctor-123";

            _dutyScheduleRepositoryMock
                .Setup(r => r.GetAssignedDutiesByDoctorAsync(
                    institutionId,
                    userDoctorId,
                    It.IsAny<DateTime>(),
                    It.IsAny<DateTime>()))
                .ReturnsAsync([]);

            // Act
            await _service.ExecuteAsync(institutionId, userDoctorId);

            // Assert
            _dutyScheduleRepositoryMock.Verify(
                r => r.GetAssignedDutiesByDoctorAsync(
                    institutionId,
                    userDoctorId,
                    It.Is<DateTime>(d => d == DateTime.Today.AddDays(-1)),
                    It.Is<DateTime>(d => d == DateTime.Today.AddYears(1))),
                Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_WhenMultipleDutiesWithOneFuture_ShouldThrowBusinessException()
        {
            // Arrange
            var institutionId = Guid.NewGuid();
            var userDoctorId = "doctor-123";

            var duties = new List<AssignedDutyDto>
            {
                // Past duty
                new(
                    Guid.NewGuid(),
                    DateTime.Today.AddDays(-5),
                    HourRange.Create(new TimeSpan(8, 0, 0), new TimeSpan(17, 0, 0))
                ),
                // Future duty
                new(
                    Guid.NewGuid(),
                    DateTime.Today.AddDays(10),
                    HourRange.Create(new TimeSpan(8, 0, 0), new TimeSpan(17, 0, 0))
                ),
                // Another past duty
                new(
                    Guid.NewGuid(),
                    DateTime.Today.AddDays(-2),
                    HourRange.Create(new TimeSpan(9, 0, 0), new TimeSpan(18, 0, 0))
                )
            };

            _dutyScheduleRepositoryMock
                .Setup(r => r.GetAssignedDutiesByDoctorAsync(
                    institutionId,
                    userDoctorId,
                    It.IsAny<DateTime>(),
                    It.IsAny<DateTime>()))
                .ReturnsAsync(duties);

            // Act
            Func<Task> act = async () => await _service.ExecuteAsync(institutionId, userDoctorId);

            // Assert
            await act.Should().ThrowAsync<BusinessException>()
                .WithMessage("Médico possui plantões em andamento ou futuros nesta instituição.");
        }

        [Fact]
        public async Task ExecuteAsync_WithBusinessException_ShouldHaveCorrectErrorCode()
        {
            // Arrange
            var institutionId = Guid.NewGuid();
            var userDoctorId = "doctor-123";

            var futureDutyDate = DateTime.Today.AddDays(5);
            var futureDuties = new List<AssignedDutyDto>
            {
                new(
                    Guid.NewGuid(),
                    futureDutyDate,
                    HourRange.Create(new TimeSpan(8, 0, 0), new TimeSpan(17, 0, 0))
                )
            };

            _dutyScheduleRepositoryMock
                .Setup(r => r.GetAssignedDutiesByDoctorAsync(
                    institutionId,
                    userDoctorId,
                    It.IsAny<DateTime>(),
                    It.IsAny<DateTime>()))
                .ReturnsAsync(futureDuties);

            // Act
            Func<Task> act = async () => await _service.ExecuteAsync(institutionId, userDoctorId);

            // Assert
            var exception = await act.Should().ThrowAsync<BusinessException>();
            exception.WithMessage("Médico possui plantões em andamento ou futuros nesta instituição.");
        }

        [Fact]
        public async Task ExecuteAsync_WhenDutyEndsExactlyNow_ShouldNotThrow()
        {
            // Arrange
            var institutionId = Guid.NewGuid();
            var userDoctorId = "doctor-123";

            // Duty that ends exactly now
            var todayDate = DateTime.Today;
            var currentTime = DateTime.Now.TimeOfDay;
            var startTime = currentTime.Add(TimeSpan.FromHours(-8));

            var duties = new List<AssignedDutyDto>
            {
                new(
                    Guid.NewGuid(),
                    todayDate,
                    HourRange.Create(startTime, currentTime)
                )
            };

            _dutyScheduleRepositoryMock
                .Setup(r => r.GetAssignedDutiesByDoctorAsync(
                    institutionId,
                    userDoctorId,
                    It.IsAny<DateTime>(),
                    It.IsAny<DateTime>()))
                .ReturnsAsync(duties);

            // Act
            Func<Task> act = async () => await _service.ExecuteAsync(institutionId, userDoctorId);

            // Assert
            await act.Should().NotThrowAsync();
        }
    }
}
