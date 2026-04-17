namespace Branef.BRPlantao.SharedKernel.Configurations;

public record KeycloakSettings
{
    public string AuthorityUrl { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public bool RequireHttps { get; set; }
    public bool ValidateAudience { get; set; }
    public bool ValidateIssuer { get; set; }
    public bool ValidateLifetime { get; set; }
    public int ClockSkew { get; set; }
    public string Realm { get; set; } = string.Empty;
    public string SSO_URL { get; set; } = string.Empty;
}
