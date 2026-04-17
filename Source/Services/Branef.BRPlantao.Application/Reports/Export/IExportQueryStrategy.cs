namespace Branef.BRPlantao.Application.Reports.Export;

public interface IExportQueryStrategy
{
    string QueryName { get; }
    Task<ExportQueryData> ExecuteAsync(string queryParametersJson);
}
