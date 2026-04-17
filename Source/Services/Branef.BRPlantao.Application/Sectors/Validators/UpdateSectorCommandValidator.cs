using Branef.BRPlantao.Application.Sectors.CommandHandlers;
using Branef.BRPlantao.Domain.Institutions;
using FluentValidation;
using Microsoft.AspNetCore.SignalR;

namespace Branef.BRPlantao.Application.Sectors.Validators
{
    public class UpdateSectorCommandValidator : AbstractValidator<UpdateSectorCommand>
    {
        public UpdateSectorCommandValidator()
        {
            RuleFor(command => command.Name)
                .NotEmpty()
                .WithMessage("Nome do setor é obrigatório.");

            RuleFor(command => command.Name)
                .MaximumLength(200)
                .WithMessage("Nome do setor não pode exceder 200 caracteres.");

            RuleFor(command => command.CategoryId)
                .GreaterThan(0)
                .WithMessage("SpecialtyId inválido.");

            RuleFor(command => command.InstitutionId)
                .NotEmpty()
                .WithMessage("InstitutionId é obrigatório.");

            RuleFor(command => command.Id)
                .NotEmpty()
                .WithMessage("Setor é obrigatório.");
        }     
    }
}