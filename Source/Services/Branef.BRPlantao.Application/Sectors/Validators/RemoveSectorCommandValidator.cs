using Branef.BRPlantao.Application.Sectors.CommandHandlers;
using Branef.BRPlantao.Domain.Institutions;
using FluentValidation;
using Microsoft.AspNetCore.SignalR;

namespace Branef.BRPlantao.Application.Sectors.Validators
{
    public class RemoveSectorCommandValidator : AbstractValidator<RemoveSectorCommand>
    {
        public RemoveSectorCommandValidator()
        {

            RuleFor(command => command.InstitutionId)
                .NotEmpty()
                .WithMessage("InstitutionId é obrigatório.");

            RuleFor(command => command.Id)
                .NotEmpty()
                .WithMessage("Setor é obrigatório.");
        }     
    }
}