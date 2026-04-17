using Branef.BRPlantao.Domain.DutyDefinitions;
using Branef.BRPlantao.Domain.DutyDefinitions.Enums;
using FluentNHibernate.Mapping;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.DutyDefinitions;

public class DutyDefinitionMap : ClassMap<DutyDefinition>
{
    public DutyDefinitionMap()
    {
        Schema("Duties");

        Id(x => x.Id).GeneratedBy.Assigned();
        Map(x => x.Name).Not.Nullable().Length(255);
        Map(x => x.Value).Not.Nullable();
        Map(x => x.IsCriticalCare).Not.Nullable();
        Map(x => x.Description).Nullable().Length(4000);
        Map(x => x.Day).CustomType<DayOfWeek?>().Nullable();
        Map(x => x.ScheduledDate).Nullable();
        Map(x => x.Type).CustomType<DutyDefinitionTypeEnum>().Not.Nullable();
        Map(x => x.Active).Not.Nullable();

        Map(x => x.InstitutionId).Not.Nullable();
        Map(x => x.SpecialtyId).Nullable();
        Map(x => x.ShiftId).Not.Nullable();
        Map(x => x.SectorId).Not.Nullable();

        Map(x => x.CreatedOn).Not.Nullable();
        Map(x => x.UpdatedOn).Nullable();
    }
}