using Branef.BRPlantao.Domain.DoctorAffiliations;
using Branef.BRPlantao.Domain.Institutions.Enums;
using FluentNHibernate.Mapping;
using NHibernate.Type;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.Institutions;

public class AffiliationInviteMap : ClassMap<AffiliationInvite>
{
    public AffiliationInviteMap()
    {
        Schema("DoctorAffiliations");
        Id(x => x.Id).GeneratedBy.Assigned();
        Map(x => x.InstitutionId).Not.Nullable();
        Map(x => x.UserDoctorId).Nullable();
        Map(x => x.UserEmail).Not.Nullable();

        Map(x => x.Status)
            .CustomType<EnumStringType<DoctorAffiliationStatusEnum>>()
            .Length(50)
            .Not.Nullable();

        Map(x => x.AcceptedAt).Nullable();
        Map(x => x.RejectedAt).Nullable();
        Map(x => x.CreatedOn).Not.Nullable();
        Map(x => x.UpdatedOn).Not.Nullable();
        Map(x => x.DeletedOn).Nullable();
    }
}
