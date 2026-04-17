using Branef.BRPlantao.Domain.DutyAnnouncements.Entities;
using FluentAssertions;

namespace Branef.BRPlantao.Domain.Tests.DutyAnnouncements;

public class DutyTargetGroupTests
{
    private readonly Guid _dutyAnnouncementId = Guid.NewGuid();
    private readonly Guid _groupId = Guid.NewGuid();

    #region Constructor Tests

    [Fact]
    public void Constructor_WithValidParameters_ShouldCreateDutyTargetGroup()
    {
        var targetGroup = new DutyTargetGroup(_dutyAnnouncementId, _groupId);

        targetGroup.Id.Should().NotBeEmpty();
        targetGroup.DutyAnnouncementId.Should().Be(_dutyAnnouncementId);
        targetGroup.GroupId.Should().Be(_groupId);
        targetGroup.CreatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        targetGroup.UpdatedOn.Should().BeNull();
        targetGroup.DeletedOn.Should().BeNull();
    }

    [Fact]
    public void Constructor_ShouldCreateUniqueIds()
    {
        var targetGroup1 = new DutyTargetGroup(_dutyAnnouncementId, _groupId);
        var targetGroup2 = new DutyTargetGroup(_dutyAnnouncementId, _groupId);

        targetGroup1.Id.Should().NotBe(targetGroup2.Id);
    }

    [Fact]
    public void Constructor_Parameterless_ShouldSetCreatedOn()
    {
        var targetGroup = new DutyTargetGroup();

        targetGroup.CreatedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    #endregion

    #region Remove Tests

    [Fact]
    public void Remove_ShouldSetDeletedOn()
    {
        var targetGroup = new DutyTargetGroup(_dutyAnnouncementId, _groupId);

        targetGroup.Remove();

        targetGroup.DeletedOn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Remove_WhenCalledMultipleTimes_ShouldUpdateDeletedOn()
    {
        var targetGroup = new DutyTargetGroup(_dutyAnnouncementId, _groupId);
        targetGroup.Remove();
        var firstDeletedOn = targetGroup.DeletedOn;

        System.Threading.Thread.Sleep(10);
        targetGroup.Remove();

        targetGroup.DeletedOn.Should().BeAfter(firstDeletedOn!.Value);
    }

    #endregion
}
