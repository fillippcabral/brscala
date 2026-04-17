using Branef.BRPlantao.Application.Auths.Requests;
using Branef.BRPlantao.Domain.Users.Enums;
using Conecti.Cqrs.Commands;
using System.IdentityModel.Tokens.Jwt;

namespace Branef.BRPlantao.Application.Auths.Commands;

public record RefreshTokenRequest
{
    public string RefreshToken { get; set; } = string.Empty;

    public string? GetUserAutenticatorId()
    {
        if (string.IsNullOrEmpty(RefreshToken))
            return null;

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(RefreshToken);

        return jwt.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;
    }
}

public record RefreshTokenCommand : BaseAuthRequest, ICommand
{
    public string? UserAutenticatorId { get; set; }
    public string RefreshToken { get; set; } = string.Empty;
    public UserTypeEnum UserType { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool Active { get; set; }
    public string AccessToken { get; set; } = string.Empty;
    public DateTime? ExpiresIn { get; set; }
    public string SessionId { get; set; } = string.Empty;
    public bool IsFirstAccess { get; set; }
    public bool EmailVerified { get; set; }
    public string? ProfilePictureUrl { get; set; } = string.Empty;
}