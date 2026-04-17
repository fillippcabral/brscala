using Newtonsoft.Json;

namespace Branef.BRPlantao.Integration.Keycloak.Dtos;

public record UserKeycloakDTO
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("userName")]
    public string Username { get; set; } = string.Empty;

    [JsonProperty("firstName")]
    public string FirstName { get; set; } = string.Empty;

    [JsonProperty("lastName")]
    public string LastName { get; set; } = string.Empty;

    [JsonProperty("email")]
    public string Email { get; set; } = string.Empty;

    [JsonProperty("emailVerified")]
    public bool EmailVerified { get; set; }

    [JsonProperty("attributes")]
    public Dictionary<string, string[]>? Attributes { get; set; }
}
