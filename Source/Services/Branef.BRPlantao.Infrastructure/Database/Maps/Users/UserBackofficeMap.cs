using Branef.BRPlantao.Domain.Users;
using FluentNHibernate.Mapping;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.Users;

public class UserBackofficeMap : SubclassMap<UserBackoffice>
{
    public UserBackofficeMap()
    {
        Schema("Users");
        Table("UserBackoffice");
        KeyColumn("[Id]");

        Map(x => x.IsAdmin).Not.Nullable();
    }
}