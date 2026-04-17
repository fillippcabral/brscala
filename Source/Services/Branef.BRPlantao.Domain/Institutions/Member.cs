using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.Institutions;

public class Member : IEntity<Guid>
{
    public Member()
    {
        CreatedOn = UpdatedOn = DateTime.UtcNow;
    }

    public Member(Guid institutionId, string userInstitutionId, bool isResponsible, Guid? parentInstitutionId = null) : this()
    {
        Id = Guid.NewGuid();
        InstitutionId = institutionId;
        UserInstitutionId = userInstitutionId;
        ParentInstitutionId = parentInstitutionId;
        IsResponsible = isResponsible;
        Active = true;
    }

    public Guid Id { get; protected set; }
    public Guid InstitutionId { get; protected set; }
    public Guid? ParentInstitutionId { get; protected set; }
    public string UserInstitutionId { get; protected set; }
    public bool IsResponsible { get; protected set; }
    public bool Active { get; protected set; }
    public DateTime CreatedOn { get; protected set; }
    public DateTime UpdatedOn { get; protected set; }
    public DateTime? DeletedOn { get; protected set; }

    public void Update() => UpdatedOn = DateTime.UtcNow;

    public void Remove()
    {
        DeletedOn = DateTime.UtcNow;
        UpdatedOn = DateTime.UtcNow;
    }
}