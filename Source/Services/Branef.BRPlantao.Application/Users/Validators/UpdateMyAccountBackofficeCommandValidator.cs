using Branef.BRPlantao.Application.Users.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.Users.Validators;

public class UpdateMyAccountBackofficeCommandValidator : AbstractValidator<UpdateMyAccountBackofficeCommand>
{
    public UpdateMyAccountBackofficeCommandValidator()
    {
        RuleFor(command => command.Name)
            .NotEmpty()
            .WithMessage("Nome obrigatorio.");
    }
}
