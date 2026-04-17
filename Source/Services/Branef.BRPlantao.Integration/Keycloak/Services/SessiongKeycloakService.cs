using Branef.BRPlantao.Integration.Abstractions;
using Branef.BRPlantao.Integration.Extensions;
using Branef.BRPlantao.SharedKernel.Configurations;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;

namespace Branef.BRPlantao.Integration.Keycloak.Services;

public interface ISessiongKeycloakService
{
    Task<SessiongKeycloakResponse?> LoginAsync(LoginKeycloakRequest request);
    Task LogoutAsync(LogoutKeycloakRequest request);
}

public class SessiongKeycloakService(IOptions<KeycloakSettings> options) : AbstractVirtualClient(options.Value.SSO_URL), ISessiongKeycloakService
{
    private readonly KeycloakSettings _keycloakSettings = options.Value;

    public async Task<SessiongKeycloakResponse?> LoginAsync(LoginKeycloakRequest request)
    {
        try
        {
            var postData = new Dictionary<string, string>
            {
                { "client_id", _keycloakSettings.ClientId },
                { "grant_type", "password" },
                { "username", request.Username },
                { "password", request.Password }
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
            var excecao = FlurlHttpExceptionExtension.MapException(ex, "LoginKeycloak");
            throw excecao;
        }
    }

    public async Task LogoutAsync(LogoutKeycloakRequest request)
    {
        try
        {
            var postData = new Dictionary<string, string>
            {
                { "client_id", _keycloakSettings.ClientId },
                { "refresh_token", request.RefreshToken }
            };

            if (!string.IsNullOrEmpty(_keycloakSettings.ClientSecret))
            {
                postData.Add("client_secret", _keycloakSettings.ClientSecret);
            }

            using var httpContent = new FormUrlEncodedContent(postData);
            await PostAsync<object>($"realms/{_keycloakSettings.Realm}/protocol/openid-connect/logout", httpContent);
        }
        catch (Exception ex)
        {
            var excecao = FlurlHttpExceptionExtension.MapException(ex, "LogoutKeycloak");
            throw excecao;
        }
    }
}

public record LoginKeycloakRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public record LogoutKeycloakRequest
{
    public string RefreshToken { get; set; } = string.Empty;
}

public record SessiongKeycloakResponse
{
    [JsonProperty("access_token")]
    public string AccessToken { get; set; } = string.Empty;

    [JsonProperty("expires_in")]
    public int ExpiresIn { get; set; }

    [JsonProperty("refresh_expires_in")]
    public int RefreshExpiresIn { get; set; }

    [JsonProperty("refresh_token")]
    public string RefreshToken { get; set; } = string.Empty;

    [JsonProperty("token_type")]
    public string TokenType { get; set; } = string.Empty;

    [JsonProperty("not-before-policy")]
    public int NotBeforePolicy { get; set; }

    [JsonProperty("session_state")]
    public string SessionState { get; set; } = string.Empty;

    [JsonProperty("scope")]
    public string Scope { get; set; } = string.Empty;
    public string Usertype { get; init; } = string.Empty;
}