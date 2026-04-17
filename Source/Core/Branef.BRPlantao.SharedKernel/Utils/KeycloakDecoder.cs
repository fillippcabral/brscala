using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.SharedKernel.Utils;

public static class KeycloakDecoder
{
    public static KeycloakTokenPayload? DecodeJwtPayload(IHttpContextAccessor contextAccessor)
    {
        string? authorizationHeader =
            contextAccessor.HttpContext?.Request?.Headers["Authorization"];

        string token = authorizationHeader.Substring("Bearer ".Length).Trim();
        if (token is null)
            return default;

        return DecodeJwtPayload(token);
    }

    public static KeycloakTokenPayload? DecodeJwtPayload(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        var jsonToken = handler.ReadToken(token) as JwtSecurityToken;
        var payload = jsonToken?.Payload.SerializeToJson();

        if (payload is null)
        {
            return default;
        }

        return JsonSerializer.Deserialize<KeycloakTokenPayload>(payload);
    }
}

public class KeycloakTokenPayload
{
    [JsonPropertyName("sub")]
    public string UserId { get; set; }

    [JsonPropertyName("user_application_type")]
    public string UserApplicationType { get; set; }
}
