using Branef.BRPlantao.Application.DutySchedules.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.DutySchedules.Validators
{
    public class CreateDutyScheduleCommandValidator : AbstractValidator<CreateDutyScheduleCommand>
    {
        public CreateDutyScheduleCommandValidator()
        {
            RuleFor(x => x.InstitutionId)
                .NotEmpty().WithMessage("A instituição é obrigatória.");

            RuleFor(x => x.SectorId)
                .NotEmpty().WithMessage("O setor é obrigatório.");

            RuleFor(x => x.Month)
                .NotEmpty().WithMessage("O mês é obrigatório.")
                .InclusiveBetween(1, 12).WithMessage("O mês deve estar entre 1 e 12.")
                .GreaterThanOrEqualTo(DateTime.Today.Month).WithMessage("Não pode ser gerada uma escala do passado.");

            RuleFor(x => x.Year)
                .NotEmpty().WithMessage("O ano é obrigatório.")
                .GreaterThanOrEqualTo(DateTime.Today.Year).WithMessage("O ano deve ser maior ou igual ao ano atual.");
        }
    }
}
