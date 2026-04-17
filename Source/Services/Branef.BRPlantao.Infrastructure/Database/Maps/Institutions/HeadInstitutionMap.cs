using Branef.BRPlantao.Domain.Institutions;
using FluentNHibernate.Mapping;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.Institutions;

public class HeadInstitutionMap : SubclassMap<HeadInstitution>
{
    public HeadInstitutionMap()
    {
        Schema("Institutions");
        Table("HeadInstitution");
        KeyColumn("[Id]");

        Map(x => x.CNPJ).Not.Nullable();

        HasMany(c => c.Unities).KeyColumn("ParentInstitutionId").Where(" DeletedOn IS NULL ").ExtraLazyLoad().AsSet().BatchSize(15).Cascade.AllDeleteOrphan();
    }
}

