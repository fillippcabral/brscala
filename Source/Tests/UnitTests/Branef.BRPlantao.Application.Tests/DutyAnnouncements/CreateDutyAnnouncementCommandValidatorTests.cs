using Branef.BRPlantao.Application.DutyAnnouncements.CommandHandlers;
using Branef.BRPlantao.Application.DutyAnnouncements.Validators;
using Branef.BRPlantao.Domain.DutyAnnouncements.Enums;
using FluentAssertions;
using FluentValidation.TestHelper;

namespace Branef.BRPlantao.Application.Tests.DutyAnnouncements;

public class CreateDutyAnnouncementCommandValidatorTests
{
    private readonly CreateDutyAnnouncementCommandValidator _validator;

    public CreateDutyAnnouncementCommandValidatorTests()
    {
        _validator = new CreateDutyAnnouncementCommandValidator();
    }

    #region SectorId Tests

    [Fact]
    public void Validate_WhenSectorIdIsEmpty_ShouldHaveError()
    {
        var command = CreateValidCommand();
        command.SectorId = Guid.Empty;

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.SectorId)
            .WithErrorMessage("O setor é obrigatório.");
    }

    [Fact]
    public void Validate_WhenSectorIdIsValid_ShouldNotHaveError()
    {
        var command = CreateValidCommand();

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.SectorId);
    }

    #endregion

    #region DutyId Tests

    [Fact]
    public void Validate_WhenDutyIdIsEmpty_ShouldHaveError()
    {
        var command = CreateValidCommand();
        command.DutyId = Guid.Empty;

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.DutyId)
            .WithErrorMessage("O plantão é obrigatório.");
    }

    [Fact]
    public void Validate_WhenDutyIdIsValid_ShouldNotHaveError()
    {
        var command = CreateValidCommand();

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.DutyId);
    }

    #endregion

    #region TargetType Tests

    [Fact]
    public void Validate_WhenTargetTypeIsInvalid_ShouldHaveError()
    {
        var command = CreateValidCommand();
        command.TargetType = (DutyAnnouncementTargetTypeEnum)99;

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.TargetType)
            .WithErrorMessage("O tipo de anúncio é inválido.");
    }

    [Theory]
    [InlineData(DutyAnnouncementTargetTypeEnum.Public)]
    [InlineData(DutyAnnouncementTargetTypeEnum.Group)]
    [InlineData(DutyAnnouncementTargetTypeEnum.SpecificDoctor)]
    public void Validate_WhenTargetTypeIsValid_ShouldNotHaveError(DutyAnnouncementTargetTypeEnum targetType)
    {
        var command = CreateValidCommand();
        command.TargetType = targetType;

        if (targetType == DutyAnnouncementTargetTypeEnum.Group)
            command.TargetGroupIds = new[] { Guid.NewGuid() };
        else if (targetType == DutyAnnouncementTargetTypeEnum.SpecificDoctor)
            command.TargetUserDoctorId = "doctor-123";

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.TargetType);
    }

    #endregion

    #region ClosesOn Tests

    [Fact]
    public void Validate_WhenClosesOnIsEmpty_ShouldHaveError()
    {
        var command = CreateValidCommand();
        command.ClosesOn = default;

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.ClosesOn)
            .WithErrorMessage("A data de encerramento é obrigatória.");
    }

    [Fact]
    public void Validate_WhenClosesOnIsInThePast_ShouldHaveError()
    {
        var command = CreateValidCommand();
        command.ClosesOn = DateTime.UtcNow.AddDays(-1);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.ClosesOn)
            .WithErrorMessage("A data de encerramento deve ser maior que a data atual.");
    }

    [Fact]
    public void Validate_WhenClosesOnIsInTheFuture_ShouldNotHaveError()
    {
        var command = CreateValidCommand();
        command.ClosesOn = DateTime.UtcNow.AddDays(5);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.ClosesOn);
    }

    #endregion

    #region Description Tests

    [Fact]
    public void Validate_WhenDescriptionExceedsMaxLength_ShouldHaveError()
    {
        var command = CreateValidCommand();
        command.Description = new string('a', 1001);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Description)
            .WithErrorMessage("A descrição deve ter no máximo 1000 caracteres.");
    }

    [Fact]
    public void Validate_WhenDescriptionIsWithinMaxLength_ShouldNotHaveError()
    {
        var command = CreateValidCommand();
        command.Description = new string('a', 1000);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void Validate_WhenDescriptionIsNull_ShouldNotHaveError()
    {
        var command = CreateValidCommand();
        command.Description = null!;

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Description);
    }

    #endregion

    #region TargetGroupIds Tests

    [Fact]
    public void Validate_WhenTargetTypeIsGroupAndTargetGroupIdsHasValues_ShouldNotHaveError()
    {
        var command = CreateValidCommand();
        command.TargetType = DutyAnnouncementTargetTypeEnum.Group;
        command.TargetGroupIds = new[] { Guid.NewGuid(), Guid.NewGuid() };

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.TargetGroupIds);
    }

    [Fact]
    public void Validate_WhenTargetTypeIsPublicAndTargetGroupIdsIsEmpty_ShouldNotHaveError()
    {
        var command = CreateValidCommand();
        command.TargetType = DutyAnnouncementTargetTypeEnum.Public;
        command.TargetGroupIds = null;

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.TargetGroupIds);
    }

    #endregion

    #region TargetUserDoctorId Tests

    [Fact]
    public void Validate_WhenTargetTypeIsSpecificDoctorAndTargetUserDoctorIdHasValue_ShouldNotHaveError()
    {
        var command = CreateValidCommand();
        command.TargetType = DutyAnnouncementTargetTypeEnum.SpecificDoctor;
        command.TargetUserDoctorId = "doctor-123";

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.TargetUserDoctorId);
    }

    [Fact]
    public void Validate_WhenTargetTypeIsPublicAndTargetUserDoctorIdIsEmpty_ShouldNotHaveError()
    {
        var command = CreateValidCommand();
        command.TargetType = DutyAnnouncementTargetTypeEnum.Public;
        command.TargetUserDoctorId = null;

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.TargetUserDoctorId);
    }

    #endregion

    #region AnnouncerUserDoctorId Tests

    #endregion

    #region Valid Command Tests

    [Fact]
    public void Validate_WhenCommandIsValid_ShouldNotHaveAnyErrors()
    {
        var command = CreateValidCommand();

        var result = _validator.TestValidate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WhenCommandIsValidForGroup_ShouldNotHaveAnyErrors()
    {
        var command = CreateValidCommand();
        command.TargetType = DutyAnnouncementTargetTypeEnum.Group;
        command.TargetGroupIds = new[] { Guid.NewGuid() };

        var result = _validator.TestValidate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WhenCommandIsValidForSpecificDoctor_ShouldNotHaveAnyErrors()
    {
        var command = CreateValidCommand();
        command.TargetType = DutyAnnouncementTargetTypeEnum.SpecificDoctor;
        command.TargetUserDoctorId = "doctor-123";

        var result = _validator.TestValidate(command);

        result.IsValid.Should().BeTrue();
    }

    #endregion

    private static CreateDutyAnnouncementCommand CreateValidCommand()
    {
        var command = new CreateDutyAnnouncementCommand
        {
            SectorId = Guid.NewGuid(),
            DutyId = Guid.NewGuid(),
            TargetType = DutyAnnouncementTargetTypeEnum.Public,
            ClosesOn = DateTime.UtcNow.AddDays(5),
            Description = "Plantão disponível"
        };
        command.SetInstitutionId(Guid.NewGuid());
        return command;
    }
}
