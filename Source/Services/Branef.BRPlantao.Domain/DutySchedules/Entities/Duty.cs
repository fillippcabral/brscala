using Branef.BRPlantao.Domain.DutyRecurrences;
using Branef.BRPlantao.Domain.DutySchedules.Enums;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.DutySchedules.Entities
{
    public class Duty : IEntity<Guid>
    {
        public Duty() { }

        public Duty(Guid dutyDefinitionId, Guid dutyScheduleId, DateTime executionDate)
        {
            Id = Guid.NewGuid();

            DutyDefinitionId = dutyDefinitionId;
            DutyScheduleId = dutyScheduleId;
            ExecutionDate = executionDate;

            Status = DutyStatusEnum.NotAssigned;
            Blocked = false;
            CreatedOn = DateTime.UtcNow;
        }

        public Guid Id { get; init; }
        public Guid DutyDefinitionId { get; init; }

        public Guid DutyScheduleId { get; init; }
        public DateTime ExecutionDate { get; init; }
        public DutyStatusEnum Status { get; private set; }
        public bool Blocked { get; private set; }

        public DutyDoctorAssignmentTypeEnum? DoctorAssignmentType { get; private set; }
        public string? UserDoctorId { get; private set; }
        public Guid? DutyRecurrenceId { get; private set; }

        public DateTime CreatedOn { get; init; }
        public DateTime? UpdatedOn { get; private set; }

        public void UpdateBlockedStatus(bool blocked)
        {
            Blocked = blocked;

            UpdatedOn = DateTime.UtcNow;
        }

        public void AssignByDayDoctor(string userDoctorId)
        {
            UserDoctorId = userDoctorId;

            DutyRecurrenceId = null;
            DoctorAssignmentType = DutyDoctorAssignmentTypeEnum.ByDay;
            Status = DutyStatusEnum.Assigned;

            UpdatedOn = DateTime.UtcNow;
        }

        public void AssignFixedDoctor(string userDoctorId, Guid dutyRecurrenceId)
        {
            UserDoctorId = userDoctorId;
            DutyRecurrenceId = dutyRecurrenceId;

            DoctorAssignmentType = DutyDoctorAssignmentTypeEnum.Fixed;
            Status = DutyStatusEnum.Assigned;

            UpdatedOn = DateTime.UtcNow;
        }

        public void AssignDoctorFromRecurrence(DutyRecurrence recurrence)
        {
            UserDoctorId = recurrence.UserDoctorId;
            DutyRecurrenceId = recurrence.Id;

            DoctorAssignmentType = DutyDoctorAssignmentTypeEnum.Fixed;
            Status = DutyStatusEnum.Assigned;

            UpdatedOn = DateTime.UtcNow;
        }

        public void UnassignDoctor()
        {
            UserDoctorId = null;
            DutyRecurrenceId = null;
            DoctorAssignmentType = null;
            Status = DutyStatusEnum.NotAssigned;

            UpdatedOn = DateTime.UtcNow;
        }

        public void EnsureNotBlocked()
        {
            if (Blocked)
                throw new BusinessException("Duty.Blocked", "O plantão está bloqueado e não pode ser alterado.");
        }

        public void EnsureNotStarted(TimeSpan start)
        {
            if (DateTime.UtcNow >= ExecutionDate.Date.Add(start))
                throw new BusinessException("Duty.AlreadyStarted", "Plantões passados não podem ser alterados.");
        }

        public void Announce()
        {
            EnsureNotBlocked();

            if (Status != DutyStatusEnum.NotAssigned)
                throw new BusinessException("Duty.Assigned", "O plantão já está alocado e não pode ser anunciado.");

            Status = DutyStatusEnum.Announced;
            UpdatedOn = DateTime.UtcNow;
        }

        public void AnnounceAsExchange()
        {
            EnsureNotBlocked();

            if (Status != DutyStatusEnum.Assigned)
                throw new BusinessException("Duty.NotAssigned", "O plantão precisa estar alocado para ser anunciado como troca.");

            Status = DutyStatusEnum.Announced;
            UpdatedOn = DateTime.UtcNow;
        }
    }
}