using Branef.BRPlantao.Application.DutyAnnouncements.CommandHandlers;
using Branef.BRPlantao.Application.DutyAnnouncements.Validators;
using FluentAssertions;
using FluentValidation.TestHelper;

namespace Branef.BRPlantao.Application.Tests.DutyAnnouncements;

public class PauseDutyAnnouncementCommandValidatorTests
{
    private readonly PauseDutyAnnouncementCommandValidator _validator;

    public PauseDutyAnnouncementCommandValidatorTests()
    {
        _validator = new PauseDutyAnnouncementCommandValidator();
    }

    [Fact]
    public void Validate_WhenIdIsEmpty_ShouldHaveError()
    {
        var command = new PauseDutyAnnouncementCommand()
        {
            Id = Guid.Empty
        };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Id)
            .WithErrorMessage("O id do anúncio é obrigatório.");
    }

    [Fact]
    public void Validate_WhenIdIsValid_ShouldNotHaveError()
    {
        var command = new PauseDutyAnnouncementCommand()
        {
            Id = Guid.NewGuid()
        };

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Id);
    }

    [Fact]
    public void Validate_WhenCommandIsValid_ShouldNotHaveAnyErrors()
    {
        var command = new PauseDutyAnnouncementCommand() { Id = Guid.NewGuid() };

        var result = _validator.TestValidate(command);

        result.IsValid.Should().BeTrue();
    }
}
