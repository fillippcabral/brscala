using Branef.BRPlantao.Domain.DutyRecurrences;
using Branef.BRPlantao.SharedKernel.Enums;
using FluentNHibernate.Mapping;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.DutyRecurrences
{
    public class DutyRecurrenceMap : ClassMap<DutyRecurrence>
    {
        public DutyRecurrenceMap()
        {
            Schema("Duties");

            Id(x => x.Id).GeneratedBy.Assigned();
            Map(x => x.UserDoctorId).Not.Nullable();
            Map(x => x.DutyDefinitionId).Not.Nullable();
            Map(x => x.SectorId).Not.Nullable();

            Map(x => x.StartDate).Not.Nullable();
            Map(x => x.EndDate).Not.Nullable();
            Map(x => x.RecurrenceType).CustomType<RecurrenceTypeEnum>().Not.Nullable();
            Map(x => x.Canceled).Not.Nullable();

            Map(x => x.CreatedOn).Not.Nullable();
            Map(x => x.UpdatedOn).Nullable();
        }
    }
}
