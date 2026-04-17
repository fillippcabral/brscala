using Branef.BRPlantao.Domain.Institutions.ValueObjects;

namespace Branef.BRPlantao.Domain.DutySchedules.Entities.DTOs
{
    public record AssignedDutyDto(
        Guid DutyId,
        DateTime ExecutionDate,
        HourRange Hours
    );
}
