using Branef.BRPlantao.Domain.Institutions.Enums;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.DoctorAffiliations;

public class AffiliationInvite : IEntity<Guid>
{
    public AffiliationInvite()
    {
        CreatedOn = UpdatedOn = DateTime.UtcNow;
    }

    public AffiliationInvite(Guid institutionId, string userEmail, string? userDoctorId) : this()
    {
        Id = Guid.NewGuid();
        InstitutionId = institutionId;
        UserDoctorId = userDoctorId;
        UserEmail = userEmail;
        Status = DoctorAffiliationStatusEnum.Pending;
    }

    public Guid Id { get; protected set; }
    public Guid InstitutionId { get; protected set; }
    public string? UserDoctorId { get; protected set; }
    public string UserEmail { get; protected set; }
    public DoctorAffiliationStatusEnum Status { get; protected set; }
    public DateTime? AcceptedAt { get; protected set; }
    public DateTime? RejectedAt { get; protected set; }
    public DateTime CreatedOn { get; protected set; }
    public DateTime UpdatedOn { get; protected set; }
    public DateTime? DeletedOn { get; protected set; }

    public void Accept()
    {
        if (Status != DoctorAffiliationStatusEnum.Pending)
            throw new BusinessException("Accept", "Apenas convites pendentes podem ser aceitos");

        Status = DoctorAffiliationStatusEnum.Accepted;
        AcceptedAt = DateTime.UtcNow;
        UpdatedOn = DateTime.UtcNow;
    }

    public void Reject()
    {
        if (Status != DoctorAffiliationStatusEnum.Pending)
            throw new BusinessException("Reject", "Apenas convites pendentes podem ser recusados");

        Status = DoctorAffiliationStatusEnum.Rejected;
        RejectedAt = DateTime.UtcNow;
        UpdatedOn = DateTime.UtcNow;
    }
}