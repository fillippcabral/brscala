using Branef.BRPlantao.Integration.Abstractions;
using Branef.BRPlantao.Integration.Extensions;
using Branef.BRPlantao.SharedKernel.Configurations;
using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;

namespace Branef.BRPlantao.Integration.Keycloak.Services;

public interface IRefreshUserTokenKeycloakService
{
    Task<SessiongKeycloakResponse?> RefreshTokenAsync(string refreshToken);
}

public class RefreshUserTokenKeycloakService(IOptions<KeycloakSettings> options) : AbstractVirtualClient(options.Value.SSO_URL), IRefreshUserTokenKeycloakService
{
    private readonly KeycloakSettings _keycloakSettings = options.Value;

    public async Task<SessiongKeycloakResponse?> RefreshTokenAsync(string refreshToken)
    {
        try
        {
            var postData = new Dictionary<string, string>
            {
                { "client_id", _keycloakSettings.ClientId },
                { "grant_type", "refresh_token" },
                { "refresh_token", refreshToken }
            };

            if (!string.IsNullOrEmpty(_keycloakSettings.ClientSecret))
            {
                postData.Add("client_secret", _keycloakSettings.ClientSecret);
            }

            using var httpContent = new FormUrlEncodedContent(postData);
            var response = await PostAsync<SessiongKeycloakResponse>($"realms/{_keycloakSettings.Realm}/protocol/openid-connect/token", httpContent);

            if (!string.IsNullOrEmpty(response?.AccessToken))
            {
                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(response.AccessToken);
                var userType = jwt.Claims.FirstOrDefault(c => c.Type == "user_application_type")?.Value;
                response = response with { Usertype = userType ?? string.Empty };
            }

            return response;
        }
        catch (Exception ex)
        {
            var excecao = FlurlHttpExceptionExtension.MapException(ex, "RefreshTokenKeycloak");
            throw excecao;
        }
    }
}