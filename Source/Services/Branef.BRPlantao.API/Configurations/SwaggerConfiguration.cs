using Branef.BRPlantao.API.Extensions;
using Conecti.Common.AppSettings;
using Microsoft.OpenApi.Models;

namespace Branef.BRPlantao.API.Configurations;

public static class SwaggerConfiguration
{
    public static IServiceCollection AddSwaggerConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddEndpointsApiExplorer();
        services.AddKeycloakSwagger(configuration, "BR Plantão - API");

        return services;
    }

    public static IApplicationBuilder UseSwaggerConfiguration(this IApplicationBuilder app, IConfiguration configuration, IWebHostEnvironment environment)
    {
        if (environment.IsProduction())
            return app;

        var url = configuration.AppSettings("ApiUrl");

        app.UseSwagger(c =>
        {
            if (!string.IsNullOrEmpty(url))
            {
                c.PreSerializeFilters.Add((swagger, httpReq) =>
                {
                    swagger.Servers =
                    [
                        new OpenApiServer { Url = url }
                    ];
                });
            }
        });

        //TO DO: Revisar essa parte depois para usar o KeycloakSwagger 
        //app.ConfigureSwaggerDocs(configuration, "BR Plantão - API");
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("./v1/swagger.json", "BR Plantão - API v1");
        });
        return app;
    }
}
