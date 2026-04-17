using Branef.BRPlantao.Application.Shifts.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.Shifts.Validators
{
    public class RemoveShiftCommandValidator : AbstractValidator<RemoveShiftCommand>
    {
        public RemoveShiftCommandValidator()
        {
            RuleFor(x => x.InstitutionId)
                .NotEmpty()
                .WithMessage("InstitutionId é obrigatório.");

            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("ShiftId é obrigatório.");
        }
    }
}
