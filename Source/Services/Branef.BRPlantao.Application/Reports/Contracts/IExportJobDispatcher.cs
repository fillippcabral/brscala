namespace Branef.BRPlantao.Application.Reports.Contracts;

public interface IExportJobDispatcher
{
    void Enqueue(Guid exportRequestId);
}
