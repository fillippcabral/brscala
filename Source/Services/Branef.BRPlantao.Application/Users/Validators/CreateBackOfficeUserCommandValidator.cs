using Branef.BRPlantao.Application.Users.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.Users.Validators;

public class CreateBackOfficeUserCommandValidator : AbstractValidator<CreateBackOfficeUserCommand>
{
    public CreateBackOfficeUserCommandValidator()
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
    }
}