using Branef.BRPlantao.Application.Reports.Contracts;
using Branef.BRPlantao.Domain.Reports;
using Branef.BRPlantao.Domain.Reports.Enums;
using Branef.BRPlantao.Infrastructure.Providers;
using Branef.BRPlantao.Jobs.Jobs.Interfaces;
using Branef.BRPlantao.SharedKernel.Providers;
using Conecti.Data;
using Microsoft.Extensions.Logging;

namespace Branef.BRPlantao.Jobs.Jobs;

public class ExportsRecoveryJob(
    IExportRequestRepository exportRequestRepository,
    IExportJobDispatcher dispatcher,
    IUnitOfWorkFactory unitOfWorkFactory,
    IDateTimeProvider dateTimeProvider,
    ILogger<ExportsRecoveryJob> logger) : IJobDefinition
{
    private static readonly TimeSpan OrphanThreshold = TimeSpan.FromMinutes(10);

    public string Name => "exports-recovery";
    public string Cron => "*/10 * * * *";

    public async Task ExecuteAsync()
    {
        var cutoff = dateTimeProvider.GetNow() - OrphanThreshold;

        var orphans = await exportRequestRepository.ListByAsync(
            x => (x.Status == ExportRequestStatus.Pending || x.Status == ExportRequestStatus.Failed)
                 && x.RequestedOn < cutoff);

        if (orphans.Count == 0)
            return;

        using var unitOfWork = unitOfWorkFactory.Get(true);

        foreach (var exportRequest in orphans)
        {
            logger.LogWarning(
                "Re-enfileirando export órfão {ExportRequestId} (status: {Status}, solicitado em {RequestedOn})",
                exportRequest.Id, exportRequest.Status, exportRequest.RequestedOn);

            exportRequest.ResetToPending();
            await exportRequestRepository.UpdateAsync(exportRequest);
            dispatcher.Enqueue(exportRequest.Id);
        }

        unitOfWork.Complete();
    }
}
