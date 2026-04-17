using Branef.BRPlantao.Integration.Abstractions;
using Branef.BRPlantao.Integration.Extensions;
using Branef.BRPlantao.Integration.Keycloak.Dtos;
using Branef.BRPlantao.SharedKernel.Configurations;
using Flurl.Http;
using Microsoft.Extensions.Options;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Integration.Keycloak.Services;

public interface ISearchUserKeycloakByEmailService
{
    Task<UserKeycloakDTO?> SearchUserByEmailAsync(SearchUserKeycloakByEmailQuery request);
}

public class SearchUserKeycloakByEmailService : AbstractVirtualClient, ISearchUserKeycloakByEmailService
{
    private readonly KeycloakSettings _keycloakSettings;
    private readonly IAuthKeycloakService _authKeycloakService;
    private string _accessToken = string.Empty;
    private DateTime? _accessTokenExpirationDate;

    public SearchUserKeycloakByEmailService(IOptions<KeycloakSettings> options, IAuthKeycloakService authKeycloakService) : base(options.Value.SSO_URL)
    {
        _client.WithHeader("Content-Type", "application/json");
        _keycloakSettings = options.Value;
        _authKeycloakService = authKeycloakService;
    }

    private async Task Authenticate()
    {
        var (accessToken, accessTokenExpirationDate) = await _authKeycloakService.Authenticate(_accessToken, _accessTokenExpirationDate, _client);
        _accessToken = accessToken;
        _accessTokenExpirationDate = accessTokenExpirationDate;
    }

    public async Task<UserKeycloakDTO?> SearchUserByEmailAsync(SearchUserKeycloakByEmailQuery query)
    {
        try
        {
            await Authenticate();
            var resultado = await GetAsync<IEnumerable<UserKeycloakDTO>>(
                       $"admin/realms/{_keycloakSettings.Realm}/users", new { email = query.Email });

            return resultado.FirstOrDefault();
        }
        catch (Exception ex)
        {
            var excecao = FlurlHttpExceptionExtension.MapException(ex, "KeycloakClient");
            throw excecao;
        }
    }
}

public record SearchUserKeycloakByEmailQuery
{
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;
}
