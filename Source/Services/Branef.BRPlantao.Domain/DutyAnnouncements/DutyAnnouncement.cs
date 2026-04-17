using Branef.BRPlantao.Domain.DutyAnnouncements.Entities;
using Branef.BRPlantao.Domain.DutyAnnouncements.Enums;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.DutyAnnouncements;

public class DutyAnnouncement : AggregateRoot<Guid>
{
    public DutyAnnouncement() 
    {
        Id = Guid.NewGuid();
        CreatedOn = DateTime.UtcNow;
        Applications = [];
        TargetGroups = [];
    }

    public static DutyAnnouncement CreatePublic(
        Guid institutionId,
        Guid sectorId,
        Guid dutyId,
        DateTime dutyDate,
        DateTime closesOn,
        string description,
        bool isExchange,
        string? announcerUserDoctorId = null)
    {
        return new DutyAnnouncement
        {
            InstitutionId = institutionId,
            SectorId = sectorId,
            DutyId = dutyId,
            AnnouncerUserDoctorId = announcerUserDoctorId,
            DutyExecutionDate = dutyDate,
            ClosesOn = closesOn,
            Description = description,
            IsExchange = isExchange,
            AnnouncementTargetType = DutyAnnouncementTargetTypeEnum.Public,
            Status = DutyAnnouncementStatusEnum.Open,
            IsPaused = false
        };
    }

    public static DutyAnnouncement CreateForGroups(
        Guid institutionId,
        Guid sectorId,
        Guid dutyId,
        DateTime dutyDate,
        DateTime closesOn,
        string description,
        bool isExchange,
        IEnumerable<Guid> groupIds,
        string? announcerUserDoctorId = null)
    {
        if (!groupIds.Any())
            throw new BusinessException("DutyAnnouncement.CreateForGroups", "Ao menos um grupo deve ser informado.");

        var announcement = new DutyAnnouncement
        {
            InstitutionId = institutionId,
            SectorId = sectorId,
            DutyId = dutyId,
            AnnouncerUserDoctorId = announcerUserDoctorId,
            DutyExecutionDate = dutyDate,
            ClosesOn = closesOn,
            Description = description,
            IsExchange = isExchange,
            AnnouncementTargetType = DutyAnnouncementTargetTypeEnum.Group,
            Status = DutyAnnouncementStatusEnum.Open,
            IsPaused = false,
            TargetGroups = []
        };

        foreach (var groupId in groupIds)
        {
            announcement.TargetGroups.Add(new DutyTargetGroup(announcement.Id, groupId));
        }

        return announcement;
    }

    public static DutyAnnouncement CreateForSpecificDoctor(
        Guid institutionId,
        Guid sectorId,
        Guid dutyId,
        DateTime dutyDate,
        DateTime closesOn,
        string description,
        bool isExchange,
        string targetUserDoctorId,
        string? announcerUserDoctorId = null)
    {
        if (string.IsNullOrWhiteSpace(targetUserDoctorId))
            throw new BusinessException("DutyAnnouncement.CreateForForSpecificDoctor", "Médico(a) alvo deve ser informado.");

        if (!string.IsNullOrEmpty(announcerUserDoctorId) && announcerUserDoctorId == targetUserDoctorId)
            throw new BusinessException("DutyAnnouncement.CreateForForSpecificDoctor", "O anunciante não pode ser o médico(a) alvo.");

        return new DutyAnnouncement
        {
            InstitutionId = institutionId,
            SectorId = sectorId,
            DutyId = dutyId,
            AnnouncerUserDoctorId = announcerUserDoctorId,
            DutyExecutionDate = dutyDate,
            ClosesOn = closesOn,
            Description = description,
            IsExchange = isExchange,
            AnnouncementTargetType = DutyAnnouncementTargetTypeEnum.SpecificDoctor,
            TargetUserDoctorId = targetUserDoctorId,
            TargetDoctorStatus = TargetDoctorStatusEnum.Pending,
            Status = DutyAnnouncementStatusEnum.PendingUserToAccept,
            IsPaused = false
        };
    }

    public Guid InstitutionId { get; private set; }
    public Guid SectorId { get; private set; }
    public Guid DutyId { get; private set; }
    public DutyAnnouncementStatusEnum Status { get; private set; }
    public DutyAnnouncementTargetTypeEnum AnnouncementTargetType { get; private set; }
    public bool IsExchange { get; private set; }
    public DateTime DutyExecutionDate { get; init; }
    public DateTime ClosesOn { get; private set; }
    public bool IsPaused { get; private set; } = false;
    public string Description { get; private set; }
    public string? AnnouncerUserDoctorId { get; private set; }

    public string? TargetUserDoctorId { get; private set; }
    public TargetDoctorStatusEnum? TargetDoctorStatus { get; private set; }

    public ICollection<DutyTargetGroup> TargetGroups { get; private set; } = [];
    public ICollection<DutyApplication> Applications { get; private set; } = [];

    public DateTime CreatedOn { get; init; }
    public DateTime? UpdatedOn { get; private set; }
    public DateTime? DeletedOn { get; private set; }

