using Branef.BRPlantao.Application.Auths.Requests;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Integration.Keycloak.Services;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Commands;

namespace Branef.BRPlantao.Application.Auths.CommandHandlers;

public class ChangePasswordCommandHandler(
    IResetUserPasswordKeycloakService resetUserPasswordKeycloakService,
    ISearchUserKeycloakByEmailService searchUserKeycloakByEmailService,
    ISessiongKeycloakService sessionKeycloakService,
    IUserRepository userRepository,
    ICompactTokenGenerator compactTokenGenerator) : ICommandHandler<ChangePasswordCommand>
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IResetUserPasswordKeycloakService _resetUserPasswordKeycloakService = resetUserPasswordKeycloakService;
    private readonly ISearchUserKeycloakByEmailService _searchUserKeycloakByEmailService = searchUserKeycloakByEmailService;
    private readonly ISessiongKeycloakService _sessionKeycloakService = sessionKeycloakService;
    private readonly ICompactTokenGenerator _compactTokenGenerator = compactTokenGenerator;

    public async Task HandleAsync(ChangePasswordCommand command)
    {
        if (string.IsNullOrEmpty(command.Token))
            throw new BusinessException("ChangePassword", "Token inválido.");

        var (email, id) = _compactTokenGenerator.Read(command.Token);

        var user = await _userRepository.GetAsyncById(id)
            ?? throw new NotFoundException("ChangePassword", "Usuário não encontrado");

        var keycloakUser = await _searchUserKeycloakByEmailService.SearchUserByEmailAsync(new SearchUserKeycloakByEmailQuery { Email = email })
            ?? throw new NotFoundException("ChangePassword", "Usuário não encontrado no Keycloak.");

        await ValidateCurrentPassword(user.Email, command.OldPassword);

        if (command.NewPassword != command.ConfimedNewPassword)
        {
            throw new BusinessException("ChangePassword", "A nova senha e a confirmação da nova senha não coincidem.");
        }

        var resetPasswordRequest = new ResetUserPasswordKeycloakRequest
        {
            UserId = keycloakUser.Id,
            NewPassword = command.NewPassword
        };

        await _resetUserPasswordKeycloakService.ResetPasswordAsync(resetPasswordRequest);
    }

    public async Task ValidateCurrentPassword(string email, string oldPassword)
    {
        try
        {
            var loginRequest = new LoginKeycloakRequest
            {
                Username = email,
                Password = oldPassword
            };

            await _sessionKeycloakService.LoginAsync(loginRequest);
        }
        catch
        {
            throw new UnauthorizedException("ResetPassword", "Senha atual inválida.");
        }
    }
}

public record ChangePasswordRequest
{
    public string Token { get; set; } = string.Empty;
    public string OldPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    public string ConfimedNewPassword { get; set; } = string.Empty;
}

public record ChangePasswordCommand : BaseAuthRequest, ICommand
{
    public ChangePasswordCommand(string token, string oldPassword, string newPassword, string confimedNewPassword)
    {
        Token = token;
        OldPassword = oldPassword;
        NewPassword = newPassword;
        ConfimedNewPassword = confimedNewPassword;
    }

    public string Token { get; set; } = string.Empty;
    public string OldPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    public string ConfimedNewPassword { get; set; } = string.Empty;
}