using Branef.BRPlantao.Application.Shifts.CommandHandlers;
using Branef.BRPlantao.SharedKernel.Utils;
using FluentValidation;

namespace Branef.BRPlantao.Application.Shifts.Validators
{
    public class UpdateShiftCommandValidator : AbstractValidator<UpdateShiftCommand>
    {
        public UpdateShiftCommandValidator()
        {
            RuleFor(x => x.InstitutionId)
                .NotEmpty()
                .WithMessage("InstitutionId é obrigatório.");

            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("ShiftId é obrigatório.");

            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Nome é obrigatório.")
                .MaximumLength(100)
                .WithMessage("Nome deve ter no máximo 100 caracteres.");

            RuleFor(x => x.ColorHex)
                .NotEmpty()
                .WithMessage("Cor é obrigatória.")
                .Must(ColorHexValidator.IsValid)
                .WithMessage("Cor hexadecimal inválida. Use o formato #RRGGBB.");

            RuleFor(x => x.StartTime)
                .NotEmpty()
                .WithMessage("Horário de início é obrigatório.");

            RuleFor(x => x.EndTime)
                .NotEmpty()
                .WithMessage("Horário de término é obrigatório.");
        }
    }
}
