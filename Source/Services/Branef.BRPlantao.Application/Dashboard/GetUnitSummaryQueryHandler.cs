using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Globalization;

namespace Branef.BRPlantao.Application.Dashboard;

public class GetUnitSummaryQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration), IRequestHandler<GetUnitSummaryQuery, GetUnitSummaryResult>
{
    public async Task<GetUnitSummaryResult> HandleAsync(GetUnitSummaryQuery query)
    {
        const string kpisSql = @"
            SELECT
                (
                    SELECT COUNT(*)
                    FROM DoctorAffiliations.DoctorAffiliation da WITH (NOLOCK)
                    WHERE da.InstitutionId = @InstitutionId AND da.Active = 1 AND da.DeletedOn IS NULL
                ) AS DoctorsLinked,
                (
                    SELECT COUNT(*)
                    FROM DoctorAffiliations.AffiliationInvite ai WITH (NOLOCK)
                    WHERE ai.InstitutionId = @InstitutionId AND ai.Status = 'Pending' AND ai.DeletedOn IS NULL
                ) AS PendingInvites,
                (
                    SELECT COUNT(DISTINCT d.UserDoctorId)
                    FROM Duties.Duty d WITH (NOLOCK)
                    INNER JOIN Duties.DutySchedule ds ON ds.Id = d.DutyScheduleId
                    WHERE ds.InstitutionId = @InstitutionId
                      AND d.UserDoctorId IS NOT NULL
                      AND d.ExecutionDate >= @StartDate AND d.ExecutionDate < @EndDate
                      AND d.UserDoctorId NOT IN (
                          SELECT da2.UserDoctorId
                          FROM DoctorAffiliations.DoctorAffiliation da2 WITH (NOLOCK)
                          WHERE da2.InstitutionId = @InstitutionId AND da2.Active = 1 AND da2.DeletedOn IS NULL
                      )
                ) AS DoctorsWithoutLink,
                (
                    SELECT COUNT(*)
                    FROM Institutions.Sector sec WITH (NOLOCK)
                    WHERE sec.InstitutionId = @InstitutionId AND sec.DeletedOn IS NULL
                ) AS Sectors;";

        const string top5Sql = @"
            SELECT TOP 5
                sec.Name,
                COUNT(d.Id) AS ShiftCount,
                ISNULL(CAST(COUNT(d.Id) * 100.0 / NULLIF((
                    SELECT COUNT(*)
                    FROM Duties.Duty d2 WITH (NOLOCK)
                    INNER JOIN Duties.DutySchedule ds2 ON ds2.Id = d2.DutyScheduleId
                    WHERE ds2.InstitutionId = @InstitutionId
                      AND d2.ExecutionDate >= @StartDate AND d2.ExecutionDate < @EndDate
                ), 0) AS DECIMAL(5,1)), 0) AS Percentage
            FROM Duties.Duty d WITH (NOLOCK)
            INNER JOIN Duties.DutySchedule ds   ON ds.Id  = d.DutyScheduleId
            INNER JOIN Duties.DutyDefinition dd ON dd.Id  = d.DutyDefinitionId
            INNER JOIN Institutions.Sector sec  ON sec.Id = dd.SectorId
            WHERE ds.InstitutionId = @InstitutionId
              AND d.ExecutionDate >= @StartDate AND d.ExecutionDate < @EndDate
              AND sec.DeletedOn IS NULL
            GROUP BY sec.Id, sec.Name
            ORDER BY COUNT(d.Id) DESC;";

        const string growthSql = @"
            SELECT
                YEAR(da.CreatedOn)  AS Year,
                MONTH(da.CreatedOn) AS Month,
                COUNT(*)            AS Count
            FROM DoctorAffiliations.DoctorAffiliation da WITH (NOLOCK)
            WHERE da.InstitutionId = @InstitutionId
              AND da.DeletedOn IS NULL
              AND da.CreatedOn >= @StartDate AND da.CreatedOn < @EndDate
            GROUP BY YEAR(da.CreatedOn), MONTH(da.CreatedOn)
            ORDER BY YEAR(da.CreatedOn), MONTH(da.CreatedOn);";

        var parameters = new
        {
            query.InstitutionId,
            StartDate = query.StartDate,
            EndDate = query.EndDate?.Date.AddDays(1)
        };

        var ptBr = new CultureInfo("pt-BR");

        using var con = CreateConnection();

        var kpis = await con.QueryFirstAsync<dynamic>(kpisSql, parameters);
        var top5 = (await con.QueryAsync<dynamic>(top5Sql, parameters)).ToList();
        var growth = (await con.QueryAsync<dynamic>(growthSql, parameters)).ToList();

        return new GetUnitSummaryResult
        {
            Kpis = new UnitKpis
            {
                DoctorsLinked = (int)kpis.DoctorsLinked,
                PendingInvites = (int)kpis.PendingInvites,
                DoctorsWithoutLink = (int)kpis.DoctorsWithoutLink,
                Sectors = (int)kpis.Sectors
            },
            SectorsTop5 = top5.Select(row => new SectorShiftItem
            {
                Name = row.Name?.ToString(),
                ShiftCount = (int)row.ShiftCount,
                Percentage = (decimal)row.Percentage
            }).ToList(),
            Growth = new UnitGrowth
            {
                Series = growth.Select(row => new GrowthSeriesItem
                {
                    Month = new DateTime((int)row.Year, (int)row.Month, 1).ToString("MMM/yy", ptBr),
                    Count = (int)row.Count
                }).ToList()
            }
        };
    }
}

public class GetUnitSummaryResult : IRequestResult
{
    public UnitKpis Kpis { get; set; } = new();
    public List<SectorShiftItem> SectorsTop5 { get; set; } = [];
    public UnitGrowth Growth { get; set; } = new();
}

public record UnitKpis
{
    public int DoctorsLinked { get; set; }
    public int PendingInvites { get; set; }
    public int DoctorsWithoutLink { get; set; }
    public int Sectors { get; set; }
}

public record SectorShiftItem
{
    public string? Name { get; set; }
    public int ShiftCount { get; set; }
    public decimal Percentage { get; set; }
}

public record UnitGrowth
{
    public List<GrowthSeriesItem> Series { get; set; } = [];
}

public record GetUnitSummaryQuery : IRequest<GetUnitSummaryResult>
{
    public Guid InstitutionId { get; init; }
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }
}
