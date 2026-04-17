using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Integration.Keycloak.Services;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Commands;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Users.CommandHandlers;

public class ChangeMyPasswordCommandHandler(
    IUserRepository userRepository,
    ISessiongKeycloakService sessionKeycloakService,
    IResetUserPasswordKeycloakService resetUserPasswordKeycloakService) : ICommandHandler<ChangeMyPasswordCommand>
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly ISessiongKeycloakService _sessionKeycloakService = sessionKeycloakService;
    private readonly IResetUserPasswordKeycloakService _resetUserPasswordKeycloakService = resetUserPasswordKeycloakService;

    public async Task HandleAsync(ChangeMyPasswordCommand command)
    {
        if (string.IsNullOrEmpty(command.Id))
            throw new BusinessException("ChangeMyPassword", "Necessário informar o Id do usuário.");

        var user = await _userRepository.GetUserByAutenticatorId(command.Id)
            ?? throw new NotFoundException("ChangeMyPassword", "Usuário não encontrado.");

        await ValidateCurrentPasswordAsync(user.Email, command.CurrentPassword);

        await _resetUserPasswordKeycloakService.ResetPasswordAsync(new ResetUserPasswordKeycloakRequest
        {
            UserId = user.AutenticatorId!,
            NewPassword = command.NewPassword
        });
    }

    private async Task ValidateCurrentPasswordAsync(string email, string currentPassword)
    {
        try
        {
            await _sessionKeycloakService.LoginAsync(new LoginKeycloakRequest
            {
                Username = email,
                Password = currentPassword
            });
        }
        catch
        {
            throw new UnauthorizedException("ChangeMyPassword", "Senha atual inválida.");
        }
    }
}

public record ChangeMyPasswordRequest
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}

[AuditLog(
    description: "Senha do usuário alterada.",
    entityName: EntityNameConst.USER,
    eventName: EventNameConst.UPDATE,
    key: nameof(ChangeMyPasswordCommand),
    keyFields: nameof(Id))]
public record ChangeMyPasswordCommand : ICommand, IAuditableCommand
{
    [JsonIgnore]
    public string? Id { get; set; }
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;

    [JsonIgnore]
    public string? OldEntityJson { get; set; }
}
