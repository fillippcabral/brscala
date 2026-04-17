using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace Branef.BRPlantao.API.Extensions;

public static class KeycloakAuthorizationExtension
{
    public static void AddAuth(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.Audience = configuration["Authentication:Audience"];
            var metadataAddress = configuration["Authentication:MetadataAddress"];
            options.MetadataAddress = metadataAddress;

            var isLocalhost = !string.IsNullOrEmpty(metadataAddress) &&
                             (metadataAddress.StartsWith("http://localhost", StringComparison.OrdinalIgnoreCase) ||
                              metadataAddress.StartsWith("http://127.0.0.1", StringComparison.OrdinalIgnoreCase));

            options.RequireHttpsMetadata = !isLocalhost && !environment.IsDevelopment();

            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidAudience = configuration["Authentication:Audience"],
                ValidIssuer = configuration["Authentication:ValidIssuer"]
            };
        });
    }
}
