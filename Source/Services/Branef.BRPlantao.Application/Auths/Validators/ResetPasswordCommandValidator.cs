using Branef.BRPlantao.Application.Auths.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.Auths.Validators;

public class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordCommandValidator()
    {
        RuleFor(command => command.Email).NotEmpty().WithMessage("Email obrigatório.");
        RuleFor(command => command.NewPassword).NotEmpty().WithMessage("Senha obrigatória.");
        RuleFor(command => command.ConfimedNewPassword).NotEmpty().WithMessage("Confirmação de senha obrigatória.");
    }
}