using Branef.BRPlantao.Application.DutyDefinitions.CommandHandlers;
using Branef.BRPlantao.Domain.Institutions.Enums;
using Conecti.Common;
using FluentValidation;

namespace Branef.BRPlantao.Application.DutyDefinitions.Validators
{
    public class CreateDutyDefinitionCommandValidator : AbstractValidator<CreateDutyDefinitionCommand>
    {
        public CreateDutyDefinitionCommandValidator()
        {
            RuleFor(x => x.SectorId)
                .NotEmpty()
                .WithMessage("O setor do plantão é obrigatório.");

            RuleFor(x => x.ShiftId)
                .NotEmpty()
                .WithMessage("O turno do plantão é obrigatório.");

            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("O nome do plantão é obrigatório.")
                .MaximumLength(255)
                .WithMessage("O nome do plantão deve ter no máximo 255 caracteres.");

            RuleFor(x => x.Value)
                .GreaterThan(0)
                .WithMessage("O valor do plantão deve ser maior que zero.");

            RuleFor(x => x.Type)
                .IsInEnum()
                .WithMessage("O tipo do plantão é inválido.");

            RuleForEach(x => x.Days)
                .IsInEnum()
                .WithMessage("Um ou mais dias da semana do plantão são inválidos.")
                .When(x => x.Days.IsNotEmpty());

            RuleFor(x => x.ScheduledDate)
                .GreaterThan(DateTime.Today)
                .WithMessage("A data do plantão deve ser futura.")
                .When(x => x.ScheduledDate is not null);

            RuleFor(x => x.Description)
                .MaximumLength(4000)
                .WithMessage("A descrição do plantão deve ter no máximo 4000 caracteres.")
                .When(x => x.Description.IsNotEmpty());
        }
    }
}
