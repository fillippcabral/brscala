using Branef.BRPlantao.Domain.Users;
using FluentNHibernate.Mapping;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.Users;

public class UserDoctorMap : SubclassMap<UserDoctor>
{
    public UserDoctorMap()
    {
        Schema("Users");
        Table("UserDoctor");
        KeyColumn("[Id]");

        Map(x => x.CRM).Not.Nullable();
        Map(x => x.StateId).Not.Nullable();
        Map(x => x.CityId).Not.Nullable();

        HasMany(c => c.ProfessionalRecords).KeyColumn("UserDoctorId").Where(" DeletedOn IS NULL ").ExtraLazyLoad().AsSet().BatchSize(15).Cascade.AllDeleteOrphan();

    }
}