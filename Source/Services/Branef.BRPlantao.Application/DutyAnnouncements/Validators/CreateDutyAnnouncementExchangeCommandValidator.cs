using Branef.BRPlantao.Application.DutyAnnouncements.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.DutyAnnouncements.Validators;

public class CreateDutyAnnouncementExchangeCommandValidator : AbstractValidator<CreateDutyAnnouncementExchangeCommand>
{
    public CreateDutyAnnouncementExchangeCommandValidator()
    {
        RuleFor(x => x.UserAutenticatorId)
            .NotEmpty()
            .WithMessage("Identificador do usuário é obrigatório.");

        RuleFor(x => x.SectorId)
            .NotEmpty()
            .WithMessage("O setor é obrigatório.");

        RuleFor(x => x.DutyId)
            .NotEmpty()
            .WithMessage("O plantão é obrigatório.");

        RuleFor(x => x.TargetType)
            .IsInEnum()
            .WithMessage("O tipo de anúncio é inválido.");

        RuleFor(x => x.ClosesOn)
            .NotEmpty()
            .WithMessage("A data de encerramento é obrigatória.")
            .GreaterThan(DateTime.Today)
            .WithMessage("A data de encerramento deve ser maior que a data atual.");

        RuleFor(x => x.Description)
            .MaximumLength(1000)
            .WithMessage("A descrição deve ter no máximo 1000 caracteres.");
    }
}