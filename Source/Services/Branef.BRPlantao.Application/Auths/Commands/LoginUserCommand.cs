using Branef.BRPlantao.Application.Auths.Requests;
using Branef.BRPlantao.Domain.Users.Enums;
using Conecti.Cqrs.Commands;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Auths.Commands;

public record LoginUserRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public record LoginUserCommand : BaseAuthRequest, ICommand
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    [JsonIgnore]
    public UserTypeEnum UserType { get; set; }

    [JsonIgnore]
    public string Id { get; set; } = string.Empty;

    [JsonIgnore]
    public string Name { get; set; } = string.Empty;

    [JsonIgnore]
    public bool Active { get; set; }

    [JsonIgnore]
    public string AccessToken { get; set; } = string.Empty;

    [JsonIgnore]
    public string RefreshToken { get; set; } = string.Empty;

    [JsonIgnore]
    public DateTime? ExpiresIn { get; set; }

    [JsonIgnore]
    public string SessionId { get; set; } = string.Empty;

    [JsonIgnore]
    public bool IsFirstAccess { get; set; }

    [JsonIgnore]
    public bool EmailVerified { get; set; }

    [JsonIgnore]
    public string? ProfilePictureUrl { get; set; } = string.Empty;
}