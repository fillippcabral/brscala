using Branef.BRPlantao.Application.Reports.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.Reports.Validators;

public class ExportDutyAnnouncementHistoryCommandValidator : AbstractValidator<ExportDutyAnnouncementHistoryCommand>
{
    public ExportDutyAnnouncementHistoryCommandValidator()
    {
        RuleFor(command => command.InstitutionId)
            .NotEmpty()
            .WithMessage("Instituição obrigatória.");

        RuleFor(command => command.RequestUserAuthenticatorId)
            .NotEmpty()
            .WithMessage("Usuário solicitante obrigatório.");
    }
}
