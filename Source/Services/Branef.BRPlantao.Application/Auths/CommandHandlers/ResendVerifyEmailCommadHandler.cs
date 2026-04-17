using Branef.BRPlantao.Application.Auths.Requests;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.Domain.Users.Services;
using Branef.BRPlantao.Integration.Keycloak.Services;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Commands;

namespace Branef.BRPlantao.Application.Auths.CommandHandlers;

public class ResendVerifyEmailCommandHandler(
    IUserRepository userRepository,
    ISendFirstAccessEmailService sendFirstAccessEmailService,
    IResetUserPasswordKeycloakService resetUserPasswordKeycloakService) : ICommandHandler<ResendVerifyEmailCommand>
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly ISendFirstAccessEmailService _sendFirstAccessEmailService = sendFirstAccessEmailService;
    private readonly IResetUserPasswordKeycloakService _resetUserPasswordKeycloakService = resetUserPasswordKeycloakService;

    public async Task HandleAsync(ResendVerifyEmailCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Email))
        {
            throw new BusinessException("ResendVerifyEmail", "E-mail é obrigatório.");
        }

        var user = await _userRepository.GetUserByEmail(command.Email)
            ?? throw new NotFoundException("ResendVerifyEmail", "Usuário não encontrado");

        if (user.EmailVerified)
        {
            throw new BusinessException("ResendVerifyEmail", "E-mail já verificado.");
        }

        var password = await GenerateAndResetPasswordIfNeededAsync(user);

        await _sendFirstAccessEmailService.SendNotification(user.UserType, user.Email, user.Name, user.Id, password);
    }

    private async Task<string> GenerateAndResetPasswordIfNeededAsync(User user)
    {
        var requiresPasswordReset = user.UserType is UserTypeEnum.Institution or UserTypeEnum.BackOffice;

        if (!requiresPasswordReset)
        {
            return string.Empty;
        }

        var password = PasswordGenerator.Generate(11);
        await _resetUserPasswordKeycloakService.ResetPasswordAsync(new ResetUserPasswordKeycloakRequest
        {
            UserId = user.AutenticatorId,
            NewPassword = password
        });

        return password;
    }
}

public record ResendVerifyEmailRequest
{
    public string Email { get; set; } = string.Empty;
}

public record ResendVerifyEmailCommand : BaseAuthRequest, ICommand
{
    public string Email { get; set; } = string.Empty;
}