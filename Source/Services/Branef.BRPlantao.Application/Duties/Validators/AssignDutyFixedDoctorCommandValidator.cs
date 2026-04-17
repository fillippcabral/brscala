using Branef.BRPlantao.Application.Duties.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.Duties.Validators
{
    public class AssignDutyFixedDoctorCommandValidator : AbstractValidator<AssignDutyFixedDoctorCommand>
    {
        public AssignDutyFixedDoctorCommandValidator()
        {
            RuleFor(x => x.ScheduleId)
                .NotEmpty().WithMessage("O ID da escala é obrigatório.");

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("O ID do plantão é obrigatório.");

            RuleFor(x => x.UserDoctorId)
                .NotEmpty().WithMessage("O ID do médico é obrigatório.");

            RuleFor(x => x.RecurrenceEndDate)
                .GreaterThan(DateTime.Today).WithMessage("A data de término da recorrência deve ser maior que a data de hoje.");

            RuleFor(x => x.RecurrenceType)
                .IsInEnum().WithMessage("O tipo de recorrência é inválido.");
        }
    }
}
