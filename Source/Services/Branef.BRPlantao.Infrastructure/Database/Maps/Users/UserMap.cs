using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Domain.Users.Enums;
using FluentNHibernate.Mapping;
using NHibernate.Type;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.Users;

public class UserMap : ClassMap<User>
{
    public UserMap()
    {
        Schema("Users");

        Id(x => x.Id);

        Map(x => x.AutenticatorId).Nullable();
        Map(x => x.Name).Not.Nullable();
        Map(x => x.Email).Not.Nullable();

        Map(x => x.UserType)
           .CustomType<EnumStringType<UserTypeEnum>>()
           .Length(50)
           .Not.Nullable();

        Map(x => x.Active).Not.Nullable();
        Map(x => x.CPF).Nullable();
        Map(x => x.IsFirstAccess).Not.Nullable();
        Map(x => x.EmailVerified).Not.Nullable();
        Map(x => x.Phone).Nullable();
        Map(x => x.ProfilePictureUrl).Nullable();

        Map(x => x.LastLoginOn).Nullable();
        Map(x => x.CreatedOn).Not.Nullable();
        Map(x => x.UpdatedOn).Not.Nullable();
        Map(x => x.DeletedOn).Nullable();

    }
}