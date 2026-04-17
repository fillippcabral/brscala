using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;

namespace Branef.BRPlantao.API.Extensions;

public static class KeycloakSwaggerExtension
{
    public static IServiceCollection AddKeycloakSwagger(this IServiceCollection services, IConfiguration configuration, string title)
    {
        services.ConfigureOptions<ConfigureSwaggerOptions>();
        
        services.AddSwaggerGen(delegate (SwaggerGenOptions options)
        {
            options.SchemaFilter<SwaggerExcludeFilter>();
            options.OperationFilter<SwaggerVersionOperationFilter>();

            options.CustomSchemaIds(type => type.FullName?.Replace('+', '-') ?? type.Name);

            // Inclui comentários XML na documentação do Swagger
            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath);
            }

            options.AddSecurityDefinition("Keycloak", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.OAuth2,
                Flows = new OpenApiOAuthFlows
                {
                    Implicit = new OpenApiOAuthFlow
                    {
                        AuthorizationUrl = new Uri(configuration["KeycloakSettings:AuthorizationUrl"]!),
                        Scopes = new Dictionary<string, string>
                            {
                                {"openid", "openid" },
                                {"profile", "profile" }
                            }
                    }
                }

            });

            var securityRequirements = new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Id = "Keycloak",
                                Type = ReferenceType.SecurityScheme
                            },
                            In = ParameterLocation.Header,
                            Name = "Bearer",
                            Scheme = "Bearer"
                        },
                        new List<string>()
                    }
                };

            options.AddSecurityRequirement(securityRequirements);
        });

        return services;
    }
    
    public static void ConfigureSwaggerDocs(this IApplicationBuilder app, IConfiguration configuration, string title)
    {
        var apiVersionDescriptionProvider = app.ApplicationServices.GetRequiredService<IApiVersionDescriptionProvider>();
        
        app.UseSwaggerUI(options =>
        {
            // Gera documentação Swagger para cada versão da API
            foreach (var description in apiVersionDescriptionProvider.ApiVersionDescriptions)
            {
                var version = description.ApiVersion.ToString();
                var name = description.GroupName;
                options.SwaggerEndpoint(
                    $"/swagger/{name}/swagger.json",
                    $"{title} {name.ToUpperInvariant()}");
            }
        });
    }

}

public class IgnoreInSwagger : Attribute { }

public class SwaggerExcludeFilter : ISchemaFilter
{
    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        if (schema.Properties == null || context.Type == null) return;

        var excludedProperties = context.Type.GetProperties()
            .Where(prop => prop.GetCustomAttribute<IgnoreInSwagger>() is not null);

        foreach (var prop in excludedProperties)
        {
            var propertyName = prop.Name.ToLower();

            if (schema.Properties.ContainsKey(propertyName))
            {
                schema.Properties.Remove(propertyName);
            }
        }
    }
}
