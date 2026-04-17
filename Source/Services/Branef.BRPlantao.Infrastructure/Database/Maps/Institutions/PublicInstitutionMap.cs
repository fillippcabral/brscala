using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Institutions.Enums;
using FluentNHibernate.Mapping;
using NHibernate.Type;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.Institutions;

public class PublicInstitutionMap : SubclassMap<PublicInstitution>
{
    public PublicInstitutionMap()
    {
        Schema("Institutions");
        Table("PublicInstitution");
        KeyColumn("[Id]");

        Map(x => x.PublicBond)
            .CustomType<EnumStringType<PublicBondEnum>>()
            .Length(50)
            .Nullable();
    }
}

