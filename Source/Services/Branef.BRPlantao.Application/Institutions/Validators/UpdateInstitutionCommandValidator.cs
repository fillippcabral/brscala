using Branef.BRPlantao.Application.Institutions.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.Institutions.Validators;

public class UpdateInstitutionCommandValidator : AbstractValidator<UpdateInstitutionCommand>
{
    public UpdateInstitutionCommandValidator()
    {
        RuleFor(command => command.Id)
            .NotNull()
            .WithMessage("Id da instituição é obrigatório.");

        RuleFor(command => command.Name)
            .NotNull()
            .NotEmpty()
            .WithMessage("Necessário informar o nome da instituição.");

        When(command => command.Address != null, () =>
        {
            RuleFor(command => command.Address!.StateId)
                .GreaterThan(0)
                .WithMessage("Estado obrigatório.");

            RuleFor(command => command.Address!.CityId)
                .GreaterThan(0)
                .WithMessage("Cidade obrigatória.");
        });
    }
}

