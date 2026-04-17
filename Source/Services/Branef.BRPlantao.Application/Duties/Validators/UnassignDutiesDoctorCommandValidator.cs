using Branef.BRPlantao.Application.Duties.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.Duties.Validators
{
    public class UnassignDutiesDoctorCommandValidator : AbstractValidator<UnassignDutiesDoctorCommand>
    {
        public UnassignDutiesDoctorCommandValidator()
        {
            RuleFor(x => x.ScheduleId)
                .NotEmpty().WithMessage("O ID da escala é obrigatório.");

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("O ID do plantão é obrigatório.");

            RuleFor(x => x.DutyRecurrenceId)
                .NotEmpty().WithMessage("O ID da recorrência do plantão é obrigatório.");
        }
    }
}
