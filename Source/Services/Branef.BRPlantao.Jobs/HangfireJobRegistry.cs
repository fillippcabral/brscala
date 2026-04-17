using Branef.BRPlantao.Jobs.Jobs.Interfaces;
using Hangfire;

namespace Branef.BRPlantao.Jobs;

public static class HangfireJobRegistry
{
    public static void RegisterAllRecurringJobs(IServiceProvider serviceProvider)
    {
        var recurringJobManager = serviceProvider.GetRequiredService<IRecurringJobManager>();
        var storage = serviceProvider.GetRequiredService<JobStorage>();
        var jobs = serviceProvider.GetServices<IJobDefinition>().ToList();

        foreach (var job in jobs)
        {
            recurringJobManager.AddOrUpdate(
                job.Name,
                () => job.ExecuteAsync(),
                job.Cron);
        }
    }
}
