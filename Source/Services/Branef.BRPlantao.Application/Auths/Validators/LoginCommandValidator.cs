using Branef.BRPlantao.Application.Auths.Commands;
using FluentValidation;

namespace Branef.BRPlantao.Application.Auths.Validators;

public class LoginCommandValidator : AbstractValidator<LoginUserCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(command => command.Email).NotEmpty().WithMessage("Email obrigatório.");
        RuleFor(command => command.Password).NotEmpty().WithMessage("Senha obrigatória.");
    }
}

public class LoginRequestValidator : AbstractValidator<LoginUserRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(command => command.Email).NotEmpty().WithMessage("Email obrigatório.");
        RuleFor(command => command.Password).NotEmpty().WithMessage("Senha obrigatória.");
    }
}