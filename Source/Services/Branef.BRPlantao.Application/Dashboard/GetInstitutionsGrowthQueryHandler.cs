using Conecti.Common.Data;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Globalization;

namespace Branef.BRPlantao.Application.Dashboard;

public class GetInstitutionsGrowthQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration), IRequestHandler<GetInstitutionsGrowthQuery, GetInstitutionsGrowthResult>
{
    public async Task<GetInstitutionsGrowthResult> HandleAsync(GetInstitutionsGrowthQuery query)
    {
        const string sql = @"
            SELECT
                YEAR(i.CreatedOn)  AS Year,
                MONTH(i.CreatedOn) AS Month,
                COUNT(*)           AS Count
            FROM Institutions.Institution i WITH (NOLOCK)
            WHERE i.DeletedOn IS NULL
              AND (@StartDate IS NULL OR i.CreatedOn >= @StartDate)
              AND (@EndDate   IS NULL OR i.CreatedOn <  @EndDate)
            GROUP BY YEAR(i.CreatedOn), MONTH(i.CreatedOn)
            ORDER BY YEAR(i.CreatedOn), MONTH(i.CreatedOn);";

        using var con = CreateConnection();
        var rows = await con.QueryAsync<dynamic>(sql, new
        {
            StartDate = query.StartDate,
            EndDate = query.EndDate?.Date.AddDays(1)
        });

        var ptBr = new CultureInfo("pt-BR");

        return new GetInstitutionsGrowthResult
        {
            Series = rows.Select(row => new GrowthSeriesItem
            {
                Month = new DateTime((int)row.Year, (int)row.Month, 1).ToString("MMM/yy", ptBr),
                Count = (int)row.Count
            }).ToList()
        };
    }
}

public class GetInstitutionsGrowthResult : IRequestResult
{
    public List<GrowthSeriesItem> Series { get; set; } = [];
}

public record GrowthSeriesItem
{
    public string Month { get; set; } = string.Empty;
    public int Count { get; set; }
}

public record GetInstitutionsGrowthQuery : IRequest<GetInstitutionsGrowthResult>
{
    public DateTime? StartDate { get; init; } = DateTime.Now;
    public DateTime? EndDate { get; init; } = DateTime.Now.AddMonths(1);
}
