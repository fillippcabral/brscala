using Branef.BRPlantao.API.Configurations;
using Branef.BRPlantao.API.Extensions;
using Branef.BRPlantao.API.Helpers;
using Branef.BRPlantao.API.Middlewares;
using Branef.BRPlantao.Infrastructure;
using Branef.BRPlantao.Infrastructure.AuditLogs;
using Conecti.LogSystem;
using Conecti.Mvc;
using Conecti.Trace;
using System.Globalization;
using Hangfire;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;
var host = builder.Host;

CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.CurrentCulture = new CultureInfo("pt-BR");

builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.AddServerHeader = false;
});

host.UseLog("Branef.BRPlantao.API");

BranefBRPlantaoContainer.Install(configuration, services);

services.AddControllers().AddConecti();
services.AddHttpContextAccessor();

// Configuration
services.AddHangfireClient(configuration);
services.AddCorsPolicy(configuration, builder.Environment);
services.AddAuthorizationConfiguration(configuration, builder.Environment);
services.AddApiVersioningConfiguration();
services.AddHealthCheckConfiguration(configuration);
services.AddSwaggerConfiguration(configuration);
services.AddRateLimiting(configuration, builder.Environment);

services.AddScoped<ExceptionHandlingMiddleware>();
services.AddScoped<HandlerBackofficeAdminMiddleware>();

var app = builder.Build();
var env = app.Environment;

var httpContextAccessor = app.Services.GetRequiredService<IHttpContextAccessor>();
KeycloakJwtHelper.Configure(httpContextAccessor);

var scopeFactory = app.Services.GetRequiredService<IServiceScopeFactory>();
NHibernateAuditInterceptor.Initialize(scopeFactory, httpContextAccessor);

if (!env.IsDevelopment())
{
    app.UseHsts();
}

app.UseTrace();
app.UseHttpsRedirection();
app.UseRouting();
app.UseCorsPolicy();
app.UseRateLimiter();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.Use(async (context, next) =>
{
    context.Request.EnableBuffering();
    await next();
});

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<HandlerBackofficeAdminMiddleware>();

app.UseHangfireDashboardWithAuth();

app.MapHealthCheckEndpoints();
app.MapControllers().RequireRateLimiting("ApiPolicy");

app.UseSwaggerConfiguration(configuration, env);

app.Run();