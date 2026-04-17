using Branef.BRPlantao.Application.Reports.Contracts;

namespace Branef.BRPlantao.Application.Reports.Export;

public class ExportQueryExecutor(IEnumerable<IExportQueryStrategy> strategies) : IExportQueryExecutor
{
    private readonly IReadOnlyDictionary<string, IExportQueryStrategy> _strategies =
        strategies.ToDictionary(s => s.QueryName);

    public Task<ExportQueryData> ExecuteAsync(string queryTypeName, string queryParametersJson) =>
        _strategies.TryGetValue(queryTypeName, out var strategy)
            ? strategy.ExecuteAsync(queryParametersJson)
            : throw new InvalidOperationException($"QueryTypeName não mapeado: '{queryTypeName}'");
}
