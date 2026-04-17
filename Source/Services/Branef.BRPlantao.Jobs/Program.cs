using Branef.BRPlantao.Infrastructure;
using Branef.BRPlantao.Jobs;
using NLog.Extensions.Logging;
using System.Diagnostics;

var isService = !(Debugger.IsAttached || args.Contains("--console"));
var builder = Host.CreateDefaultBuilder(args);

builder.ConfigureAppConfiguration((hostingContext, config) =>
{
    var currentEnvironment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
                          ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
                          ?? hostingContext.HostingEnvironment.EnvironmentName;

    config.SetBasePath(AppContext.BaseDirectory);
    config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
          .AddJsonFile($"appsettings.{currentEnvironment}.json", optional: true, reloadOnChange: true);
    config.AddEnvironmentVariables();

    if (args != null)
        config.AddCommandLine(args);
});

builder.ConfigureServices((hostContext, services) =>
{
    services.Configure<HostOptions>(option =>
    {
        option.ShutdownTimeout = TimeSpan.FromSeconds(5 * 60);
    });
    services.AddOptions();
    BranefJobsContainer.Install(hostContext.Configuration, services);
    services.AddHangfireServer(hostContext.Configuration);
    services.RegisterJobs();
}).ConfigureLogging(logging =>
{
    logging.ClearProviders();
    logging.SetMinimumLevel(LogLevel.Trace);
    logging.AddNLog();
});

if (isService)
    builder.UseWindowsService();

IHost host = (isService ? builder : builder.UseConsoleLifetime()).Build();
using (var scope = host.Services.CreateScope())
    HangfireJobRegistry.RegisterAllRecurringJobs(scope.ServiceProvider);
await host.RunAsync();