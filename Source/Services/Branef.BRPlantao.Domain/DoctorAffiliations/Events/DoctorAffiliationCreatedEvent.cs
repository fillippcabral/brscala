using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Conecti.Cqrs.Events;

namespace Branef.BRPlantao.Domain.DoctorAffiliations.Events;

[AuditLog(
description: "Afiliação de profissional adicionada na instituição.",
entityName: EntityNameConst.DOCTOR_AFFILIATION,
eventName: EventNameConst.CREATE,
key: nameof(DoctorAffiliationCreatedEvent),
keyFields: nameof(Id))]
public record DoctorAffiliationCreatedEvent : IDomainEvent
{
    public DoctorAffiliationCreatedEvent(Guid institutionId, string userDoctorId, Guid? inviteId)
    {
        InstitutionId = institutionId;
        UserDoctorId = userDoctorId;
        InviteId = inviteId;
    }

    public Guid InstitutionId { get; set; }
    public string UserDoctorId { get; set; }
    public Guid? InviteId { get; set; }
    public Guid? Id { get; set; }
}