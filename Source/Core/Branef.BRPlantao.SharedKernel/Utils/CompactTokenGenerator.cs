using Branef.BRPlantao.SharedKernel.Configurations;
using Conecti.Common.Exceptions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Branef.BRPlantao.SharedKernel.Utils;

public interface ICompactTokenGenerator
{
    string Generate(string email, string id, string applicationtype);
    (string Email, string Id) Read(string tokenBase64);
}

public class CompactTokenGenerator(IOptions<CompactTokenSettings> config) : ICompactTokenGenerator
{
    private readonly CompactTokenSettings _config = config.Value;

    public string Generate(string email, string id, string applicationtype)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_config.SecretKey);

        var claims = new[]
        {
            new Claim("email", email),
            new Claim("application-type", applicationtype),
            new Claim("id", id)
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256),
            Expires = DateTime.UtcNow.AddHours(1),
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        var tokenCriado = tokenHandler.WriteToken(token);
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(tokenCriado));
    }

    public (string Email, string Id) Read(string tokenBase64)
    {
        try
        {
            var tokenString = Encoding.UTF8.GetString(Convert.FromBase64String(tokenBase64));
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_config.SecretKey);

            tokenHandler.ValidateToken(tokenString, new TokenValidationParameters
            {
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            var jwtToken = (JwtSecurityToken)validatedToken;

            var email = jwtToken.Claims.FirstOrDefault(x => x.Type == "email")?.Value;
            var id = jwtToken.Claims.FirstOrDefault(x => x.Type == "id")?.Value;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(id))
                throw new BusinessException("Token", "Token não contém dados válidos.");

            return (email, id);
        }
        catch (SecurityTokenExpiredException)
        {
            throw new BusinessException("Token", "Token expirado.");
        }
        catch (Exception)
        {
            throw new BusinessException("Token", "Token inválido.");
        }
    }
}
