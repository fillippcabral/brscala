using Branef.BRPlantao.Integration.Abstractions;
using Branef.BRPlantao.Integration.Extensions;
using Branef.BRPlantao.SharedKernel.Configurations;
using Flurl.Http;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Text;

namespace Branef.BRPlantao.Integration.Keycloak.Services;

public interface IUpdateUserKeycloakService
{
    Task UpdateUserAsync(string keycloakUserId, UpdateUserKeycloakRequest request);
}

public class UpdateUserKeycloakService : AbstractVirtualClient, IUpdateUserKeycloakService
{
    private readonly KeycloakSettings _keycloakSettings;
    private readonly IAuthKeycloakService _authKeycloakService;
    private string _accessToken = string.Empty;
    private DateTime? _accessTokenExpirationDate;

    public UpdateUserKeycloakService(
        IOptions<KeycloakSettings> options,
        IAuthKeycloakService authKeycloakService) : base(options.Value.SSO_URL)
    {
        _client.WithHeader("Content-Type", "application/json");
        _keycloakSettings = options.Value;
        _authKeycloakService = authKeycloakService;
    }

    public async Task UpdateUserAsync(string keycloakUserId, UpdateUserKeycloakRequest request)
    {
        try
        {
            var (accessToken, accessTokenExpirationDate) = await _authKeycloakService.Authenticate(_accessToken, _accessTokenExpirationDate, _client);
            _accessToken = accessToken;
            _accessTokenExpirationDate = accessTokenExpirationDate;

            var responseString = await _client.Request()
                .AppendPathSegments($"admin/realms/{_keycloakSettings.Realm}/users/{keycloakUserId}")
                .WithHeaders(_client.Headers)
                .GetStringAsync()
                .ConfigureAwait(false);

            var currentUser = JsonConvert.DeserializeObject<KeycloakUserRepresentation>(responseString)
                ?? new KeycloakUserRepresentation();

            if (!string.IsNullOrWhiteSpace(request.FirstName))
                currentUser.FirstName = request.FirstName;

            if (!string.IsNullOrWhiteSpace(request.LastName))
                currentUser.LastName = request.LastName;

            if (!string.IsNullOrWhiteSpace(request.Email))
                currentUser.Email = request.Email;

            currentUser.Enabled = request.Enabled ?? currentUser.Enabled;

            var settings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            };
            var serializedRequest = JsonConvert.SerializeObject(currentUser, settings);
            var body = new StringContent(serializedRequest, Encoding.UTF8, "application/json");

            await _client.Request()
                .AppendPathSegments($"admin/realms/{_keycloakSettings.Realm}/users/{keycloakUserId}")
                .WithHeaders(_client.Headers)
                .PutAsync(body)
                .ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            var excecao = FlurlHttpExceptionExtension.MapException(ex, "UpdateUserKeycloak");
            throw excecao;
        }
    }
}

public class UpdateUserKeycloakRequest
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public bool? Enabled { get; set; }

    public static UpdateUserKeycloakRequest FromFullName(string fullName)
    {
        var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return new UpdateUserKeycloakRequest
        {
            FirstName = parts[0],
            LastName = parts.Length > 1 ? string.Join(' ', parts.Skip(1)) : string.Empty
        };
    }
}
