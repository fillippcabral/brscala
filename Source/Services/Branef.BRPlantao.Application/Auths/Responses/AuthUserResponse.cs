using Branef.BRPlantao.Domain.Users.Enums;

namespace Branef.BRPlantao.Application.Auths.Responses;

public record AuthUserResponse
{
    public string Id { get; set; } = string.Empty;
    public UserTypeEnum UserType { get; set; }
    public string UserTypeDescription { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool Active { get; set; }
    public bool IsFirstAccess { get; set; }
    public bool EmailVerified { get; set; }
    public string? ProfilePictureUrl { get; set; } = string.Empty;
}

public record AuthTokensResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime? ExpiresIn { get; set; }
}