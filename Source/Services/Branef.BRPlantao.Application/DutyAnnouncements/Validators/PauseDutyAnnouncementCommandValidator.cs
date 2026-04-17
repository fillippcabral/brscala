using Branef.BRPlantao.Application.DutyAnnouncements.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.DutyAnnouncements.Validators;

public class PauseDutyAnnouncementCommandValidator : AbstractValidator<PauseDutyAnnouncementCommand>
{
    public PauseDutyAnnouncementCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("O id do anúncio é obrigatório.");
    }
}