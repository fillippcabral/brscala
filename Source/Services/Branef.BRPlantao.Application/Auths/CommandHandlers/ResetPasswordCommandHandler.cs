using Branef.BRPlantao.Application.Auths.Requests;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Integration.Keycloak.Services;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;

namespace Branef.BRPlantao.Application.Auths.CommandHandlers;

public class ResetPasswordCommandHandler(
    IResetUserPasswordKeycloakService resetUserPasswordKeycloakService,
    ISearchUserKeycloakByEmailService searchUserKeycloakByEmailService,
    IUserRepository userRepository,
    IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<ResetPasswordCommand>
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IResetUserPasswordKeycloakService _resetUserPasswordKeycloakService = resetUserPasswordKeycloakService;
    private readonly ISearchUserKeycloakByEmailService _searchUserKeycloakByEmailService = searchUserKeycloakByEmailService;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(ResetPasswordCommand command)
    {
        var user = await _userRepository.GetUserByEmail(command.Email)
            ?? throw new NotFoundException("ResetPassword", "Usuário não encontrado");

        var keycloakUser = await _searchUserKeycloakByEmailService.SearchUserByEmailAsync(new SearchUserKeycloakByEmailQuery { Email = command.Email })
            ?? throw new NotFoundException("ResetPassword", "Usuário não encontrado no Keycloak.");

        if (command.NewPassword != command.ConfimedNewPassword)
        {
            throw new BusinessException("ResetPassword", "A nova senha e a confirmação da nova senha não coincidem.");
        }

        if (!PasswordUtils.IsValid(command.NewPassword))
        {
            throw new BusinessException("ResetPassword", "A nova senha não atende aos requisitos de segurança.");
        }

        var resetPasswordRequest = new ResetUserPasswordKeycloakRequest
        {
            UserId = keycloakUser.Id,
            NewPassword = command.NewPassword
        };

        await _resetUserPasswordKeycloakService.ResetPasswordAsync(resetPasswordRequest);
        user.SetIsFirstAccess();

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _userRepository.UpdateAsync(user);
        unitOfWork.Complete();
    }
}

public record ResetPasswordRequest
{
    public string Email { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    public string ConfimedNewPassword { get; set; } = string.Empty;
}

public record ResetPasswordCommand : BaseAuthRequest, ICommand
{
    public ResetPasswordCommand(string email, string newPassword, string confimedNewPassword)
    {
        Email = email;
        NewPassword = newPassword;
        ConfimedNewPassword = confimedNewPassword;
    }

    public string Email { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    public string ConfimedNewPassword { get; set; } = string.Empty;
}