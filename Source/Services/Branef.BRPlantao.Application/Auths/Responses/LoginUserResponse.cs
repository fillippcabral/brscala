namespace Branef.BRPlantao.Application.Auths.Responses;

public record LoginUserResponse
{
    public AuthUserResponse? User { get; set; }
    public AuthTokensResponse? Tokens { get; set; }
    public string SesssionId { get; set; } = string.Empty;
}