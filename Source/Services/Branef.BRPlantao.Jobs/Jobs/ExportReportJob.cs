using Branef.BRPlantao.Application.Reports.Contracts;
using Branef.BRPlantao.Application.Reports.Export;
using Branef.BRPlantao.Domain.Reports;
using Branef.BRPlantao.SharedKernel.Providers;
using Conecti.Data;
using Conecti.Storage.Files;
using Hangfire;

namespace Branef.BRPlantao.Jobs.Jobs;

public class ExportReportJob(
    IUnitOfWorkFactory unitOfWorkFactory,
    IExportRequestRepository exportRequestRepository,
    IExportQueryExecutor queryExecutor,
    IFileService fileService,
    IDateTimeProvider dateTimeProvider,
    ILogger<ExportReportJob> logger) : IExportReportJob
{
    [Queue("exports")]
    public async Task ProcessAsync(Guid exportRequestId)
    {
        logger.LogInformation("Iniciando processamento do export {ExportRequestId}", exportRequestId);

        ExportRequest exportRequest;
        using (var uow = unitOfWorkFactory.Get(true))
        {
            exportRequest = await exportRequestRepository.GetByAsync(x => x.Id == exportRequestId);
            exportRequest.MarkAsProcessing();
            await exportRequestRepository.UpdateAsync(exportRequest);
            uow.Complete();
        }

        try
        {
            var data = await queryExecutor.ExecuteAsync(
                exportRequest.QueryTypeName,
                exportRequest.QueryParametersJson);

            var (fileUrl, fileName) = await UploadCsvAsync(data);

            logger.LogInformation(
                "Export {ExportRequestId} concluído. Arquivo: {FileName}, URL: {FileUrl}",
                exportRequestId, fileName, fileUrl);

            using (var uow = unitOfWorkFactory.Get(true))
            {
                exportRequest.MarkAsCompleted(fileUrl, fileName);
                await exportRequestRepository.UpdateAsync(exportRequest);
                uow.Complete();
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex,
                "Falha no processamento do export {ExportRequestId}",
                exportRequestId);

            using (var uow = unitOfWorkFactory.Get(true))
            {
                exportRequest.MarkAsFailed(ex.Message);
                await exportRequestRepository.UpdateAsync(exportRequest);
                uow.Complete();
            }

            throw;
        }
    }

    private async Task<(string FileUrl, string FileName)> UploadCsvAsync(ExportQueryData data)
    {
        var csv = data.ToCsvBytes();
        using var stream = new MemoryStream(csv);

        var folder = $"exports/{dateTimeProvider.GetNow():yyyy/MM/dd}";
        var fileName = $"{Guid.NewGuid()}.csv";

        var result = await fileService.SaveAsync(stream, folder, fileName, "text/csv; charset=utf-8");

        return (result.Url, fileName);
    }
}
