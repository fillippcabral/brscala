using Branef.BRPlantao.Application.Common;
using Branef.BRPlantao.Domain.Reports.Enums;
using Conecti.Common.Collections;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Reports.QueryHandlers;

public class GetUserExportRequestsQueryHandler(
    IConfiguration configuration) : BaseDataAccess(configuration),
    IRequestHandler<GetUserExportRequestsQuery, GetUserExportRequestsResult>
{
    public async Task<GetUserExportRequestsResult> HandleAsync(GetUserExportRequestsQuery query)
    {
        string conditions = BuildConditions(query);

        string sql = $@"
            WITH Records AS (
                SELECT
                    er.Id,
                    er.ReportType,
                    er.Status,
                    CASE WHEN er.Status = 'Completed' THEN er.FileUrl ELSE NULL END AS ReportUrl,
                    er.FileName,
                    er.RequestedOn,
                    er.CompletedOn,
                    ROW_NUMBER() OVER (ORDER BY er.RequestedOn DESC) AS NumberLine,
                    COUNT(*) OVER() AS TotalRows
                FROM Reports.ExportRequest er
                WHERE er.RequestUserAuthenticatorId = @RequestUserAuthenticatorId
                {conditions}
            )
            SELECT *
            FROM Records
            WHERE NumberLine BETWEEN @FirstResult AND @LastResult
            ORDER BY NumberLine ASC;";

        var result = new GetUserExportRequestsResult
        {
            Page = query.Page,
            PageSize = query.PageSize
        };

        int? total = null;

        using IDbConnection con = CreateConnection();
        var rows = await con.QueryAsync(sql, query);

        foreach (var row in rows)
        {
            total ??= (int)row.TotalRows;
            result.Itens.Add(new GetUserExportRequestsItemResult
            {
                Id = (Guid)row.Id,
                ReportType = Enum.Parse<ExportReportTypeEnum>((string)row.ReportType),
                Status = Enum.Parse<ExportRequestStatus>((string)row.Status),
                ReportUrl = (string?)row.ReportUrl,
                FileName = (string?)row.FileName,
                RequestedOn = (DateTime)row.RequestedOn,
                CompletedOn = (DateTime?)row.CompletedOn,
            });
        }

        result.TotalCount = total ?? 0;
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        return result;
    }

    private static string BuildConditions(GetUserExportRequestsQuery query)
    {
        var sb = new StringBuilder();

        if (!string.IsNullOrWhiteSpace(query.Status))
            sb.Append(" AND er.Status = @Status");

        if (query.StartDate.HasValue)
            sb.Append(" AND er.RequestedOn >= @StartDate");

        if (query.EndDate.HasValue)
            sb.Append(" AND er.RequestedOn < @EndDate");

        if (!string.IsNullOrWhiteSpace(query.ReportType))
            sb.Append(" AND er.ReportType = @ReportType");

        return sb.ToString();
    }
}

public class GetUserExportRequestsResult : PartialCollection<GetUserExportRequestsItemResult>, IRequestResult
{
    public GetUserExportRequestsResult() { }
    public GetUserExportRequestsResult(IEnumerable<GetUserExportRequestsItemResult> items) : base(items) { }

    public int TotalPages { get; set; }
    public int Page { get; init; }
    public int PageSize { get; init; }
}

public record GetUserExportRequestsItemResult
{
    public Guid Id { get; init; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ExportReportTypeEnum ReportType { get; init; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public ExportRequestStatus Status { get; init; }
    public string? ReportUrl { get; init; }
    public string? FileName { get; init; }
    public DateTime RequestedOn { get; init; }
    public DateTime? CompletedOn { get; init; }
}

public record GetUserExportRequestsQuery : PaginationCriteriaRecordModel, IRequest<GetUserExportRequestsResult>
{
    [BindNever]
    public string? RequestUserAuthenticatorId { get; set; }

    public string? Status { get; init; }
    public DateTime? StartDate { get => _startDate; init => _startDate = value?.Date; }
    public DateTime? EndDate { get => _endDate; init => _endDate = value?.Date.AddDays(1); }
    public string? ReportType { get; init; }

    #region backing fields

    private DateTime? _startDate;
    private DateTime? _endDate;

    #endregion
}
