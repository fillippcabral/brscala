using Branef.BRPlantao.Application.AuditLogs.Sql;
using Branef.BRPlantao.Application.Reports;
using Branef.BRPlantao.SharedKernel.Utils.CsvUtils;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.AuditLogs;

public class ExportAuditLogsQueryHandler(
    IConfiguration configuration) : BaseDataAccess(configuration),
    IRequestHandler<ExportAuditLogsQuery, ExportQueryResult<AuditLogExportItem>>
{
    public async Task<ExportQueryResult<AuditLogExportItem>> HandleAsync(ExportAuditLogsQuery query)
    {
        string conditions = AuditLogSql.BuildConditions(query.StartDate, query.EndDate, null, null, null);
        string sql = AuditLogSql.BuildExportQuery(conditions);

        using IDbConnection con = CreateConnection();
        var rows = await con.QueryAsync(sql, query);

        var items = rows.Select(row => new AuditLogExportItem
        {
            CreatedOn = (DateTime)row.CreatedOn,
            ApplicationType = (string?)row.ApplicationType,
            EventName = (string?)row.EventName,
            UserName = (string?)row.UserName,
            UserEmail = (string?)row.UserEmail,
            EntityName = (string?)row.EntityName,
            Message = (string?)row.Message,
        }).ToList();

        return new ExportQueryResult<AuditLogExportItem>
        {
            Items = items,
        };
    }
}

public record ExportAuditLogsQuery : IRequest<ExportQueryResult<AuditLogExportItem>>
{
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }
}

public sealed class AuditLogExportItem
{
    [CsvColumn("Data - Horário", Order = 0, Format = "dd/MM/yyyy HH:mm:ss")]
    public DateTime CreatedOn { get; init; }

    [CsvColumn("Aplicação", Order = 1)]
    public string? ApplicationType { get; init; }

    [CsvColumn("Ação", Order = 2)]
    public string? EventName { get; init; }

    [CsvColumn("Usuário", Order = 3)]
    public string? UserName { get; init; }

    [CsvColumn("E-mail", Order = 4)]
    public string? UserEmail { get; init; }

    [CsvColumn("Contexto", Order = 5)]
    public string? EntityName { get; init; }

    [CsvColumn("Mensagem", Order = 6)]
    public string? Message { get; init; }
}