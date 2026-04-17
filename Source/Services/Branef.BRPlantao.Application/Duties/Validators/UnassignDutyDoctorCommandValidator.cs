using Branef.BRPlantao.Application.Duties.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.Duties.Validators
{
    public class UnassignDutyDoctorCommandValidator : AbstractValidator<UnassignDutyDoctorCommand>
    {
        public UnassignDutyDoctorCommandValidator()
        {
            RuleFor(x => x.ScheduleId)
                .NotEmpty().WithMessage("O ID da escala é obrigatório.");

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("O ID do plantão é obrigatório.");
        }
    }
}
