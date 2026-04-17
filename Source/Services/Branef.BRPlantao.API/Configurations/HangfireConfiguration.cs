using Branef.BRPlantao.SharedKernel.Constants;
using Conecti.Data.ConnectionStrings;
using Hangfire;
using Hangfire.Dashboard;

namespace Branef.BRPlantao.API.Configurations;

public static class HangfireConfiguration
{
    public static IServiceCollection AddHangfireClient(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.ConnectionString(GlobalConstants.DefaultConnectionStringName)?.ConnectionString
            ?? throw new InvalidOperationException("Connection string não configurada para o Hangfire.");

        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSqlServerStorage(connectionString));

        services.AddAuthentication()
            .AddCookie("HangfireCookieScheme", options =>
            {
                options.Cookie.Name = "Hangfire.Auth";
                options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
            });

        return services;
    }

    public static WebApplication UseHangfireDashboardWithAuth(this WebApplication app)
    {
        app.UseHangfireSafeRedirect();

        app.UseHangfireDashboard("/hangfire", new DashboardOptions
        {
            Authorization = [new HangfireAuthorizationFilter()],
            DashboardTitle = "BRPlantao - Jobs"
        });

        app.MapHangfireAuthEndpoints();

        NavigationMenu.Items.Add(_ => new MenuItem("Logout", "/logout-hangfire"));

        return app;
    }
}
