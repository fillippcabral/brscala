using Branef.BRPlantao.Domain.Users;
using FluentNHibernate.Mapping;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.Users;

public class UserInstitutionMap : SubclassMap<UserInstitution>
{
    public UserInstitutionMap()
    {
        Schema("Users");
        Table("UserInstitution");
        KeyColumn("[Id]");

    }
}