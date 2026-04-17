using Branef.BRPlantao.Domain.DutyAnnouncements.Entities;
using Branef.BRPlantao.Domain.DutyAnnouncements.Enums;
using FluentNHibernate.Mapping;
using NHibernate.Type;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.DutyAnnouncements;

public class DutyApplicationMap : ClassMap<DutyApplication>
{
    public DutyApplicationMap()
    {
        Schema("Duties");

        Id(x => x.Id).GeneratedBy.Assigned();

        Map(x => x.DutyAnnouncementId).Not.Nullable();

        Map(x => x.Status)
           .CustomType<EnumStringType<DutyApplicationStatusEnum>>()
           .Length(100)
           .Not.Nullable();

        Map(x => x.InterestedUserDoctorId).Not.Nullable();
        Map(x => x.Justification).Nullable();
        Map(x => x.AppliedOn).Not.Nullable();

        Map(x => x.CreatedOn).Not.Nullable();
        Map(x => x.UpdatedOn).Nullable();
        Map(x => x.DeletedOn).Nullable();
    }
}