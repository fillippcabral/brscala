using Branef.BRPlantao.Application.Reports.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.Reports.Validators;

public class ExportDutyHistoryCommandValidator : AbstractValidator<ExportDutyHistoryCommand>
{
    public ExportDutyHistoryCommandValidator()
    {
        RuleFor(command => command.InstitutionId)
            .NotEmpty()
            .WithMessage("Instituição obrigatória.");

        RuleFor(command => command.RequestUserAuthenticatorId)
            .NotEmpty()
            .WithMessage("Usuário solicitante obrigatório.");
    }
}
