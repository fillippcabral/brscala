using Branef.BRPlantao.Application.Institutions.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.Institutions.Validators;

public class UpdateInstitutionResposibleCommandValidator : AbstractValidator<UpdateInstitutionResposibleCommand>
{
    public UpdateInstitutionResposibleCommandValidator()
    {
        RuleFor(command => command.Id)
            .NotNull()
            .WithMessage("Id da instituição é obrigatório.");

        RuleFor(command => command.Name)
            .NotEmpty()
            .WithMessage("O nome do responsável é obrigatório.");

        RuleFor(command => command.Phone)
            .NotEmpty()
            .WithMessage("O telefone do responsável é obrigatório.");
    }
}