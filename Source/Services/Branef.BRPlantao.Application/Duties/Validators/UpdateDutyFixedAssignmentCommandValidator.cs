using Branef.BRPlantao.Application.Duties.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.Duties.Validators
{
    public class UpdateDutyFixedAssignmentCommandValidator : AbstractValidator<UpdateDutyFixedAssignmentCommand>
    {
        public UpdateDutyFixedAssignmentCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("O ID do plantão é obrigatório.");

            RuleFor(x => x.UserDoctorId)
                .NotEmpty().WithMessage("O ID do médico é obrigatório.");

            RuleFor(x => x.RecurrenceId)
                .NotEmpty().WithMessage("O ID da recorrência é obrigatório.");

            RuleFor(x => x.RecurrenceEndDate)
                .GreaterThan(DateTime.Today).WithMessage("A data de término da recorrência deve ser maior que a data de hoje.");

            RuleFor(x => x.RecurrenceType)
                .IsInEnum()
                .WithMessage("O tipo de recorrência é inválido.");
        }
    }
}
