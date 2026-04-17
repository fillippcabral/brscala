using Branef.BRPlantao.Application.UserDoctors.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.UserDoctors.Validators;

public class CreateDoctorUserCommandValidator : AbstractValidator<CreateDoctorUserCommand>
{
    public CreateDoctorUserCommandValidator()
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

        RuleFor(command => command.CRM)
            .NotEmpty()
            .WithMessage("Necessário informar o CRM.");

        RuleFor(command => command.CPF)
            .NotEmpty()
            .WithMessage("Necessário informar o CPF.");

        RuleFor(command => command.StateId)
            .GreaterThan(0)
            .WithMessage("Necessário informar o Estado.");

        RuleFor(command => command.CityId)
            .GreaterThan(0)
            .WithMessage("Necessário informar o Município.");

        RuleFor(command => command.Password)
            .NotEmpty()
            .MinimumLength(6)
            .WithMessage("Necessário informar a senha com pelo menos 6 caracteres.");

        RuleFor(command => command)
            .Must(c => c.Password == c.ConfirmPassword)
            .WithMessage("A senha e a confirmação devem ser iguais.");
    }
}
