using Branef.BRPlantao.Application.AuditLogs;
using Branef.BRPlantao.Application.Reports.Export;
using Branef.BRPlantao.SharedKernel.Utils;
using Branef.BRPlantao.SharedKernel.Utils.CsvUtils;

namespace Branef.BRPlantao.Application.Reports.Strategies;

public class ExportAuditLogsStrategy(ExportAuditLogsQueryHandler handler) : IExportQueryStrategy
{
    public string QueryName => nameof(ExportAuditLogsQuery);

    public async Task<ExportQueryData> ExecuteAsync(string json)
    {
        var query = JsonSerializerUtils.DeserializeEntity<ExportAuditLogsQuery>(json);
        var result = await handler.HandleAsync(query);
        return new ExportQueryData(() => CsvExportUtils.ToCsv(result.Items));
    }
}
