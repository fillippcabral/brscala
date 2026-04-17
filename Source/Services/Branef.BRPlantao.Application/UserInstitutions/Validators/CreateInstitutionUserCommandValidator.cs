using Branef.BRPlantao.Application.UserInstitutions.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.UserInstitutions.Validators;

public class CreateInstitutionUserCommandValidator : AbstractValidator<CreateUserInstitutionCommand>
{
    public CreateInstitutionUserCommandValidator()
    {
        RuleFor(command => command.Name)
            .NotEmpty()
            .WithMessage("Nome obrigatório.")
            .Matches(@"^[^0-9]+$")
            .WithMessage("Nome não pode conter números.");

        RuleFor(command => command.Email)
            .NotEmpty()
            .EmailAddress()
            .WithMessage("Email obrigatório e deve ser válido.");

        RuleFor(command => command.InstitutionId)
            .NotEmpty()
            .WithMessage("Necessário informar a instituição.");
    }
}
