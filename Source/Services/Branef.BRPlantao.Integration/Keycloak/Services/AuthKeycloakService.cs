using Branef.BRPlantao.Integration.Abstractions;
using Branef.BRPlantao.Integration.Extensions;
using Branef.BRPlantao.SharedKernel.Configurations;
using Flurl.Http;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Branef.BRPlantao.Integration.Keycloak.Services;

public interface IAuthKeycloakService
{
    Task<(string accessToken, DateTime? accessTokenExpirationDate)> Authenticate(string accessToken, DateTime? accessTokenExpirationDate, IFlurlClient? client = null);
}

public class AuthKeycloakService : AbstractVirtualClient, IAuthKeycloakService
{
    private readonly KeycloakSettings _keycloakSettings;

    public AuthKeycloakService(IOptions<KeycloakSettings> options) : base(options.Value.SSO_URL)
    {
        _keycloakSettings = options.Value;
    }

    private async Task<AuthKeycloakServiceResponse> Authenticate()
    {
        try
        {
            var postData = new Dictionary<string, string>
            {
                { "client_id", _keycloakSettings.ClientId },
                { "client_secret", _keycloakSettings.ClientSecret },
                { "grant_type", "client_credentials" },
            };

            using var httpContent = new FormUrlEncodedContent(postData);
            return await PostAsync<AuthKeycloakServiceResponse>($"realms/{_keycloakSettings.Realm}/protocol/openid-connect/token", httpContent);
        }
        catch (Exception ex)
        {
            var excecao = FlurlHttpExceptionExtension.MapException(ex, "Authenticate");
            throw excecao;
        }
    }

    public async Task<(string accessToken, DateTime? accessTokenExpirationDate)> Authenticate(string accessToken, DateTime? accessTokenExpirationDate, IFlurlClient? client = null)
    {
        var tokenExpirado = accessTokenExpirationDate.HasValue && accessTokenExpirationDate.Value <= DateTime.Now;

        if (string.IsNullOrEmpty(accessToken) || tokenExpirado)
        {
            var acessTokenResult = await Authenticate();
            accessToken = acessTokenResult.AccessToken;
            accessTokenExpirationDate = DateTime.Now.AddSeconds(acessTokenResult.ExpiresIn - 30);
        }

        var targetClient = client ?? _client;
        targetClient.WithOAuthBearerToken(accessToken);
        
        return (accessToken, accessTokenExpirationDate);
    }
}

public record AuthKeycloakServiceResponse
{
    [JsonProperty("access_token")]
    public string AccessToken { get; set; } = string.Empty;

    [JsonProperty("expires_in")]
    public int ExpiresIn { get; set; }

    [JsonProperty("refresh_expires_in")]
    public int RefreshExpiresIn { get; set; }

    [JsonProperty("token_type")]
    public string TokenType { get; set; } = string.Empty;

    [JsonProperty("not-before-policy")]
    public int NotBeforePolicy { get; set; }

    [JsonProperty("scope")]
    public string Scope { get; set; } = string.Empty;
}
