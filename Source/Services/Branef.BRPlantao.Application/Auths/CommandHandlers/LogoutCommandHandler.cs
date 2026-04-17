using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Integration.Keycloak.Services;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Commands;

namespace Branef.BRPlantao.Application.Auths.CommandHandlers;

public class LogoutCommandHandler(ISessiongKeycloakService sessionKeycloakService, IUserRepository userRepository) : ICommandHandler<LogoutUserCommand>
{
    private readonly ISessiongKeycloakService _sessionKeycloakService = sessionKeycloakService;
    private readonly IUserRepository _userRepository = userRepository;

    public async Task HandleAsync(LogoutUserCommand command)
    {
        var user = await _userRepository.GetUserByAutenticatorId(command.AutenticatorId)
            ?? throw new NotFoundException("LogoutUser", "Usuário não encontrado");

        var request = new LogoutKeycloakRequest
        {
            RefreshToken = command.RefreshToken
        };

        await _sessionKeycloakService.LogoutAsync(request);
    }
}

public record LogoutUserRequest
{
    public string RefreshToken { get; set; } = string.Empty;
}

public record LogoutUserCommand : ICommand
{
    public string AutenticatorId { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
}