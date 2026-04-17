using Branef.BRPlantao.Domain.DutyAnnouncements;
using Branef.BRPlantao.Domain.DutyAnnouncements.Entities;
using Branef.BRPlantao.Domain.DutyAnnouncements.Enums;
using Conecti.Common.Exceptions;
using FluentAssertions;

namespace Branef.BRPlantao.Domain.Tests.DutyAnnouncements;

public class DutyAnnouncementTests
{
    private readonly Guid _institutionId = Guid.NewGuid();
    private readonly Guid _sectorId = Guid.NewGuid();
    private readonly Guid _dutyId = Guid.NewGuid();
    private readonly DateTime _dutyDate = DateTime.UtcNow.AddDays(7);
    private readonly DateTime _closesOn = DateTime.UtcNow.AddDays(5);
    private readonly string _description = "Plantão disponível para troca";

    #region CreatePublic Tests

    [Fact]
    public void CreatePublic_WithValidParameters_ShouldCreatePublicAnnouncement()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId,
            _sectorId,
            _dutyId,
            _dutyDate,
            _closesOn,
            _description,
            isExchange: false);

        announcement.Id.Should().NotBeEmpty();
        announcement.InstitutionId.Should().Be(_institutionId);
        announcement.SectorId.Should().Be(_sectorId);
        announcement.DutyId.Should().Be(_dutyId);
        announcement.DutyExecutionDate.Should().Be(_dutyDate);
        announcement.ClosesOn.Should().Be(_closesOn);
        announcement.Description.Should().Be(_description);
        announcement.IsExchange.Should().BeFalse();
        announcement.AnnouncementTargetType.Should().Be(DutyAnnouncementTargetTypeEnum.Public);
        announcement.Status.Should().Be(DutyAnnouncementStatusEnum.Open);
        announcement.IsPaused.Should().BeFalse();
        announcement.AnnouncerUserDoctorId.Should().BeNull();
        announcement.TargetUserDoctorId.Should().BeNull();
        announcement.TargetDoctorStatus.Should().BeNull();
        announcement.CreatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        announcement.UpdatedOn.Should().BeNull();
        announcement.DeletedOn.Should().BeNull();
    }

    [Fact]
    public void CreatePublic_WithExchange_ShouldCreateExchangeAnnouncement()
    {
        var announcerDoctorId = "doctor-123";

        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId,
            _sectorId,
            _dutyId,
            _dutyDate,
            _closesOn,
            _description,
            isExchange: true,
            announcerUserDoctorId: announcerDoctorId);

        announcement.IsExchange.Should().BeTrue();
        announcement.AnnouncerUserDoctorId.Should().Be(announcerDoctorId);
    }

    #endregion

    #region CreateForGroups Tests

    [Fact]
    public void CreateForGroups_WithValidParameters_ShouldCreateGroupAnnouncement()
    {
        var groupIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() };

        var announcement = DutyAnnouncement.CreateForGroups(
            _institutionId,
            _sectorId,
            _dutyId,
            _dutyDate,
            _closesOn,
            _description,
            isExchange: false,
            groupIds: groupIds);

        announcement.Id.Should().NotBeEmpty();
        announcement.AnnouncementTargetType.Should().Be(DutyAnnouncementTargetTypeEnum.Group);
        announcement.Status.Should().Be(DutyAnnouncementStatusEnum.Open);
        announcement.IsPaused.Should().BeFalse();
        announcement.TargetGroups.Should().HaveCount(2);
        announcement.TargetGroups.Should().AllSatisfy(g => g.DutyAnnouncementId.Should().Be(announcement.Id));
    }

    [Fact]
    public void CreateForGroups_WithEmptyGroupIds_ShouldThrowBusinessException()
    {
        var act = () => DutyAnnouncement.CreateForGroups(
            _institutionId,
            _sectorId,
            _dutyId,
            _dutyDate,
            _closesOn,
            _description,
            isExchange: false,
            groupIds: Enumerable.Empty<Guid>());

        act.Should().Throw<BusinessException>()
            .WithMessage("Ao menos um grupo deve ser informado.");
    }

    #endregion

    #region CreateForSpecificDoctor Tests

    [Fact]
    public void CreateForSpecificDoctor_WithValidParameters_ShouldCreateSpecificDoctorAnnouncement()
    {
        var targetDoctorId = "target-doctor-123";

        var announcement = DutyAnnouncement.CreateForSpecificDoctor(
            _institutionId,
            _sectorId,
            _dutyId,
            _dutyDate,
            _closesOn,
            _description,
            isExchange: false,
            targetUserDoctorId: targetDoctorId);

        announcement.Id.Should().NotBeEmpty();
        announcement.AnnouncementTargetType.Should().Be(DutyAnnouncementTargetTypeEnum.SpecificDoctor);
        announcement.Status.Should().Be(DutyAnnouncementStatusEnum.PendingUserToAccept);
        announcement.TargetUserDoctorId.Should().Be(targetDoctorId);
        announcement.TargetDoctorStatus.Should().Be(TargetDoctorStatusEnum.Pending);
        announcement.IsPaused.Should().BeFalse();
    }

    [Fact]
    public void CreateForSpecificDoctor_WithExchange_ShouldSetAnnouncerDoctor()
    {
        var targetDoctorId = "target-doctor-123";
        var announcerDoctorId = "announcer-doctor-456";

        var announcement = DutyAnnouncement.CreateForSpecificDoctor(
            _institutionId,
            _sectorId,
            _dutyId,
            _dutyDate,
            _closesOn,
            _description,
            isExchange: true,
            targetUserDoctorId: targetDoctorId,
            announcerUserDoctorId: announcerDoctorId);

        announcement.IsExchange.Should().BeTrue();
        announcement.AnnouncerUserDoctorId.Should().Be(announcerDoctorId);
        announcement.TargetUserDoctorId.Should().Be(targetDoctorId);
    }

    [Fact]
    public void CreateForSpecificDoctor_WithNullTargetDoctor_ShouldThrowBusinessException()
    {
        var act = () => DutyAnnouncement.CreateForSpecificDoctor(
            _institutionId,
            _sectorId,
            _dutyId,
            _dutyDate,
            _closesOn,
            _description,
            isExchange: false,
            targetUserDoctorId: null!);

        act.Should().Throw<BusinessException>()
            .WithMessage("Médico(a) alvo deve ser informado.");
    }

    [Fact]
    public void CreateForSpecificDoctor_WithEmptyTargetDoctor_ShouldThrowBusinessException()
    {
        var act = () => DutyAnnouncement.CreateForSpecificDoctor(
            _institutionId,
            _sectorId,
            _dutyId,
            _dutyDate,
            _closesOn,
            _description,
            isExchange: false,
            targetUserDoctorId: "   ");

        act.Should().Throw<BusinessException>()
            .WithMessage("Médico(a) alvo deve ser informado.");
    }

    [Fact]
    public void CreateForSpecificDoctor_WithSameAnnouncerAndTarget_ShouldThrowBusinessException()
    {
        var doctorId = "doctor-123";

        var act = () => DutyAnnouncement.CreateForSpecificDoctor(
            _institutionId,
            _sectorId,
            _dutyId,
            _dutyDate,
            _closesOn,
            _description,
            isExchange: true,
            targetUserDoctorId: doctorId,
            announcerUserDoctorId: doctorId);

        act.Should().Throw<BusinessException>()
            .WithMessage("O anunciante não pode ser o médico(a) alvo.");
    }

    #endregion

    #region Close Tests

    [Fact]
    public void Close_WhenOpen_ShouldCloseAnnouncement()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);

        announcement.Close();

        announcement.Status.Should().Be(DutyAnnouncementStatusEnum.Closed);
        announcement.UpdatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Close_WhenAlreadyClosed_ShouldNotChangeStatus()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);
        announcement.Close();
        var firstUpdateTime = announcement.UpdatedOn;

        announcement.Close();

        announcement.Status.Should().Be(DutyAnnouncementStatusEnum.Closed);
        announcement.UpdatedOn.Should().Be(firstUpdateTime);
    }

    [Fact]
    public void Close_WhenPendingUserToAccept_ShouldThrowBusinessException()
    {
        var announcement = DutyAnnouncement.CreateForSpecificDoctor(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false, "doctor-123");

        var act = () => announcement.Close();

        act.Should().Throw<BusinessException>()
            .WithMessage("Não é possível fechar anúncio com status 'PendingUserToAccept'");
    }

    #endregion

    #region Pause Tests

    [Fact]
    public void Pause_WhenNotPaused_ShouldPauseAnnouncement()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);

        announcement.Pause();

        announcement.IsPaused.Should().BeTrue();
        announcement.UpdatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Pause_WhenAlreadyPaused_ShouldNotChangeState()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);
        announcement.Pause();
        var firstUpdateTime = announcement.UpdatedOn;

        announcement.Pause();

        announcement.IsPaused.Should().BeTrue();
        announcement.UpdatedOn.Should().Be(firstUpdateTime);
    }

    #endregion

    #region Resume Tests

    [Fact]
    public void Resume_WhenPausedAndBeforeClosingDate_ShouldResumeAnnouncement()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);
        announcement.Pause();

        announcement.Resume();

        announcement.IsPaused.Should().BeFalse();
        announcement.UpdatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Resume_WhenNotPaused_ShouldNotChangeState()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);

        announcement.Resume();

        announcement.IsPaused.Should().BeFalse();
        announcement.UpdatedOn.Should().BeNull();
    }

    [Fact]
    public void Resume_WhenPausedAndAfterClosingDate_ShouldThrowBusinessException()
    {
        var pastClosesOn = DateTime.UtcNow.AddDays(-1);
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, pastClosesOn, _description, false);
        announcement.Pause();

        var act = () => announcement.Resume();

        act.Should().Throw<BusinessException>()
            .WithMessage("Não é possível retomar anúncio após data de fechamento");
    }

    #endregion

    #region Delete Tests

    [Fact]
    public void Delete_ShouldSetDeletedOn()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);

        announcement.Delete();

        announcement.DeletedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    #endregion

    #region AcceptTargetDoctor Tests

    [Fact]
    public void AcceptTargetDoctor_WhenNotSpecificDoctor_ShouldThrowBusinessException()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);

        var act = () => announcement.AcceptTargetDoctor();

        act.Should().Throw<BusinessException>()
            .WithMessage("Esta operação é válida apenas para anúncios direcionados a médico específico");
    }

    #endregion

    #region RejectTargetDoctor Tests

    [Fact]
    public void RejectTargetDoctor_WhenPendingUserToAccept_ShouldThrowBusinessExceptionBecauseNotOpen()
    {
        var announcement = DutyAnnouncement.CreateForSpecificDoctor(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false, "doctor-123");

        var act = () => announcement.RejectTargetDoctor();

        act.Should().Throw<BusinessException>()
            .WithMessage("Operação não permitida. Anúncio está com status 'Aguardando profissional aceitar'");
    }

    [Fact]
    public void RejectTargetDoctor_WhenNotSpecificDoctor_ShouldThrowBusinessException()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);

        var act = () => announcement.RejectTargetDoctor();

        act.Should().Throw<BusinessException>()
            .WithMessage("Esta operação é válida apenas para anúncios direcionados a médico específico");
    }

    #endregion

    #region EnsureIsForSpecificDoctor Tests

    [Fact]
    public void EnsureIsForSpecificDoctor_WhenSpecificDoctor_ShouldNotThrow()
    {
        var announcement = DutyAnnouncement.CreateForSpecificDoctor(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false, "doctor-123");

        var act = () => announcement.EnsureIsForSpecificDoctor();

        act.Should().NotThrow();
    }

    [Fact]
    public void EnsureIsForSpecificDoctor_WhenPublic_ShouldThrowBusinessException()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);

        var act = () => announcement.EnsureIsForSpecificDoctor();

        act.Should().Throw<BusinessException>()
            .WithMessage("Esta operação é válida apenas para anúncios direcionados a médico específico");
    }

    [Fact]
    public void EnsureIsForSpecificDoctor_WhenGroup_ShouldThrowBusinessException()
    {
        var announcement = DutyAnnouncement.CreateForGroups(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false, new[] { Guid.NewGuid() });

        var act = () => announcement.EnsureIsForSpecificDoctor();

        act.Should().Throw<BusinessException>()
            .WithMessage("Esta operação é válida apenas para anúncios direcionados a médico específico");
    }

    #endregion

    #region EnsureIsOpen Tests

    [Fact]
    public void EnsureIsOpen_WhenOpen_ShouldNotThrow()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);

        var act = () => announcement.EnsureIsOpen();

        act.Should().NotThrow();
    }

    #endregion

    #region AcceptInterestedDoctor Tests

    #endregion

    #region RejectInterestedDoctor Tests

    [Fact]
    public void RejectInterestedDoctor_WhenPublicAndPendingApproval_ShouldReopen()
    {
        var announcement = CreatePublicPendingApprovalAnnouncement();

        announcement.RejectInterestedDoctor();

        announcement.Status.Should().Be(DutyAnnouncementStatusEnum.Open);
        announcement.UpdatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    #endregion

    #region EnsureIsPendingApproval Tests

    [Fact]
    public void EnsureIsPendingApproval_WhenPendingApproval_ShouldNotThrow()
    {
        var announcement = CreatePublicPendingApprovalAnnouncement();

        var act = () => announcement.EnsureIsPendingApproval();

        act.Should().NotThrow();
    }

    [Fact]
    public void EnsureIsPendingApproval_WhenOpen_ShouldThrowBusinessException()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);

        var act = () => announcement.EnsureIsPendingApproval();

        act.Should().Throw<BusinessException>();
    }

    [Fact]
    public void EnsureIsPendingApproval_WhenClosed_ShouldThrowBusinessException()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);
        announcement.Close();

        var act = () => announcement.EnsureIsPendingApproval();

        act.Should().Throw<BusinessException>();
    }

    #endregion

    #region EnsureIsForPublic Tests

    [Fact]
    public void EnsureIsForPublic_WhenPublic_ShouldNotThrow()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);

        var act = () => announcement.EnsureIsForPublic();

        act.Should().NotThrow();
    }

    [Fact]
    public void EnsureIsForPublic_WhenSpecificDoctor_ShouldThrowBusinessException()
    {
        var announcement = DutyAnnouncement.CreateForSpecificDoctor(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false, "doctor-123");

        var act = () => announcement.EnsureIsForPublic();

        act.Should().Throw<BusinessException>()
            .WithMessage("Esta operação é válida apenas para anúncios públicos");
    }

    [Fact]
    public void EnsureIsForPublic_WhenGroup_ShouldThrowBusinessException()
    {
        var announcement = DutyAnnouncement.CreateForGroups(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false, new[] { Guid.NewGuid() });

        var act = () => announcement.EnsureIsForPublic();

        act.Should().Throw<BusinessException>()
            .WithMessage("Esta operação é válida apenas para anúncios públicos");
    }

    #endregion

    #region AddApplication Tests

    [Fact]
    public void AddApplication_ShouldAddApplicationToCollection()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);
        var application = new DutyApplication(announcement.Id, "doctor-123", false);

        announcement.AddApplication(application);

        announcement.Applications.Should().HaveCount(1);
        announcement.Applications.Should().Contain(application);
    }

    [Fact]
    public void AddApplication_ShouldAllowMultipleApplications()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);
        var application1 = new DutyApplication(announcement.Id, "doctor-123", false);
        var application2 = new DutyApplication(announcement.Id, "doctor-456", false);

        announcement.AddApplication(application1);
        announcement.AddApplication(application2);

        announcement.Applications.Should().HaveCount(2);
    }

    #endregion

    #region EnsureAnnouncementHasNoApplications Tests

    [Fact]
    public void EnsureAnnouncementHasNoApplications_WhenNoApplications_ShouldNotThrow()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);

        var act = () => announcement.EnsureAnnouncementHasNoApplications();

        act.Should().NotThrow();
    }

    [Fact]
    public void EnsureAnnouncementHasNoApplications_WhenApplicationsIsNull_ShouldNotThrow()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);

        var applicationsProperty = typeof(DutyAnnouncement).GetProperty(nameof(DutyAnnouncement.Applications));
        applicationsProperty!.SetValue(announcement, null);

        var act = () => announcement.EnsureAnnouncementHasNoApplications();

        act.Should().NotThrow();
    }

    [Fact]
    public void EnsureAnnouncementHasNoApplications_WhenHasApprovedApplication_ShouldThrowBusinessException()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);
        var application = new DutyApplication(announcement.Id, "doctor-123", true);
        announcement.AddApplication(application);

        var act = () => announcement.EnsureAnnouncementHasNoApplications();

        act.Should().Throw<BusinessException>()
            .WithMessage("Anúncio possui uma candidatura aprovada.");
    }

    [Fact]
    public void EnsureAnnouncementHasNoApplications_WhenHasPendingApplication_ShouldThrowBusinessException()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);
        var application = new DutyApplication(announcement.Id, "doctor-123", false);
        announcement.AddApplication(application);

        var act = () => announcement.EnsureAnnouncementHasNoApplications();

        act.Should().Throw<BusinessException>()
            .WithMessage("Anúncio possui uma candidatura pendente de aprovação.");
    }

    [Fact]
    public void EnsureAnnouncementHasNoApplications_WhenHasRejectedApplication_ShouldNotThrow()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);
        var application = new DutyApplication(announcement.Id, "doctor-123", false);
        application.Decline();
        announcement.AddApplication(application);

        var act = () => announcement.EnsureAnnouncementHasNoApplications();

        act.Should().NotThrow();
    }

    #endregion

    #region EnsureAnnouncementHasPendingApplication Tests

    [Fact]
    public void EnsureAnnouncementHasPendingApplication_WhenNoApplications_ShouldThrowBusinessException()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);

        var act = () => announcement.EnsureAnnouncementHasPendingApplication();

        act.Should().Throw<BusinessException>()
            .WithMessage("Anúncio não possui nenhuma candidatura.");
    }

    [Fact]
    public void EnsureAnnouncementHasPendingApplication_WhenApplicationsIsNull_ShouldThrowBusinessException()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);

        var applicationsProperty = typeof(DutyAnnouncement).GetProperty(nameof(DutyAnnouncement.Applications));
        applicationsProperty!.SetValue(announcement, null);

        var act = () => announcement.EnsureAnnouncementHasPendingApplication();

        act.Should().Throw<BusinessException>()
            .WithMessage("Anúncio não possui nenhuma candidatura.");
    }

    [Fact]
    public void EnsureAnnouncementHasPendingApplication_WhenHasApprovedApplication_ShouldThrowBusinessException()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);
        var application = new DutyApplication(announcement.Id, "doctor-123", true);
        announcement.AddApplication(application);

        var act = () => announcement.EnsureAnnouncementHasPendingApplication();

        act.Should().Throw<BusinessException>()
            .WithMessage("Anúncio não possui candidatura pendente.");
    }

    [Fact]
    public void EnsureAnnouncementHasPendingApplication_WhenHasPendingApplication_ShouldNotThrow()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);
        var application = new DutyApplication(announcement.Id, "doctor-123", false);
        announcement.AddApplication(application);

        var act = () => announcement.EnsureAnnouncementHasPendingApplication();

        act.Should().NotThrow();
    }

    #endregion

    #region AcceptTargetDoctor Valid Scenario Tests


    [Fact]
    public void AcceptTargetDoctor_WhenAlreadyAccepted_ShouldThrowBusinessException()
    {
        var announcement = CreateSpecificDoctorOpenAnnouncement();
        announcement.AcceptTargetDoctor();

        var act = () => announcement.AcceptTargetDoctor();

        act.Should().Throw<BusinessException>()
            .WithMessage("Operação não permitida. Anúncio está com status 'Profissional Alocado'");
    }

    [Fact]
    public void AcceptTargetDoctor_WhenAlreadyRejected_ShouldThrowBusinessException()
    {
        var announcement = CreateSpecificDoctorOpenAnnouncement();
        announcement.RejectTargetDoctor();

        var act = () => announcement.AcceptTargetDoctor();

        act.Should().Throw<BusinessException>();
    }

    #endregion

    #region RejectTargetDoctor Valid Scenario Tests

    [Fact]
    public void RejectTargetDoctor_WhenValidScenario_ShouldClose()
    {
        var announcement = CreateSpecificDoctorOpenAnnouncement();

        announcement.RejectTargetDoctor();

        announcement.Status.Should().Be(DutyAnnouncementStatusEnum.Closed);
        announcement.TargetDoctorStatus.Should().Be(TargetDoctorStatusEnum.Rejected);
        announcement.UpdatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void RejectTargetDoctor_WhenAlreadyRejected_ShouldThrowBusinessException()
    {
        var announcement = CreateSpecificDoctorOpenAnnouncement();
        announcement.RejectTargetDoctor();

        var act = () => announcement.RejectTargetDoctor();

        act.Should().Throw<BusinessException>()
            .WithMessage("Operação não permitida. Anúncio está com status 'Encerrado'");
    }

    [Fact]
    public void RejectTargetDoctor_WhenAlreadyAccepted_ShouldThrowBusinessException()
    {
        var announcement = CreateSpecificDoctorOpenAnnouncement();
        announcement.AcceptTargetDoctor();

        var act = () => announcement.RejectTargetDoctor();

        act.Should().Throw<BusinessException>();
    }

    #endregion

    #region EnsureIsOpen Additional Tests

    [Fact]
    public void EnsureIsOpen_WhenClosed_ShouldThrowBusinessException()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);
        announcement.Close();

        var act = () => announcement.EnsureIsOpen();

        act.Should().Throw<BusinessException>();
    }

    [Fact]
    public void EnsureIsOpen_WhenAllocated_ShouldThrowBusinessException()
    {
        var announcement = CreateSpecificDoctorOpenAnnouncement();
        announcement.AcceptTargetDoctor();

        var act = () => announcement.EnsureIsOpen();

        act.Should().Throw<BusinessException>();
    }

    #endregion

    #region Helpers

    private DutyAnnouncement CreatePublicPendingApprovalAnnouncement()
    {
        var announcement = DutyAnnouncement.CreatePublic(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false);

        var statusProperty = typeof(DutyAnnouncement).GetProperty(nameof(DutyAnnouncement.Status));
        statusProperty!.SetValue(announcement, DutyAnnouncementStatusEnum.PendingApproval);

        return announcement;
    }

    private DutyAnnouncement CreateSpecificDoctorOpenAnnouncement()
    {
        var announcement = DutyAnnouncement.CreateForSpecificDoctor(
            _institutionId, _sectorId, _dutyId, _dutyDate, _closesOn, _description, false, "target-doctor-123");

        var statusProperty = typeof(DutyAnnouncement).GetProperty(nameof(DutyAnnouncement.Status));
        statusProperty!.SetValue(announcement, DutyAnnouncementStatusEnum.Open);

        return announcement;
    }

    #endregion
}
