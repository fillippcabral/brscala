using Branef.BRPlantao.Domain.DutyRecurrences;
using Branef.BRPlantao.Domain.DutySchedules.Entities;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.DutySchedules
{
    public class DutySchedule : AggregateRoot<Guid>
    {
        public DutySchedule() { }

        public DutySchedule(Guid institutionId, Guid sectorId, int month, int year)
        {
            Id = Guid.NewGuid();

            InstitutionId = institutionId;
            SectorId = sectorId;
            Month = month;
            Year = year;

            CreatedOn = DateTime.UtcNow;
        }

        public Guid InstitutionId { get; init; }
        public Guid SectorId { get; init; }
        public int Month { get; init; }
        public int Year { get; init; }

        public DateTime CreatedOn { get; init; }
        public DateTime? UpdatedOn { get; private set; }

        public ICollection<Duty> Duties { get; private set; } = [];

        public void AddDuty(Duty duty)
        {
            Duties.Add(duty);
            UpdatedOn = DateTime.UtcNow;
        }

        public void Update() => UpdatedOn = DateTime.Now;

        public Duty GetDutyByDutyIdOrThrow(Guid dutyId)
        {
            return Duties.FirstOrDefault(d => d.Id == dutyId)
                ?? throw new NotFoundException("ScheduleDuty.NotFound", "Plantão não encontrado nesta escala.");
        }

        public void ApplyLateRecurrence(DutyRecurrence recurrence, TimeSpan shiftStart, DateTime now)
        {
            var hasChanges = false;

            foreach (var duty in Duties)
            {
                if (!CanApplyRecurrence(duty, recurrence, now, shiftStart))
                    continue;

                duty.AssignDoctorFromRecurrence(recurrence);
                hasChanges = true;
            }

            if (hasChanges) UpdatedOn = now;
        }

        public void RemoveRecurrence(DutyRecurrence recurrence, TimeSpan shiftStart, DateTime now)
        {
            var hasChanges = false;

            foreach (var duty in Duties)
            {
                if (!CanRemoveRecurrence(duty, recurrence, now, shiftStart))
                    continue;

                duty.UnassignDoctor();
                hasChanges = true;
            }

            if (hasChanges) UpdatedOn = now;
        }

        private static bool CanApplyRecurrence(Duty duty, DutyRecurrence recurrence, DateTime now, TimeSpan shiftStart)
        {
            return duty.DutyDefinitionId == recurrence.DutyDefinitionId
                   && recurrence.IsApplicableOnDate(duty.ExecutionDate)
                   && IsDutyNotStarted(duty, now, shiftStart);
        }

        private static bool CanRemoveRecurrence(Duty duty, DutyRecurrence recurrence, DateTime now, TimeSpan shiftStart)
        {
            return duty.DutyDefinitionId == recurrence.DutyDefinitionId
                   && IsDutyNotStarted(duty, now, shiftStart);
        }

        private static bool IsDutyNotStarted(Duty duty, DateTime now, TimeSpan shiftStart)
        {
            return now <= duty.ExecutionDate.Date.Add(shiftStart);
        }
    }
}