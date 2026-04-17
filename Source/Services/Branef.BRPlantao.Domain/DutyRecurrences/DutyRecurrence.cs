using Branef.BRPlantao.SharedKernel.Enums;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.DutyRecurrences
{
    public class DutyRecurrence : AggregateRoot<Guid>
    {
        public DutyRecurrence() { }

        public DutyRecurrence(string userDoctorId, Guid dutyDefinitionId, Guid sectorId, DateTime startDate,
            DateTime endDate, RecurrenceTypeEnum recurrenceType)
        {
            Id = Guid.NewGuid();

            UserDoctorId = userDoctorId;
            DutyDefinitionId = dutyDefinitionId;
            SectorId = sectorId;

            StartDate = startDate;
            EndDate = endDate;
            RecurrenceType = recurrenceType;

            Canceled = false;
            CreatedOn = DateTime.UtcNow;
        }

        public string UserDoctorId { get; private set; }
        public Guid DutyDefinitionId { get; init; }
        public Guid SectorId { get; init; }

        public DateTime StartDate { get; init; }
        public DateTime EndDate { get; private set; }
        public RecurrenceTypeEnum RecurrenceType { get; private set; }
        public bool Canceled { get; private set; }

        public DateTime CreatedOn { get; init; }
        public DateTime? UpdatedOn { get; private set; }

        public void Update(string userDoctorId, DateTime endDate, RecurrenceTypeEnum recurrence)
        {
            UserDoctorId = userDoctorId;
            EndDate = endDate;
            RecurrenceType = recurrence;

            UpdatedOn = DateTime.UtcNow;
        }

        public void Cancel()
        {
            Canceled = true;

            UpdatedOn = DateTime.UtcNow;
        }

        public bool IsApplicableOnDate(DateTime targetDate)
        {
            if (targetDate.Date < StartDate.Date || targetDate.Date > EndDate.Date)
                return false;

            return RecurrenceType switch
            {
                RecurrenceTypeEnum.Weekly => true,

                RecurrenceTypeEnum.BiWeekly => DoesRecurrenceIntervalMatch(targetDate.Date, 2),

                RecurrenceTypeEnum.Monthly => DoesRecurrenceIntervalMatch(targetDate.Date, 4),

                _ => false
            };
        }

        private bool DoesRecurrenceIntervalMatch(DateTime targetDate, int intervalInWeeks)
        {
            const int DaysInAWeek = 7;

            TimeSpan timeElapsed = targetDate.Date - StartDate.Date;

            int weeksPassedSinceStart = timeElapsed.Days / DaysInAWeek;

            return (weeksPassedSinceStart % intervalInWeeks) == 0;
        }

        public void EnsureIsNotCanceled()
        {
            if (Canceled)
                throw new BusinessException("Recurrence.Canceled", "Recorrência de plantão está cancelada.");
        }
    }
}
