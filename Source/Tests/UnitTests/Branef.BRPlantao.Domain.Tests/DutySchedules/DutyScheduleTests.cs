using Branef.BRPlantao.Domain.DutyRecurrences;
using Branef.BRPlantao.Domain.DutySchedules;
using Branef.BRPlantao.Domain.DutySchedules.Entities;
using Branef.BRPlantao.Domain.DutySchedules.Enums;
using Branef.BRPlantao.SharedKernel.Enums;
using FluentAssertions;

namespace Branef.BRPlantao.Domain.Tests.DutySchedules
{
    public class DutyScheduleTests
    {
        private readonly DutySchedule _schedule;
        private readonly Guid _defId = Guid.NewGuid();
        private readonly TimeSpan _shiftStart = new(07, 0, 0);

        public DutyScheduleTests()
        {
            _schedule = new DutySchedule(Guid.NewGuid(), Guid.NewGuid(), 1, 2026);
        }

        [Fact]
        public void ApplyLateRecurrence_ShouldAssign_WhenDutyIsFuture()
        {
            // Arrange
            var dutyDate = new DateTime(2026, 1, 15);
            var duty = new Duty(_defId, _schedule.Id, dutyDate);
            _schedule.AddDuty(duty);

            var recurrence = new DutyRecurrence("doc1", _defId, _schedule.SectorId, new DateTime(2026, 1, 1), new DateTime(2026, 12, 31),
                RecurrenceTypeEnum.Weekly);

            var now = new DateTime(2026, 1, 15, 06, 0, 0);

            // Act
            _schedule.ApplyLateRecurrence(recurrence, _shiftStart, now);

            // Assert
            duty.UserDoctorId.Should().Be("doc1");
            duty.Status.Should().Be(DutyStatusEnum.Assigned);
        }

        [Fact]
        public void ApplyLateRecurrence_ShouldIgnore_WhenDutyAlreadyStarted()
        {
            // Arrange
            var dutyDate = new DateTime(2026, 1, 15);
            var duty = new Duty(_defId, _schedule.Id, dutyDate);
            _schedule.AddDuty(duty);

            var recurrence = new DutyRecurrence("doc1", _defId, _schedule.SectorId, new DateTime(2026, 1, 1), new DateTime(2026, 12, 31),
                RecurrenceTypeEnum.Weekly);

            var now = new DateTime(2026, 1, 15, 07, 01, 0);

            // Act
            _schedule.ApplyLateRecurrence(recurrence, _shiftStart, now);

            // Assert
            duty.UserDoctorId.Should().BeNull("O plantão já começou, não podemos trocar o médico magicamente.");
        }

        [Fact]
        public void RemoveRecurrence_ShouldNotTouch_PastDuties()
        {
            // Arrange
            var dutyDate = new DateTime(2026, 1, 10);
            var duty = new Duty(_defId, _schedule.Id, dutyDate);
            var recurrence = new DutyRecurrence("doc1", _defId, _schedule.SectorId, new DateTime(2026, 1, 1), new DateTime(2026, 12, 31),
                RecurrenceTypeEnum.Weekly);
            duty.AssignDoctorFromRecurrence(recurrence);
            _schedule.AddDuty(duty);

            var now = new DateTime(2026, 1, 15, 10, 0, 0);

            // Act
            _schedule.RemoveRecurrence(recurrence, _shiftStart, now);

            // Assert
            duty.UserDoctorId.Should().Be("doc1", "Histórico não deve ser apagado.");
        }
    }
}