using Branef.BRPlantao.Application.DutyDefinitions.CommandHandlers;
using Conecti.Common;
using FluentValidation;

namespace Branef.BRPlantao.Application.DutyDefinitions.Validators
{
    public class UpdateDutyDefinitionCommandValidator : AbstractValidator<UpdateDutyDefinitionCommand>
    {
        public UpdateDutyDefinitionCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("O plantão é obrigatório.");

            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("O nome do plantão é obrigatório.")
                .MaximumLength(255)
                .WithMessage("O nome do plantão deve ter no máximo 255 caracteres.");

            RuleFor(x => x.Description)
                .MaximumLength(4000)
                .WithMessage("A descrição do plantão deve ter no máximo 4000 caracteres.")
                .When(x => x.Description.IsNotEmpty());
        }
    }
}
