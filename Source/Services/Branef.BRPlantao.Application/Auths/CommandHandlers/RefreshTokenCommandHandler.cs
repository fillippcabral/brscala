using Branef.BRPlantao.Application.Auths.Commands;
using Branef.BRPlantao.Application.Auths.Extensions;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Integration.Keycloak.Services;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Commands;

namespace Branef.BRPlantao.Application.Auths.CommandHandlers;

public class RefreshTokenCommandHandler(
    IUserRepository userRepository, 
    IRefreshUserTokenKeycloakService refreshUserTokenKeycloakService,
    ISessiongKeycloakService sessionKeycloakService) : ICommandHandler<RefreshTokenCommand>
{
    private readonly IRefreshUserTokenKeycloakService _refreshUserTokenKeycloakService = refreshUserTokenKeycloakService;
    private readonly IUserRepository _userRepository = userRepository;
    private readonly ISessiongKeycloakService _sessionKeycloakService = sessionKeycloakService;

    public async Task HandleAsync(RefreshTokenCommand command)
    {
        if (string.IsNullOrEmpty(command.RefreshToken))
        {
            throw new BusinessException("AuthRefreshToken","Refresh token é obrigatório.");
        }

        if (string.IsNullOrEmpty(command.UserAutenticatorId))
        {
            throw new BusinessException("AuthRefreshToken", "UserAutenticatorId é obrigatório.");
        }

        var userType = command.ApplicationType.ToUserTypeEnum();

        var user = await _userRepository.GetAsyncBy<User>(u => u.AutenticatorId == command.UserAutenticatorId && u.UserType == userType);

        if (user is null)
        {
            await _sessionKeycloakService.LogoutAsync(new LogoutKeycloakRequest
            {
                RefreshToken = command.RefreshToken,
            });

            throw new NotFoundException("RefreshToken", "Usuário não encontrado");
        }

        if (user.UserType != command.ApplicationType.ToUserTypeEnum())
        {
            throw new BusinessException("LoginUser", "Tipo de usuário inválido para esta aplicação.");
        }

        try
        {
            var keycloakResponse = await RefreshTokenOrLogoutAsync(command.RefreshToken);
            user.MapRefreshToken(command, keycloakResponse);
        }
        catch (Exception)
        {
            await _sessionKeycloakService.LogoutAsync(new LogoutKeycloakRequest
            {
                RefreshToken = command.RefreshToken,
            });

            throw new UnauthorizedException("RefreshToken", "Sessão expirada. Faça login novamente.");
        }
    }

    private async Task<SessiongKeycloakResponse> RefreshTokenOrLogoutAsync(string refreshToken)
    {
        var keycloakResponse = await _refreshUserTokenKeycloakService.RefreshTokenAsync(refreshToken);

        if (keycloakResponse == null || string.IsNullOrEmpty(keycloakResponse.AccessToken))
        {
            await _sessionKeycloakService.LogoutAsync(new LogoutKeycloakRequest
            {
                RefreshToken = refreshToken
            });
        }

        return keycloakResponse;
    }
}