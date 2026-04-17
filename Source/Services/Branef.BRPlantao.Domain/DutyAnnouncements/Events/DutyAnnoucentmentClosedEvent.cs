using Branef.BRPlantao.Domain.DutyRecurrences.Events;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Conecti.Cqrs.Events;

namespace Branef.BRPlantao.Domain.DutyAnnouncements.Events;

[AuditLog(
description: "Anúncio do plantão encerrado.",
entityName: EntityNameConst.DUTY_ANNOUNCEMENT,
eventName: EventNameConst.DELETE,
key: nameof(DutyRecurrenceCreatedEvent),
keyFields: nameof(Id))]
public class DutyAnnoucentmentClosedEvent : IDomainEvent
{
    public DutyAnnoucentmentClosedEvent(Guid dutyId)
    {
        DutyId = dutyId;
    }

    public Guid? Id { get; set; }
    public Guid DutyId { get; set; }
}
