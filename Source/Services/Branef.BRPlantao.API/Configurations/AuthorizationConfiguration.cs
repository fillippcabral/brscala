using Branef.BRPlantao.API.Extensions;

namespace Branef.BRPlantao.API.Configurations;

public static class AuthorizationConfiguration
{
    public static IServiceCollection AddAuthorizationConfiguration(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy("BranefPolicy", policy =>
            {
                policy.RequireAuthenticatedUser();
            });
        });

        services.AddAuth(configuration, environment);

        return services;
    }
}
