using Branef.BRPlantao.Domain.DutySchedules;
using FluentNHibernate.Mapping;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.DutySchedules
{
    public class DutyScheduleMap : ClassMap<DutySchedule>
    {
        public DutyScheduleMap()
        {
            Schema("Duties");

            Id(x => x.Id).GeneratedBy.Assigned();
            Map(x => x.InstitutionId).Not.Nullable();
            Map(x => x.SectorId).Not.Nullable();

            Map(x => x.Month).Not.Nullable();
            Map(x => x.Year).Not.Nullable();

            Map(x => x.CreatedOn).Not.Nullable();
            Map(x => x.UpdatedOn).Nullable();

            HasMany(x => x.Duties)
                .BatchSize(100)
                .Inverse()
                .Cascade.All()
                .KeyColumn("DutyScheduleId");
        }
    }
}
