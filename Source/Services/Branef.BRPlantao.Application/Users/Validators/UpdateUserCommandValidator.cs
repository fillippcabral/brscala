using Branef.BRPlantao.Application.Users.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.Users.Validators
{
    public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
    {
        public UpdateUserCommandValidator()
        {
            RuleFor(command => command.Id).NotEmpty().WithMessage("Id do usuário obrigatório");
            RuleFor(command => command.Name)
                .NotEmpty()
                .WithMessage("Nome de usuário obrigatória")
                .Matches(@"^[^0-9]+$")
                .WithMessage("Nome não pode conter números.");
        }
    }
}