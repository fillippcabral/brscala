using Branef.BRPlantao.Domain.Institutions.Entities;
using FluentNHibernate.Mapping;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.Institutions;

public class GroupMemberMap : ClassMap<GroupMember>
{
    public GroupMemberMap()
    {
        Schema("Institutions");

        Id(x => x.Id).GeneratedBy.Assigned();
        Map(x => x.GroupId).Not.Nullable();
        Map(x => x.DoctorAffiliationId).Not.Nullable();
        Map(x => x.BindingDate).Not.Nullable();
        Map(x => x.DeletedOn).Nullable();

    }
}
