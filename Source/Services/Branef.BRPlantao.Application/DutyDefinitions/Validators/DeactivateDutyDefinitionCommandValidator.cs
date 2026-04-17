using Branef.BRPlantao.Application.DutyDefinitions.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.DutyDefinitions.Validators
{
    public class DeactivateDutyDefinitionCommandValidator : AbstractValidator<DeactivateDutyDefinitionCommand>
    {
        public DeactivateDutyDefinitionCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("O plantão é obrigatório.");
        }
    }
}
