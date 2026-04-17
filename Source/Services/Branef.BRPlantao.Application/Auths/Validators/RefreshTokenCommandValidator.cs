using Branef.BRPlantao.Application.Auths.Commands;
using FluentValidation;

namespace Branef.BRPlantao.Application.Auths.Validators;

public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(command => command.RefreshToken).NotEmpty().WithMessage("Refresh Token obrigatório.");
    }
}