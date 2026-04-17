using Branef.BRPlantao.Integration.Abstractions;
using Branef.BRPlantao.Integration.Extensions;
using Branef.BRPlantao.SharedKernel.Configurations;
using Flurl.Http;
using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Integration.Keycloak.Services;

public interface IResetUserPasswordKeycloakService
{
    Task ResetPasswordAsync(ResetUserPasswordKeycloakRequest request);
}

public class ResetUserPasswordKeycloakService : AbstractVirtualClient, IResetUserPasswordKeycloakService
{
    private readonly KeycloakSettings _keycloakSettings;
    private readonly IAuthKeycloakService _authKeycloakService;
    private string _accessToken = string.Empty;
    private DateTime? _accessTokenExpirationDate;

    public ResetUserPasswordKeycloakService(
        IOptions<KeycloakSettings> options,
        IAuthKeycloakService authKeycloakService) : base(options.Value.SSO_URL)
    {
        _client.WithHeader("Content-Type", "application/json");
        _keycloakSettings = options.Value;
        _authKeycloakService = authKeycloakService;
    }

    public async Task ResetPasswordAsync(ResetUserPasswordKeycloakRequest request)
    {
        try
        {
            var (accessToken, accessTokenExpirationDate) = await _authKeycloakService.Authenticate(_accessToken, _accessTokenExpirationDate, _client);
            _accessToken = accessToken;
            _accessTokenExpirationDate = accessTokenExpirationDate;

            var resetPasswordRequest = new ResetPasswordKeycloakRequest
            {
                Type = "password",
                Value = request.NewPassword,
                Temporary = false
            };

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };

            var resetPasswordBody = JsonSerializer.Serialize(resetPasswordRequest, options);
            var resetPasswordContent = new StringContent(resetPasswordBody, Encoding.UTF8, "application/json");

            await _client.Request()
                .AppendPathSegments($"admin/realms/{_keycloakSettings.Realm}/users/{request.UserId}/reset-password")
                .WithHeaders(_client.Headers)
                .PutAsync(resetPasswordContent)
                .ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            var excecao = FlurlHttpExceptionExtension.MapException(ex, "KeycloakClient");
            throw excecao;
        }
    }
}

public record ResetUserPasswordKeycloakRequest
{
    public string UserId { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}
