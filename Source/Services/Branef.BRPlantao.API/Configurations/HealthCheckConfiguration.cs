using Branef.BRPlantao.SharedKernel.Constants;
using Conecti.Data.ConnectionStrings;

namespace Branef.BRPlantao.API.Configurations;

public static class HealthCheckConfiguration
{
    public static IServiceCollection AddHealthCheckConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.ConnectionString(GlobalConstants.DefaultConnectionStringName);

        services.AddHealthChecks()
            .AddSqlServer(
                connectionString?.ConnectionString ?? string.Empty,
                name: "sqlserver",
                tags: ["db", "sql", "sqlserver"]);

        return services;
    }

    public static IEndpointRouteBuilder MapHealthCheckEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapHealthChecks("/health").RequireRateLimiting("HealthCheckPolicy");

        return endpoints;
    }
}
