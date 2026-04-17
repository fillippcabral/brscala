using Branef.BRPlantao.Domain.DutySchedules.Entities;
using Branef.BRPlantao.Domain.DutySchedules.Enums;
using Conecti.Common.Exceptions;
using FluentAssertions;

namespace Branef.BRPlantao.Domain.Tests.Duties;

public class DutyTests
{
    #region Helpers

    private static Duty CreateNotAssignedDuty() =>
        new(Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow.AddDays(1));

    private static Duty CreateAssignedDuty()
    {
        var duty = CreateNotAssignedDuty();
        duty.AssignByDayDoctor("doctor-id");
        return duty;
    }

    private static Duty CreateBlockedDuty()
    {
        var duty = CreateNotAssignedDuty();
        duty.UpdateBlockedStatus(true);
        return duty;
    }

    #endregion

    #region Announce

    [Fact]
    public void Announce_WhenNotAssigned_ShouldChangeStatusToAnnounced()
    {
        // Arrange
        var duty = CreateNotAssignedDuty();

        // Act
        duty.Announce();

        // Assert
        duty.Status.Should().Be(DutyStatusEnum.Announced);
    }

    [Fact]
    public void Announce_WhenAssigned_ShouldThrowBusinessException()
    {
        // Arrange
        var duty = CreateAssignedDuty();

        // Act
        Action act = () => duty.Announce();

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("*O plantão já está alocado e não pode ser anunciado.*");
    }

    [Fact]
    public void Announce_WhenBlocked_ShouldThrowBusinessException()
    {
        // Arrange
        var duty = CreateBlockedDuty();

        // Act
        Action act = () => duty.Announce();

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("*O plantão está bloqueado e não pode ser alterado.*");
    }

    #endregion

    #region AnnounceAsExchange

    [Fact]
    public void AnnounceAsExchange_WhenAssigned_ShouldChangeStatusToAnnounced()
    {
        // Arrange
        var duty = CreateAssignedDuty();

        // Act
        duty.AnnounceAsExchange();

        // Assert
        duty.Status.Should().Be(DutyStatusEnum.Announced);
    }

    [Fact]
    public void AnnounceAsExchange_WhenNotAssigned_ShouldThrowBusinessException()
    {
        // Arrange
        var duty = CreateNotAssignedDuty();

        // Act
        Action act = () => duty.AnnounceAsExchange();

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("*O plantão precisa estar alocado para ser anunciado como troca.*");
    }

    [Fact]
    public void AnnounceAsExchange_WhenBlocked_ShouldThrowBusinessException()
    {
        // Arrange
        var duty = CreateBlockedDuty();
        duty.AssignByDayDoctor("doctor-id");

        // Act
        Action act = () => duty.AnnounceAsExchange();

        // Assert
        act.Should().Throw<BusinessException>()
            .WithMessage("*O plantão está bloqueado e não pode ser alterado.*");
    }

    #endregion
}
