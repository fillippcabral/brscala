namespace Branef.BRPlantao.Application.Reports.Contracts;

public interface IExportReportJob
{
    Task ProcessAsync(Guid exportRequestId);
}
