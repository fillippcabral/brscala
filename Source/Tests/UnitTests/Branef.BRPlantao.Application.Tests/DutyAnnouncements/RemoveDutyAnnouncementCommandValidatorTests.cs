using Branef.BRPlantao.Application.DutyAnnouncements.CommandHandlers;
using Branef.BRPlantao.Application.DutyAnnouncements.Validators;
using FluentAssertions;
using FluentValidation.TestHelper;

namespace Branef.BRPlantao.Application.Tests.DutyAnnouncements;

public class RemoveDutyAnnouncementCommandValidatorTests
{
    private readonly RemoveDutyAnnouncementCommandValidator _validator;

    public RemoveDutyAnnouncementCommandValidatorTests()
    {
        _validator = new RemoveDutyAnnouncementCommandValidator();
    }

    [Fact]
    public void Validate_WhenIdIsEmpty_ShouldHaveError()
    {
        var command = new RemoveDutyAnnouncementCommand(Guid.Empty);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Id)
            .WithErrorMessage("O id do anúncio é obrigatório.");
    }

    [Fact]
    public void Validate_WhenIdIsValid_ShouldNotHaveError()
    {
        var command = new RemoveDutyAnnouncementCommand(Guid.NewGuid());

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Validate_WhenCommandIsValid_ShouldNotHaveAnyErrors()
    {
        var command = new RemoveDutyAnnouncementCommand(Guid.NewGuid());

        var result = _validator.TestValidate(command);

        result.IsValid.Should().BeTrue();
    }
}
