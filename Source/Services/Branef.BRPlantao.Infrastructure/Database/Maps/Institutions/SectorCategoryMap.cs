using Branef.BRPlantao.Domain.Institutions.Entities;
using FluentNHibernate.Mapping;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.Institutions;

public class SectorCategoryMap : ClassMap<SectorCategory>
{
    public SectorCategoryMap()
    {
        Schema("Institutions");
        Id(x => x.Id);
        Map(x => x.Name).Not.Nullable();
        Map(x => x.MedicalComplexity).Not.Nullable();
        Map(x => x.CreatedOn).Not.Nullable();
        Map(x => x.UpdatedOn).Not.Nullable();
        Map(x => x.DeletedOn).Nullable();
    }
}
