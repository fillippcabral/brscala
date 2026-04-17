using Branef.BRPlantao.Application.Auths.CommandHandlers;
using FluentValidation;

namespace Branef.BRPlantao.Application.Auths.Validators;

public class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordCommandValidator()
    {
        RuleFor(command => command.OldPassword).NotEmpty().WithMessage("Senha atual obrigatória.");
        RuleFor(command => command.NewPassword).NotEmpty().WithMessage("Senha obrigatória.");
        RuleFor(command => command.ConfimedNewPassword).NotEmpty().WithMessage("Confirmação de senha obrigatória.");
    }
}
