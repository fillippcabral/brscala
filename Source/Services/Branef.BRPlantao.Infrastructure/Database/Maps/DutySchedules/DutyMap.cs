using Branef.BRPlantao.Domain.DutySchedules.Entities;
using Branef.BRPlantao.Domain.DutySchedules.Enums;
using FluentNHibernate.Mapping;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.DutySchedules
{
    public class DutyMap : ClassMap<Duty>
    {
        public DutyMap()
        {
            Schema("Duties");

            Id(x => x.Id).GeneratedBy.Assigned();

            Map(x => x.DutyDefinitionId).Not.Nullable();
            Map(x => x.DutyScheduleId).Not.Nullable();
            Map(x => x.ExecutionDate).Not.Nullable();
            Map(x => x.Status).CustomType<DutyStatusEnum>().Not.Nullable();
            Map(x => x.Blocked).Not.Nullable();

            Map(x => x.DoctorAssignmentType).CustomType<DutyDoctorAssignmentTypeEnum>().Nullable();
            Map(x => x.UserDoctorId).Nullable();
            Map(x => x.DutyRecurrenceId).Nullable();

            Map(x => x.CreatedOn).Not.Nullable();
            Map(x => x.UpdatedOn).Nullable();
        }
    }
}
