using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Conecti.Cqrs.Events;

namespace Branef.BRPlantao.Domain.DutyRecurrences.Events;

[AuditLog(
description: "Recorrência do plantão cancelada.",
entityName: EntityNameConst.DUTY_RECURRENCE,
eventName: EventNameConst.UPDATE,
key: nameof(DutyRecurrenceCanceledEvent),
keyFields: nameof(Id))]
public record DutyRecurrenceCanceledEvent(Guid Id, Guid SectorId) : IDomainEvent;
