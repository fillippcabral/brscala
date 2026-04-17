using Branef.BRPlantao.Domain.DutyAnnouncements.Entities;
using Branef.BRPlantao.Domain.DutyAnnouncements.Enums;
using Conecti.Common.Exceptions;
using FluentAssertions;

namespace Branef.BRPlantao.Domain.Tests.DutyAnnouncements;

public class DutyApplicationTests
{
    private readonly Guid _dutyAnnouncementId = Guid.NewGuid();
    private readonly string _interestedDoctorId = "doctor-123";

    #region Constructor Tests

    [Fact]
    public void Constructor_WithAffiliation_ShouldCreateApprovedApplication()
    {
        var application = new DutyApplication(
            _dutyAnnouncementId,
            _interestedDoctorId,
            interestedDoctorHasAffiliation: true);

        application.Id.Should().NotBeEmpty();
        application.DutyAnnouncementId.Should().Be(_dutyAnnouncementId);
        application.InterestedUserDoctorId.Should().Be(_interestedDoctorId);
        application.Status.Should().Be(DutyApplicationStatusEnum.Approved);
        application.Justification.Should().BeNull();
    }

    [Fact]
    public void Constructor_WithoutAffiliation_ShouldCreatePendingApplication()
    {
        var application = new DutyApplication(
            _dutyAnnouncementId,
            _interestedDoctorId,
            interestedDoctorHasAffiliation: false);

        application.Id.Should().NotBeEmpty();
        application.DutyAnnouncementId.Should().Be(_dutyAnnouncementId);
        application.InterestedUserDoctorId.Should().Be(_interestedDoctorId);
        application.Status.Should().Be(DutyApplicationStatusEnum.PendingInstitutionApproval);
    }

    [Fact]
    public void Constructor_ShouldCreateUniqueIds()
    {
        var application1 = new DutyApplication(
            _dutyAnnouncementId,
            _interestedDoctorId,
            interestedDoctorHasAffiliation: false);

        var application2 = new DutyApplication(
            _dutyAnnouncementId,
            _interestedDoctorId,
            interestedDoctorHasAffiliation: false);

        application1.Id.Should().NotBe(application2.Id);
    }

    #endregion

    #region Accept Tests

    [Fact]
    public void Accept_WhenPendingUserToAccept_ShouldApproveApplication()
    {
        var application = new DutyApplication(
            _dutyAnnouncementId,
            _interestedDoctorId,
            interestedDoctorHasAffiliation: false);

        application.Accept();

        application.Status.Should().Be(DutyApplicationStatusEnum.Approved);
        application.UpdatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Accept_WhenAlreadyApproved_ShouldThrowBusinessException()
    {
        var application = new DutyApplication(
            _dutyAnnouncementId,
            _interestedDoctorId,
            interestedDoctorHasAffiliation: true);

        var act = () => application.Accept();

        act.Should().Throw<BusinessException>()
            .WithMessage("Candidatura não está aguardando aceite da gestão");
    }

    [Fact]
    public void Accept_WhenAlreadyRejected_ShouldThrowBusinessException()
    {
        var application = new DutyApplication(
            _dutyAnnouncementId,
            _interestedDoctorId,
            interestedDoctorHasAffiliation: false);
        application.Decline();

        var act = () => application.Accept();

        act.Should().Throw<BusinessException>()
            .WithMessage("Candidatura não está aguardando aceite da gestão");
    }

    #endregion

    #region Decline Tests

    [Fact]
    public void Decline_WhenPendingUserToAccept_ShouldRejectApplication()
    {
        var application = new DutyApplication(
            _dutyAnnouncementId,
            _interestedDoctorId,
            interestedDoctorHasAffiliation: false);

        application.Decline();

        application.Status.Should().Be(DutyApplicationStatusEnum.Rejected);
        application.UpdatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        application.Justification.Should().BeNull();
    }

    [Fact]
    public void Decline_WithReason_ShouldSetJustification()
    {
        var application = new DutyApplication(
            _dutyAnnouncementId,
            _interestedDoctorId,
            interestedDoctorHasAffiliation: false);
        var declineReason = "Médico não possui qualificação necessária";

        application.Decline(declineReason);

        application.Status.Should().Be(DutyApplicationStatusEnum.Rejected);
        application.Justification.Should().Be(declineReason);
    }

    [Fact]
    public void Decline_WithEmptyReason_ShouldNotSetJustification()
    {
        var application = new DutyApplication(
            _dutyAnnouncementId,
            _interestedDoctorId,
            interestedDoctorHasAffiliation: false);

        application.Decline("   ");

        application.Status.Should().Be(DutyApplicationStatusEnum.Rejected);
        application.Justification.Should().BeNull();
    }

    [Fact]
    public void Decline_WhenAlreadyApproved_ShouldThrowBusinessException()
    {
        var application = new DutyApplication(
            _dutyAnnouncementId,
            _interestedDoctorId,
            interestedDoctorHasAffiliation: true);

        var act = () => application.Decline();

        act.Should().Throw<BusinessException>()
            .WithMessage("Candidatura não está aguardando aceite da gestão");
    }

    [Fact]
    public void Decline_WhenAlreadyRejected_ShouldThrowBusinessException()
    {
        var application = new DutyApplication(
            _dutyAnnouncementId,
            _interestedDoctorId,
            interestedDoctorHasAffiliation: false);
        application.Decline();

        var act = () => application.Decline();

        act.Should().Throw<BusinessException>()
            .WithMessage("Candidatura não está aguardando aceite da gestão");
    }

    #endregion

    #region Delete Tests

    [Fact]
    public void Delete_ShouldSetDeletedOn()
    {
        var application = new DutyApplication(
            _dutyAnnouncementId,
            _interestedDoctorId,
            interestedDoctorHasAffiliation: false);

        application.Delete();

        application.DeletedOn.Should().NotBeNull();
        application.DeletedOn.Should().BeCloseTo(DateTime.Now, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Delete_WhenCalledMultipleTimes_ShouldUpdateDeletedOn()
    {
        var application = new DutyApplication(
            _dutyAnnouncementId,
            _interestedDoctorId,
            interestedDoctorHasAffiliation: false);

        application.Delete();
        var firstDeletedOn = application.DeletedOn;

        Thread.Sleep(10);
        application.Delete();

        application.DeletedOn.Should().BeAfter(firstDeletedOn!.Value);
    }

    #endregion
}
