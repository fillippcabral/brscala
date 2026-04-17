using Branef.BRPlantao.Domain.Institutions;
using FluentNHibernate.Mapping;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.Institutions;

public class MemberMap : ClassMap<Member>
{
    public MemberMap()
    {
        Schema("Institutions");
        Table("Member");

        Id(x => x.Id).GeneratedBy.Assigned();
        Map(x => x.InstitutionId).Not.Nullable();
        Map(x => x.ParentInstitutionId).Nullable();
        Map(x => x.UserInstitutionId).Not.Nullable();
        Map(x => x.IsResponsible).Not.Nullable();
        Map(x => x.Active).Not.Nullable();
        Map(x => x.CreatedOn).Not.Nullable();
        Map(x => x.UpdatedOn).Not.Nullable();
        Map(x => x.DeletedOn).Nullable();
    }
}