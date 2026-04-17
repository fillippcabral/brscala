using Branef.BRPlantao.Application.Duties.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.Duties.Validators
{
    public class UpdateDutyBlockedStatusCommandValidator : AbstractValidator<UpdateDutyBlockedStatusCommand>
    {
        public UpdateDutyBlockedStatusCommandValidator()
        {
            RuleFor(x => x.ScheduleId)
                .NotEmpty().WithMessage("O ID do cronograma de plantão é obrigatório.");

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("O ID do plantão é obrigatório.");
        }
    }
}
