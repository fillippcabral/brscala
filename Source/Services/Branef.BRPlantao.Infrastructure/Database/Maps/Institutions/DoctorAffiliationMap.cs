using Branef.BRPlantao.Domain.DoctorAffiliations;
using FluentNHibernate.Mapping;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.Institutions;

public class DoctorAffiliationMap : ClassMap<DoctorAffiliation>
{
    public DoctorAffiliationMap()
    {
        Schema("DoctorAffiliations");
        Id(x => x.Id).GeneratedBy.Assigned();
        Map(x => x.InstitutionId).Not.Nullable();
        Map(x => x.UserDoctorId).Not.Nullable();
        Map(x => x.InviteId).Nullable();
        Map(x => x.Active).Not.Nullable();
        Map(x => x.CreatedOn).Not.Nullable();
        Map(x => x.UpdatedOn).Not.Nullable();
        Map(x => x.DeletedOn).Nullable();
    }
}
