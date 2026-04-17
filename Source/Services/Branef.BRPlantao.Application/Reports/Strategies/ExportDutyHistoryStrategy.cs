using Branef.BRPlantao.Application.Reports.Export;
using Branef.BRPlantao.Application.Reports.QueryHandlers;
using Branef.BRPlantao.SharedKernel.Utils;
using Branef.BRPlantao.SharedKernel.Utils.CsvUtils;

namespace Branef.BRPlantao.Application.Reports.Strategies;

public class ExportDutyHistoryStrategy(ExportDutyHistoryQueryHandler handler) : IExportQueryStrategy
{
    public string QueryName => nameof(ExportDutyHistoryQuery);

    public async Task<ExportQueryData> ExecuteAsync(string json)
    {
        var query = JsonSerializerUtils.DeserializeEntity<ExportDutyHistoryQuery>(json);
        var result = await handler.HandleAsync(query);
        return new ExportQueryData(() => CsvExportUtils.ToCsv(result.Items));
    }
}
