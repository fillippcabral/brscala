using Branef.BRPlantao.Domain.DutyAnnouncements.Entities;
using FluentNHibernate.Mapping;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.DutyAnnouncements;

public class DutyTargetGroupMap : ClassMap<DutyTargetGroup>
{
    public DutyTargetGroupMap()
    {
        Schema("Duties");

        Id(x => x.Id).GeneratedBy.Assigned();

        Map(x => x.DutyAnnouncementId).Not.Nullable();
        Map(x => x.GroupId).Not.Nullable();

        Map(x => x.CreatedOn).Not.Nullable();
        Map(x => x.UpdatedOn).Nullable();
        Map(x => x.DeletedOn).Nullable();
    }
}