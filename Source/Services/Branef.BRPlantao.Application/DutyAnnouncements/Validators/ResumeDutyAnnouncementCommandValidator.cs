using Branef.BRPlantao.Application.DutyAnnouncements.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.DutyAnnouncements.Validators;

public class ResumeDutyAnnouncementCommandValidator : AbstractValidator<ResumeDutyAnnouncementCommand>
{
    public ResumeDutyAnnouncementCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("O id do anúncio é obrigatório.");
    }
}