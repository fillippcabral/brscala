using Branef.BRPlantao.Application.UserDoctors.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.UserDoctors.Validators;

public class UpdateUserDoctorCommandValidator : AbstractValidator<UpdateUserDoctorCommand>
{
    public UpdateUserDoctorCommandValidator()
    {
        RuleFor(command => command.Name)
            .NotEmpty()
            .WithMessage("Nome obrigatório.")
            .Matches(@"^[^0-9]+$")
            .WithMessage("Nome não pode conter números.");

        RuleFor(command => command.CPF)
            .NotEmpty()
            .WithMessage("Necessário informar o CPF.");

        RuleFor(command => command.CRM)
            .NotEmpty()
            .WithMessage("Necessário informar o CRM.");

        RuleFor(command => command.StateId)
            .GreaterThan(0)
            .WithMessage("Necessário informar o Estado.");

        RuleFor(command => command.CityId)
            .GreaterThan(0)
            .WithMessage("Necessário informar o Município.");
    }
}
