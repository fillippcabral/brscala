using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Conecti.Cqrs.Events;

namespace Branef.BRPlantao.Domain.Institutions.Events;

[AuditLog(
description: "Instituição ativada automaticamente ao criar primeira unidade.",
entityName: EntityNameConst.INSTITUTION,
eventName: EventNameConst.UPDATE,
key: nameof(InstitutionActivatedDomainEvent),
keyFields: nameof(Institution.Id))]
public record InstitutionActivatedDomainEvent(Institution Institution) : IDomainEvent;
