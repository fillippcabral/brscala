using Branef.BRPlantao.Infrastructure;
using Conecti.LogSystem;
using System.Diagnostics;

var isService = !(Debugger.IsAttached || args.Contains("--console"));

var builder = Host.CreateDefaultBuilder(args);

builder.ConfigureServices((hostContext, services) =>
{
    Console.WriteLine("Ambiente: " + hostContext.HostingEnvironment.EnvironmentName);
    services.Configure<HostOptions>(option =>
    {
        option.ShutdownTimeout = System.TimeSpan.FromSeconds(5 * 60);
    });
    services.AddOptions();
    BranefSafetyContainer.Install(hostContext.Configuration, services);
});

builder.UseLog(isService ? "Safety Worker" : "Safety Worker - Console");

IHost host = (isService ? builder : builder.UseConsoleLifetime()).Build();

await host.RunAsync();
