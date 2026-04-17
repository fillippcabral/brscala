using Branef.BRPlantao.Domain.Institutions.Entities;
using FluentNHibernate.Mapping;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.Institutions;

public class SectorMap : ClassMap<Sector>
{
    public SectorMap()
    {
        Schema("Institutions");

        Id(x => x.Id).GeneratedBy.Assigned();
        Map(x => x.Name).Length(200).Not.Nullable();
        Map(x => x.IsCriticalCare).Not.Nullable();
        Map(x => x.CreatedOn).Not.Nullable();
        Map(x => x.UpdatedOn).Not.Nullable();
        Map(x => x.DeletedOn).Nullable();
        Map(x => x.InstitutionId).Not.Nullable();
        Map(x => x.CategoryId).Not.Nullable();

    }
}
