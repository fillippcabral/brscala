using Branef.BRPlantao.Application.UserInstitutions.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.UserInstitutions.Validators;

public class UpdateInstitutionUserCommandValidator : AbstractValidator<UpdateInstitutionUserCommand>
{
    public UpdateInstitutionUserCommandValidator()
    {
        RuleFor(command => command.Name)
            .NotEmpty()
            .WithMessage("Nome obrigatorio.")
            .Matches(@"^[^0-9]+$")
            .WithMessage("Nome não pode conter números.");
    }
}
