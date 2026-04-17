using Branef.BRPlantao.Integration.Abstractions;
using Branef.BRPlantao.Integration.Extensions;
using Branef.BRPlantao.SharedKernel.Configurations;
using Flurl.Http;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Text;

namespace Branef.BRPlantao.Integration.Keycloak.Services;

public interface IUpdateUserAttributesKeycloakService
{
    Task UpdateAttributesAsync(string keycloakUserId, Dictionary<string, string[]> attributes);
}

public class UpdateUserAttributesKeycloakService : AbstractVirtualClient, IUpdateUserAttributesKeycloakService
{
    private readonly KeycloakSettings _keycloakSettings;
    private readonly IAuthKeycloakService _authKeycloakService;
    private string _accessToken = string.Empty;
    private DateTime? _accessTokenExpirationDate;

    public UpdateUserAttributesKeycloakService(
        IOptions<KeycloakSettings> options,
        IAuthKeycloakService authKeycloakService) : base(options.Value.SSO_URL)
    {
        _client.WithHeader("Content-Type", "application/json");
        _keycloakSettings = options.Value;
        _authKeycloakService = authKeycloakService;
    }

    public async Task UpdateAttributesAsync(string keycloakUserId, Dictionary<string, string[]> attributes)
    {
        try
        {
            var (accessToken, accessTokenExpirationDate) = await _authKeycloakService.Authenticate(_accessToken, _accessTokenExpirationDate, _client);
            _accessToken = accessToken;
            _accessTokenExpirationDate = accessTokenExpirationDate;

            // Buscar usuario como string e deserializar com Newtonsoft
            var responseString = await _client.Request()
                .AppendPathSegments($"admin/realms/{_keycloakSettings.Realm}/users/{keycloakUserId}")
                .WithHeaders(_client.Headers)
                .GetStringAsync()
                .ConfigureAwait(false);

            var currentUser = JsonConvert.DeserializeObject<KeycloakUserRepresentation>(responseString)
                ?? new KeycloakUserRepresentation();

            // Atualizar atributos
            currentUser.Attributes ??= new Dictionary<string, string[]>();
            foreach (var attr in attributes)
            {
                currentUser.Attributes[attr.Key] = attr.Value;
            }

            // Serializar e enviar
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
            var excecao = FlurlHttpExceptionExtension.MapException(ex, "UpdateUserAttributesKeycloak");
            throw excecao;
        }
    }
}

public class KeycloakUserRepresentation
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("username")]
    public string? Username { get; set; }

    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    [JsonProperty("lastName")]
    public string? LastName { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("emailVerified")]
    public bool? EmailVerified { get; set; }

    [JsonProperty("enabled")]
    public bool? Enabled { get; set; }

    [JsonProperty("attributes")]
    public Dictionary<string, string[]>? Attributes { get; set; }
}
