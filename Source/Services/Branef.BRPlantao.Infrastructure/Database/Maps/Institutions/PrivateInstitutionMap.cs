using Branef.BRPlantao.Domain.Institutions;
using FluentNHibernate.Mapping;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.Institutions;

public class PrivateInstitutionMap : SubclassMap<PrivateInstitution>
{
    public PrivateInstitutionMap()
    {
        Schema("Institutions");
        Table("PrivateInstitution");
        KeyColumn("[Id]");

        Map(x => x.CNPJ).Not.Nullable();
    }
}
