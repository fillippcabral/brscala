using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.DoctorAffiliations;

public class DoctorAffiliation : AggregateRoot<Guid>
{
    public DoctorAffiliation()
    {
        CreatedOn = UpdatedOn = DateTime.UtcNow;
    }

    public DoctorAffiliation(Guid institutionId, string userDoctorId, Guid? inviteId) : this()
    {
        Id = Guid.NewGuid();
        InstitutionId = institutionId;
        UserDoctorId = userDoctorId;
        InviteId = inviteId;
        Active = true;
    }

    public Guid InstitutionId { get; protected set; }
    public string UserDoctorId { get; protected set; }
    public Guid? InviteId { get; protected set; }
    public bool Active { get; protected set; }
    public DateTime CreatedOn { get; protected set; }
    public DateTime UpdatedOn { get; protected set; }
    public DateTime? DeletedOn { get; protected set; }

    public void UpdateActiveStatus(bool active) => Active = active;
    public void Remove() => DeletedOn = DateTime.UtcNow;
}