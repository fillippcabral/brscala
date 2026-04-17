using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Conecti.Cqrs.Events;
using DocumentFormat.OpenXml.Office2010.Excel;

namespace Branef.BRPlantao.Domain.DutyRecurrences.Events;

[AuditLog(
description: "Recorrência do plantão atualizada.",
entityName: EntityNameConst.DUTY_RECURRENCE,
eventName: EventNameConst.UPDATE,
key: nameof(DutyRecurrenceUpdatedEvent),
keyFields: nameof(Id))]
public record DutyRecurrenceUpdatedEvent(Guid Id, Guid SectorId) : IDomainEvent;
