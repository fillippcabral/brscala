using Branef.BRPlantao.Application.Reports.Contracts;
using Branef.BRPlantao.Jobs.Jobs;
using Branef.BRPlantao.Jobs.Jobs.Interfaces;
using Branef.BRPlantao.SharedKernel.Constants;
using Conecti.Data.ConnectionStrings;
using Hangfire;
using Hangfire.Console;
using Hangfire.SqlServer;
using Microsoft.Extensions.Options;
using System.Reflection;

namespace Branef.BRPlantao.Jobs;

internal static class HangfireInstaller
{
    internal static void AddHangfireServer(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.ConnectionString(GlobalConstants.DefaultConnectionStringName)?.ConnectionString
            ?? throw new InvalidOperationException("Connection string não configurada para o Hangfire.");

        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSqlServerStorage(
                connectionString,
                new SqlServerStorageOptions
                {
                    CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                    SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                    QueuePollInterval = TimeSpan.Zero,
                    UseRecommendedIsolationLevel = true,
                    DisableGlobalLocks = true
                })
            .UseConsole());

        GlobalJobFilters.Filters.Add(new AutomaticRetryAttribute { Attempts = 0 });

        services.AddHangfireServer(options =>
        {
            options.WorkerCount = 4;
            options.Queues = new[] { "default", "exports" };
        });
    }

    internal static void RegisterJobs(this IServiceCollection services)
    {
               
        var recurringTypes = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => typeof(IJobDefinition).IsAssignableFrom(t) && t is { IsAbstract: false, IsInterface: false });

        foreach (var type in recurringTypes)
        {
            services.AddTransient(typeof(IJobDefinition), type);
            services.AddTransient(type);
        }

        services.AddTransient<IExportReportJob, ExportReportJob>();

    }
}
