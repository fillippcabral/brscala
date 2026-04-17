using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.DutyAnnouncements.Entities;

public class DutyTargetGroup : IEntity<Guid>
{
    public DutyTargetGroup()
    {
        CreatedOn = DateTime.UtcNow;
    }

    public DutyTargetGroup(Guid dutyAnnouncementId, Guid groupId) : this()
    {
        Id = Guid.NewGuid();
        DutyAnnouncementId = dutyAnnouncementId;
        GroupId = groupId;
    }

    public Guid Id { get; init; }
    public Guid DutyAnnouncementId { get; init; }
    public Guid GroupId { get; init; }
    public DateTime CreatedOn { get; init; }
    public DateTime? UpdatedOn { get; private set; }
    public DateTime? DeletedOn { get; private set; }

    public void Remove() => DeletedOn = DateTime.UtcNow;
}