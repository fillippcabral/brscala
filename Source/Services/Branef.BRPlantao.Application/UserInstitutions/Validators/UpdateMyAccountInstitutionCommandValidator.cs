using Branef.BRPlantao.Application.UserInstitutions.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.UserInstitutions.Validators;

public class UpdateMyAccountInstitutionCommandValidator : AbstractValidator<UpdateMyAccountInstitutionCommand>
{
    public UpdateMyAccountInstitutionCommandValidator()
    {
        RuleFor(command => command.Name)
            .NotEmpty()
            .WithMessage("Nome obrigatorio.");
    }
}
