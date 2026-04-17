using Branef.BRPlantao.Domain.Institutions.Enums;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.ComponentModel;

namespace Branef.BRPlantao.Application.Dashboard;

public class GetInstitutionsSummaryQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration), IRequestHandler<GetInstitutionsSummaryQuery, GetInstitutionsSummaryResult>
{
    public async Task<GetInstitutionsSummaryResult> HandleAsync(GetInstitutionsSummaryQuery query)
    {
        const string sql = @"
            SELECT
                COUNT(*) AS Total,
                ISNULL(SUM(CASE WHEN i.Active = 1 THEN 1 ELSE 0 END), 0) AS Active,
                ISNULL(SUM(CASE WHEN i.Active = 0 THEN 1 ELSE 0 END), 0) AS Inactive,
                ISNULL(SUM(CASE WHEN i.CreatedOn >= @StartDate AND i.CreatedOn < @EndDate THEN 1 ELSE 0 END), 0) AS NewInPeriod
            FROM Institutions.Institution i WITH (NOLOCK)
            WHERE i.DeletedOn IS NULL;

            SELECT
                i.ManagementType,
                COUNT(*) AS Count,
                ISNULL(CAST(COUNT(*) * 100.0 / NULLIF((SELECT COUNT(*) FROM Institutions.Institution WHERE DeletedOn IS NULL), 0) AS DECIMAL(5,1)), 0) AS Percentage
            FROM Institutions.Institution i WITH (NOLOCK)
            WHERE i.DeletedOn IS NULL
            GROUP BY i.ManagementType;";

        using var con = CreateConnection();
        using var multi = await con.QueryMultipleAsync(sql, new
        {
            StartDate = query.StartDate,
            EndDate = query.EndDate?.Date.AddDays(1)
        });

        var totals = await multi.ReadFirstAsync<dynamic>();
        var byType = (await multi.ReadAsync<dynamic>()).ToList();

        return new GetInstitutionsSummaryResult
        {
            Total = (int)totals.Total,
            Active = (int)totals.Active,
            Inactive = (int)totals.Inactive,
            NewInPeriod = (int)totals.NewInPeriod,
            ByType = [.. byType.Select(row => new InstitutionByTypeItem
            {
                Type = GetManagementTypeDescription(row.ManagementType?.ToString()),
                Count = (int)row.Count,
                Percentage = (decimal)(row.Percentage ?? 0)
            })]
        };
    }

    private static string? GetManagementTypeDescription(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        if (!Enum.TryParse<ManagementTypeEnum>(value, true, out var enumValue))
            return value;

        var fieldInfo = enumValue.GetType().GetField(enumValue.ToString());
        if (fieldInfo == null) return value;

        var attributes = (DescriptionAttribute[])fieldInfo.GetCustomAttributes(typeof(DescriptionAttribute), false);
        return attributes.Length > 0 ? attributes[0].Description : enumValue.ToString();
    }
}

public class GetInstitutionsSummaryResult : IRequestResult
{
    public int Total { get; set; }
    public int Active { get; set; }
    public int Inactive { get; set; }
    public int NewInPeriod { get; set; }
    public List<InstitutionByTypeItem> ByType { get; set; } = [];
}

public record InstitutionByTypeItem
{
    public string? Type { get; set; }
    public int Count { get; set; }
    public decimal Percentage { get; set; }
}

public record GetInstitutionsSummaryQuery : IRequest<GetInstitutionsSummaryResult>
{
    public DateTime? StartDate { get; init; } = DateTime.Now;
    public DateTime? EndDate { get; init; } = DateTime.Now.AddMonths(1);
}
