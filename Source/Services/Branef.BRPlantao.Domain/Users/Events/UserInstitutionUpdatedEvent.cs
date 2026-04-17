using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Conecti.Cqrs.Events;

namespace Branef.BRPlantao.Domain.Users.Events;

[AuditLog(
description: "Usuário da instituição atualizado.",
entityName: EntityNameConst.USER_INSTITUION,
eventName: EventNameConst.UPDATE,
key: nameof(UserInstitutionUpdatedEvent),
keyFields: nameof(Id))]
public record UserInstitutionUpdatedEvent : IDomainEvent
{
    public string Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public bool Active { get; set; }
    public string? OldEntityJson { get; set; }
}