    public bool IsFinished => Status == DutyAnnouncementStatusEnum.Closed;

    public void Close()
    {
        if (Status == DutyAnnouncementStatusEnum.Closed)
            return; 

        Status = DutyAnnouncementStatusEnum.Closed;
        UpdatedOn = DateTime.UtcNow;
    }

    public void Pause()
    {
        if (IsPaused)
            return;

        IsPaused = true;
        UpdatedOn = DateTime.UtcNow;
    }

    public void Resume()
    {
        if (!IsPaused)
            return; 

        if (DateTime.UtcNow > ClosesOn)
            throw new BusinessException("DutyAnnouncement.Resume", "Não é possível retomar anúncio após data de fechamento");

        IsPaused = false;
        UpdatedOn = DateTime.UtcNow;
    }

    public void AddApplication(DutyApplication dutyApplication)
    {
        Applications.Add(dutyApplication);

        if (!dutyApplication.IsApproved())
            SetPendingApproval();
    }

    public void SetPendingApproval()
    {
        Status = DutyAnnouncementStatusEnum.PendingApproval;
        UpdatedOn = DateTime.UtcNow;
    }
    
    public void RejectInterestedDoctor()
    {
        Status = DutyAnnouncementStatusEnum.Open;
        UpdatedOn = DateTime.UtcNow;
    }

    #region[Ações do Médico Alvo (anúncio direto)]
    public void AcceptTargetDoctor()
    {
        EnsureIsForSpecificDoctor();
        EnsureIsOpen();

        if (TargetDoctorStatus != TargetDoctorStatusEnum.Pending)
            throw new BusinessException("DutyAnnouncement.AcceptTargetDoctor", "Resposta já foi registrada");

        TargetDoctorStatus = TargetDoctorStatusEnum.Accepted;
        Status = DutyAnnouncementStatusEnum.Closed;
        UpdatedOn = DateTime.UtcNow;
    }

    public void RejectTargetDoctor(string? rejectionReason = null)
    {
        EnsureIsForSpecificDoctor();
        EnsureIsOpen();

        if (TargetDoctorStatus != TargetDoctorStatusEnum.Pending)
            throw new BusinessException("DutyAnnouncement.RejectTargetDoctor", "Resposta já foi registrada");

        TargetDoctorStatus = TargetDoctorStatusEnum.Rejected;
        Status = DutyAnnouncementStatusEnum.Closed;
        UpdatedOn = DateTime.UtcNow;
    }

    #endregion

    public void Delete() => DeletedOn = DateTime.UtcNow;

    public void EnsureAnnouncementHasNoApplications()
    {
        if (Applications is null || !Applications.Any())
            return;

        var application = Applications
            .FirstOrDefault(a => !DeletedOn.HasValue && (
                a.Status == DutyApplicationStatusEnum.Approved ||
                a.Status == DutyApplicationStatusEnum.PendingInstitutionApproval));

        if (application is not null)
        {
            var message = application.Status == DutyApplicationStatusEnum.Approved
                ? "Anúncio possui uma candidatura aprovada."
                : "Anúncio possui uma candidatura pendente de aprovação.";

            throw new BusinessException("DutyAnnouncement.EnsureAnnouncementHasNoApplications", message);
        }
    }

    public void EnsureAnnouncementHasPendingApplication()
    {
        if (Applications is null || !Applications.Any())
            throw new BusinessException("DutyAnnouncement.EnsureAnnouncementHasPendingApplication", "Anúncio não possui nenhuma candidatura.");

        var application = Applications
            .FirstOrDefault(a => !DeletedOn.HasValue && a.Status == DutyApplicationStatusEnum.Approved);

        if (application is not null)
            throw new BusinessException("DutyAnnouncement.EnsureAnnouncementHasPendingApplication", "Anúncio não possui candidatura pendente.");
    }

    public void EnsureIsForPublic()
    {
        if (AnnouncementTargetType != DutyAnnouncementTargetTypeEnum.Public)
            throw new BusinessException("DutyAnnouncement.EnsureIsForPublic", "Esta operação é válida apenas para anúncios públicos");
    }

    public void EnsureIsForSpecificDoctor()
    {
        if (AnnouncementTargetType != DutyAnnouncementTargetTypeEnum.SpecificDoctor)
            throw new BusinessException("DutyAnnouncement.EnsureIsForSpecificDoctor", "Esta operação é válida apenas para anúncios direcionados a médico específico");
    }

    public void EnsureIsOpen()
    {
        if (Status != DutyAnnouncementStatusEnum.Open)
            throw new BusinessException("DutyAnnouncement.EnsureIsOpen", $"Operação não permitida. Anúncio está com status '{Status.GetDescription()}'");
    }

    public void EnsureIsPendingApproval()
    {
        if (Status != DutyAnnouncementStatusEnum.PendingApproval)
            throw new BusinessException("DutyAnnouncement.EnsureIsPendingApproval", $"Operação não permitida. Anúncio está com status '{Status.GetDescription()}'");
    }
}