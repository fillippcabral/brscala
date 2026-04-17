using Branef.BRPlantao.Domain.DutyDefinitions.Enums;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.DutyDefinitions
{
    public class DutyDefinition : AggregateRoot<Guid>
    {
        public DutyDefinition() { }

        public DutyDefinition(
            string name, 
            decimal value, 
            bool isCriticalCare, 
            DutyDefinitionTypeEnum type,
            Guid institutionId, 
            int? specialtyId,
            Guid shiftId, 
            Guid sectorId, 
            string? description, 
            DayOfWeek? day, 
            DateTime? scheduledDate)
        {
            Id = Guid.NewGuid();
            Name = name;
            Value = value;
            IsCriticalCare = isCriticalCare;
            Type = type;

            InstitutionId = institutionId;
            SpecialtyId = specialtyId;
            ShiftId = shiftId;
            SectorId = sectorId;

            Description = description;
            Day = day;
            ScheduledDate = scheduledDate;

            CreatedOn = DateTime.UtcNow;
            Active = true;

            EnsureInvariants();
        }

        private void EnsureInvariants()
        {
            ValidateDutyDefinitionType();
        }

        public string Name { get; private set; }
        public decimal Value { get; init; }
        public bool IsCriticalCare { get; private set; }
        public DutyDefinitionTypeEnum Type { get; init; }
        public bool Active { get; private set; }
        public string? Description { get; private set; }
        public DayOfWeek? Day { get; init; }
        public DateTime? ScheduledDate { get; init; }

        public Guid InstitutionId { get; init; }
        public int? SpecialtyId { get; init; }
        public Guid ShiftId { get; init; }
        public Guid SectorId { get; init; }

        public DateTime CreatedOn { get; init; }
        public DateTime? UpdatedOn { get; private set; }

        public void Update(string name, bool isCriticalCare, string? description)
        {
            Name = name;
            IsCriticalCare = isCriticalCare;

            Description = description;

            UpdatedOn = DateTime.UtcNow;
        }

        public void Deactivate()
        {
            Active = false;

            UpdatedOn = DateTime.UtcNow;
        }

        private void ValidateDutyDefinitionType()
        {
            switch (Type)
            {
                case DutyDefinitionTypeEnum.Fixed when Day is null:
                    throw new BusinessException("DutyDefinition.MissingDayOfWeek",
                        "O plantão deve obrigatoriamente ter um dia da semana vinculado.");

                case DutyDefinitionTypeEnum.Extra when ScheduledDate is null:
                    throw new BusinessException("DutyDefinition.MissingScheduledDate",
                        "O plantão deve obrigatoriamente ter um vínculo a uma data específica.");

                case DutyDefinitionTypeEnum.Fixed when ScheduledDate is not null:
                    throw new BusinessException("DutyDefinition.InvalidScheduledDate",
                        "O plantão do tipo fixo não pode ter um vínculo a uma data específica.");

                case DutyDefinitionTypeEnum.Extra when Day is not null:
                    throw new BusinessException("DutyDefinition.InvalidDayOfWeek",
                        "O plantão do tipo extra não pode ter um dia da semana vinculado.");
            }
        }

        public void EnsureDoctorSpecialtyMatch(IEnumerable<int?> doctorSpecialtyIds)
        {
            if (SpecialtyId == null)
                return;

            if (!doctorSpecialtyIds.Contains(SpecialtyId))
                throw new BusinessException("DutyDefinition.DoctorSpecialtyMismatch",
                    "A especialidade do médico não corresponde à especialidade do plantão.");
        }

        public void EnsureIsActive()
        {
            if (!Active)
                throw new BusinessException("DutyDefinition.Inactive", "O plantão está inativo.");
        }

        public bool IsApplicableOnDate(DateTime date)
        {
            return Type switch
            {
                DutyDefinitionTypeEnum.Fixed =>
                    Day == date.DayOfWeek,

                DutyDefinitionTypeEnum.Extra when ScheduledDate.HasValue =>
                    ScheduledDate.Value.Date == date,

                _ => false
            };
        }
    }
}
