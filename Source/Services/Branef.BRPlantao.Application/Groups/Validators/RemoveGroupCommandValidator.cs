using Branef.BRPlantao.Application.Groups.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.Groups.Validators
{
    public class RemoveGroupCommandValidator : AbstractValidator<RemoveGroupCommand>
    {
        public RemoveGroupCommandValidator()
        {

            RuleFor(command => command.InstitutionId)
                .NotEmpty()
                .WithMessage("InstitutionId é obrigatório.");

            RuleFor(command => command.Id)
                .NotEmpty()
                .WithMessage("GroupId é obrigatório.");
        }     
    }
}