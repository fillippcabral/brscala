using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Conecti.Cqrs.Events;

namespace Branef.BRPlantao.Domain.DutyRecurrences.Events;

[AuditLog(
description: "Recorrência do plantão criada.",
entityName: EntityNameConst.DUTY_RECURRENCE,
eventName: EventNameConst.CREATE,
key: nameof(DutyRecurrenceCreatedEvent),
keyFields: nameof(Id))]
public record DutyRecurrenceCreatedEvent(Guid Id, Guid SectorId) : IDomainEvent;
