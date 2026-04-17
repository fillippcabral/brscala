using Branef.BRPlantao.Integration.Abstractions;
using Branef.BRPlantao.Integration.Extensions;
using Branef.BRPlantao.SharedKernel.Configurations;
using Flurl.Http;
using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Integration.Keycloak.Services;

public interface IVerifyUserEmailKeycloakService
{
    Task VerifyEmailAsync(string userId);
}

public class VerifyUserEmailKeycloakService : AbstractVirtualClient, IVerifyUserEmailKeycloakService
{
    private readonly KeycloakSettings _keycloakSettings;
    private readonly IAuthKeycloakService _authKeycloakService;
    private string _accessToken = string.Empty;
    private DateTime? _accessTokenExpirationDate;

    public VerifyUserEmailKeycloakService(
        IOptions<KeycloakSettings> options,
        IAuthKeycloakService authKeycloakService) : base(options.Value.SSO_URL)
    {
        _client.WithHeader("Content-Type", "application/json");
        _keycloakSettings = options.Value;
        _authKeycloakService = authKeycloakService;
    }

    public async Task VerifyEmailAsync(string userId)
    {
        try
        {
            var (accessToken, accessTokenExpirationDate) = await _authKeycloakService.Authenticate(_accessToken, _accessTokenExpirationDate, _client);
            _accessToken = accessToken;
            _accessTokenExpirationDate = accessTokenExpirationDate;

            var verifyEmailRequest = new VerifyEmailKeycloakRequest
            {
                EmailVerified = true
            };

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };

            var serializedRequest = JsonSerializer.Serialize(verifyEmailRequest, options);
            var body = new StringContent(serializedRequest, Encoding.UTF8, "application/json");

            await _client.Request()
                .AppendPathSegments($"admin/realms/{_keycloakSettings.Realm}/users/{userId}")
                .WithHeaders(_client.Headers)
                .PutAsync(body)
                .ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            var excecao = FlurlHttpExceptionExtension.MapException(ex, "KeycloakClient");
            throw excecao;
        }
    }
}

public record VerifyEmailKeycloakRequest
{
    [JsonPropertyName("emailVerified")]
    public bool EmailVerified { get; set; }
}