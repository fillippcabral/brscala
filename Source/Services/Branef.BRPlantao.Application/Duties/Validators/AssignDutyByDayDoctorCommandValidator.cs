using Branef.BRPlantao.Application.Duties.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.Duties.Validators
{
    public class AssignDutyByDayDoctorCommandValidator : AbstractValidator<AssignDutyByDayDoctorCommand>
    {
        public AssignDutyByDayDoctorCommandValidator()
        {
            RuleFor(x => x.ScheduleId)
                .NotEmpty().WithMessage("O ID da escala é obrigatório.");

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("O ID do plantão é obrigatório.");

            RuleFor(x => x.UserDoctorId)
                .NotEmpty().WithMessage("O ID do médico é obrigatório.");
        }
    }
}
