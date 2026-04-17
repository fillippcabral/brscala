using Branef.BRPlantao.Application.Reports.Export;

namespace Branef.BRPlantao.Application.Reports.Contracts;

public interface IExportQueryExecutor
{
    Task<ExportQueryData> ExecuteAsync(string queryTypeName, string queryParametersJson);
}
