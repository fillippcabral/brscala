using Branef.BRPlantao.Application.Reports.Contracts;
using Hangfire;

namespace Branef.BRPlantao.Infrastructure.Jobs;

public class HangfireExportJobDispatcher : IExportJobDispatcher
{
    private readonly IBackgroundJobClient _jobClient;

    public HangfireExportJobDispatcher(IBackgroundJobClient jobClient)
    {
        _jobClient = jobClient;
    }

    public void Enqueue(Guid exportRequestId)
    {
        _jobClient.Enqueue<IExportReportJob>(job => job.ProcessAsync(exportRequestId));
    }
}

