using Branef.BRPlantao.Domain.DutyAnnouncements.Enums;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.DutyAnnouncements.Entities;

public class DutyApplication : IEntity<Guid>
{
    public DutyApplication() 
    {
        CreatedOn = DateTime.Now;
    }

    public DutyApplication(
        Guid dutyAnnouncementId,
        string interestedUserDoctorId,
        bool interestedDoctorHasAffiliation) : this()
    {
        Id = Guid.NewGuid();
        DutyAnnouncementId = dutyAnnouncementId;
        InterestedUserDoctorId = interestedUserDoctorId;
        AppliedOn = DateTime.UtcNow;

        SetInitialStatus(interestedDoctorHasAffiliation);
    }

    public Guid Id { get; private set; }
    public Guid DutyAnnouncementId { get; private set; }
    public DutyApplicationStatusEnum Status { get; private set; }
    public string InterestedUserDoctorId { get; private set; }
    public string? Justification { get; private set; }
    public DateTime AppliedOn { get; private init; }
    public DateTime CreatedOn { get; init; }
    public DateTime? UpdatedOn { get; private set; }
    public DateTime? DeletedOn { get; private set; }

    public void Accept()
    {
        if (Status != DutyApplicationStatusEnum.PendingInstitutionApproval)
            throw new BusinessException("DutyApplication.Accept", "Candidatura não está aguardando aceite da gestão");

        SetStatus(DutyApplicationStatusEnum.Approved);
    }

    public void Decline(string? declineReason = null)
    {
        if (Status != DutyApplicationStatusEnum.PendingInstitutionApproval)
            throw new BusinessException("DutyApplication.Decline", "Candidatura não está aguardando aceite da gestão");

        if (!string.IsNullOrWhiteSpace(declineReason))
            Justification = declineReason;

        SetStatus(DutyApplicationStatusEnum.Rejected);
    }

    public void Delete() => DeletedOn = DateTime.Now;

    public bool IsApproved() => Status == DutyApplicationStatusEnum.Approved;

    private void SetInitialStatus(bool hasAffiliation)
    {
        Status = hasAffiliation
            ? DutyApplicationStatusEnum.Approved
            : DutyApplicationStatusEnum.PendingInstitutionApproval;

        UpdatedOn = DateTime.UtcNow;
    }

    private void SetStatus(DutyApplicationStatusEnum status)
    {
        Status = status;
        UpdatedOn = DateTime.UtcNow;
    }
}