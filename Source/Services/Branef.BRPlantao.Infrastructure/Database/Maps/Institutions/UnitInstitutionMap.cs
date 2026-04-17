using Branef.BRPlantao.Domain.Institutions;
using FluentNHibernate.Mapping;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.Institutions;

public class UnitInstitutionMap : SubclassMap<UnitInstitution>
{
    public UnitInstitutionMap()
    {
        Schema("Institutions");
        Table("UnitInstitution");
        KeyColumn("[Id]");

        Map(x => x.ParentInstitutionId).Not.Nullable();
        Map(x => x.CNPJ).Not.Nullable();
    }
}
