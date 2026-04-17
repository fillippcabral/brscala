using Branef.BRPlantao.Application.Auths.Commands;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Integration.Keycloak.Services;

namespace Branef.BRPlantao.Application.Auths.Extensions;

public static class RefreshTokenCommandExtensions
{
    public static RefreshTokenCommand MapRefreshToken(this User user, RefreshTokenCommand command, SessiongKeycloakResponse keycloak)
    {
        command.ExpiresIn = DateTime.UtcNow.AddSeconds(keycloak.ExpiresIn);
        command.AccessToken = keycloak.AccessToken;
        command.RefreshToken = keycloak.RefreshToken;
        command.SessionId = keycloak.SessionState;
        command.UserAutenticatorId = user.Id;
        command.Name = user.Name;
        command.Email = user.Email;
        command.Active = user.Active;
        command.IsFirstAccess = user.IsFirstAccess;
        command.EmailVerified = user.EmailVerified;
        command.UserType = user.UserType;
        command.ProfilePictureUrl = user.ProfilePictureUrl;

        return command;
    }
}
