using Branef.BRPlantao.Integration.Abstractions;
using Branef.BRPlantao.Integration.Extensions;
using Branef.BRPlantao.SharedKernel.Configurations;
using Flurl.Http;
using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Integration.Keycloak.Services;

public interface ICreateUserKeycloakService
{
    Task<string> CreateAsync(CreateUserKeycloakRequest request);
}

public class CreateUserKeycloakService : AbstractVirtualClient, ICreateUserKeycloakService
{
    private readonly KeycloakSettings _keycloakSettings;
    private readonly IAuthKeycloakService _authKeycloakService;
    private readonly ISearchUserKeycloakByEmailService _searchUserKeycloakByEmailService;
    private string _accessToken = string.Empty;
    private DateTime? _accessTokenExpirationDate;

    public CreateUserKeycloakService(
        IOptions<KeycloakSettings> options, 
        IAuthKeycloakService authKeycloakService,
        ISearchUserKeycloakByEmailService searchUserKeycloakByEmailService) : base(options.Value.SSO_URL)
    {
        _client.WithHeader("Content-Type", "application/json");
        _keycloakSettings = options.Value;
        _authKeycloakService = authKeycloakService;
        _searchUserKeycloakByEmailService = searchUserKeycloakByEmailService;
    }

    public async Task<string> CreateAsync(CreateUserKeycloakRequest request)
    {
        try
        {
            var (accessToken, accessTokenExpirationDate) = await _authKeycloakService.Authenticate(_accessToken, _accessTokenExpirationDate, _client);
            _accessToken = accessToken;
            _accessTokenExpirationDate = accessTokenExpirationDate;

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };

            var serializesRequest = JsonSerializer.Serialize(request, options);
            var body = new StringContent(serializesRequest, Encoding.UTF8, "application/json");

            await PostAsync<HttpResponseMessage>($"admin/realms/{_keycloakSettings.Realm}/users", body);

            var query = new SearchUserKeycloakByEmailQuery()
            {
                Email = request.Email
            };

            var result = await _searchUserKeycloakByEmailService.SearchUserByEmailAsync(query);

            var resetPasswordRequest = new ResetPasswordKeycloakRequest
            {
                Type = "password",
                Value = request.Password,
                Temporary = false
            };

            var resetPasswordOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };

            var resetPasswordBody = JsonSerializer.Serialize(resetPasswordRequest, resetPasswordOptions);
            var resetPasswordContent = new StringContent(resetPasswordBody, Encoding.UTF8, "application/json");

            await _client.Request()
                .AppendPathSegments($"admin/realms/{_keycloakSettings.Realm}/users/{result!.Id}/reset-password")
                .WithHeaders(_client.Headers)
                .PutAsync(resetPasswordContent)
                .ConfigureAwait(false);

            return result!.Id;
        }
        catch (Exception ex)
        {
            var excecao = FlurlHttpExceptionExtension.MapException(ex, "KeycloakClient");
            throw excecao;
        }
    }
}

public record CreateUserKeycloakRequest
{
    [JsonPropertyName("createdTimestamp")]
    public long CreatedTimestamp { get; set; }

    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;

    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;

    [JsonPropertyName("totp")]
    public bool Totp { get; set; } = false;

    [JsonPropertyName("emailVerified")]
    public bool EmailVerified { get; set; } = true;

    [JsonPropertyName("firstName")]
    public string FirstName { get; set; } = string.Empty;

    [JsonPropertyName("lastName")]
    public string LastName { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("attributes")]
    public Dictionary<string, string[]> Attributes { get; set; } = new Dictionary<string, string[]>();

    [JsonPropertyName("disableableCredentialTypes")]
    public List<string> DisableableCredentialTypes { get; set; } = new List<string>();

    [JsonPropertyName("requiredActions")]
    public List<string> RequiredActions { get; set; } = new List<string>();

    [JsonPropertyName("notBefore")]
    public int NotBefore { get; set; }

    [JsonPropertyName("access")]
    public CreateUserAccessKeycloakRequest Access { get; set; } = new CreateUserAccessKeycloakRequest();

    [JsonPropertyName("realmRoles")]
    public IEnumerable<string> RealmRoles { get; set; } = new List<string>();

    [JsonIgnore]
    public string Password { get; set; } = string.Empty;
}

public record CreateUserAccessKeycloakRequest
{
    [JsonPropertyName("manageGroupMembership")]
    public bool ManageGroupMembership { get; set; } = false;

    [JsonPropertyName("view")]
    public bool View { get; set; } = true;

    [JsonPropertyName("mapRoles")]
    public bool MapRoles { get; set; } = false;

    [JsonPropertyName("impersonate")]
    public bool Impersonate { get; set; } = false;

    [JsonPropertyName("manage")]
    public bool Manage { get; set; } = false;
}

public record ResetPasswordKeycloakRequest
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("value")]
    public string Value { get; set; } = string.Empty;

    [JsonPropertyName("temporary")]
    public bool Temporary { get; set; } = true;
}


 