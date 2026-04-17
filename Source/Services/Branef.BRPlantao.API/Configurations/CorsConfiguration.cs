namespace Branef.BRPlantao.API.Configurations;

public static class CorsConfiguration
{
    public const string PolicyName = "BranefPolicy";

    public static IServiceCollection AddCorsPolicy(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
    {
        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
        var isProduction = environment.IsProduction();

        services.AddCors(options => options.AddPolicy(PolicyName, policyBuilder =>
        {
            if (!isProduction)
            {
                // Development, Test, Staging - aceita qualquer origem
                policyBuilder
                    .SetIsOriginAllowed(_ => true)
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials();
            }
            else if (allowedOrigins.Length > 0)
            {
                // Production com origens configuradas
                policyBuilder
                    .WithOrigins(allowedOrigins)
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials();
            }
            else
            {
                // Production sem origens configuradas - bloqueia tudo
                policyBuilder
                    .WithOrigins([])
                    .AllowAnyMethod()
                    .AllowAnyHeader();
            }
        }));

        return services;
    }

    public static IApplicationBuilder UseCorsPolicy(this IApplicationBuilder app)
    {
        return app.UseCors(PolicyName);
    }
}
