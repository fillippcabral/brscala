using Branef.BRPlantao.Application.Sectors.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.Sectors.Validators;

public class CreateSectorCommandValidator : AbstractValidator<CreateSectorCommand>
{
    public CreateSectorCommandValidator()
    {
        RuleFor(command => command.Name)
            .NotEmpty()
            .WithMessage("Nome do setor é obrigatório.");

        RuleFor(command => command.Name)
            .MaximumLength(200)
            .WithMessage("Nome do setor não pode exceder 200 caracteres.");

        RuleFor(command => command.CategoryId)
            .GreaterThan(0)
            .WithMessage("CategoryId inválido.");

        RuleFor(command => command.InstitutionId)
            .NotEmpty()
            .WithMessage("InstitutionId é obrigatório.");
    }     
}