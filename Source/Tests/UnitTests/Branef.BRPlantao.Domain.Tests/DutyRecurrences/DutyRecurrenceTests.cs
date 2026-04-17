using Branef.BRPlantao.Domain.DutyRecurrences;
using Branef.BRPlantao.SharedKernel.Enums;
using FluentAssertions;

namespace Branef.BRPlantao.Domain.Tests.DutyRecurrences
{
    public class DutyRecurrenceTests
    {
        [Theory]
        [InlineData(RecurrenceTypeEnum.Weekly, 0, true)]
        [InlineData(RecurrenceTypeEnum.Weekly, 7, true)]
        [InlineData(RecurrenceTypeEnum.Weekly, 14, true)]
        [InlineData(RecurrenceTypeEnum.BiWeekly, 7, false)]
        [InlineData(RecurrenceTypeEnum.BiWeekly, 14, true)]
        [InlineData(RecurrenceTypeEnum.Monthly, 28, true)]
        public void IsApplicableOnDate_ShouldValidateIntervalCorrectly(
            RecurrenceTypeEnum type, int daysToAdd, bool expected)
        {
            // Arrange
            var start = new DateTime(2026, 1, 1);
            var end = start.AddYears(1);
            var recurrence = new DutyRecurrence("doc1", Guid.NewGuid(), Guid.NewGuid(), start, end, type);

            var target = start.AddDays(daysToAdd);

            // Act
            var result = recurrence.IsApplicableOnDate(target);

            // Assert
            result.Should().Be(expected);
        }

        [Fact]
        public void IsApplicableOnDate_ShouldReturnFalse_WhenOutsideDateRange()
        {
            var start = new DateTime(2026, 1, 10);
            var end = new DateTime(2026, 1, 20);
            var recurrence = new DutyRecurrence("doc1", Guid.NewGuid(), Guid.NewGuid(), start, end, RecurrenceTypeEnum.Weekly);

            recurrence.IsApplicableOnDate(start.AddDays(-7)).Should().BeFalse("Antes do inicio");
            recurrence.IsApplicableOnDate(end.AddDays(7)).Should().BeFalse("Depois do fim");
        }
    }
}