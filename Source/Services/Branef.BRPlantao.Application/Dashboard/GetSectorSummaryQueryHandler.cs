using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace Branef.BRPlantao.Application.Dashboard;

public class GetSectorSummaryQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration), IRequestHandler<GetSectorSummaryQuery, GetSectorSummaryResult>
{
    public async Task<GetSectorSummaryResult> HandleAsync(GetSectorSummaryQuery query)
    {
        const string sql = @"
            SELECT sec.Id, sec.[Name]
            FROM Institutions.Sector sec WITH (NOLOCK)
            WHERE sec.Id = @SectorId;

            SELECT
                COUNT(*) AS TotalShifts,
                ISNULL(SUM(CASE WHEN d.Status IN (2, 3) THEN 1 ELSE 0 END), 0) AS ShiftsWithDoctors,
                ISNULL(SUM(CASE WHEN d.Status = 1 THEN 1 ELSE 0 END), 0) AS ShiftsWithoutDoctors,
                ISNULL(SUM(CASE WHEN d.Status IN (2, 3) AND d.ExecutionDate < GETDATE() THEN 1 ELSE 0 END), 0) AS ShiftsExecuted
            FROM Duties.Duty d WITH (NOLOCK)
            INNER JOIN Duties.DutyDefinition dd ON dd.Id = d.DutyDefinitionId
            WHERE dd.SectorId = @SectorId
              AND d.ExecutionDate >= @StartDate AND d.ExecutionDate < @EndDate;

            SELECT ms.[Name] AS Specialty, COUNT(*) AS UnallocatedShifts
            FROM Duties.Duty d WITH (NOLOCK)
            INNER JOIN Duties.DutyDefinition dd ON dd.Id = d.DutyDefinitionId
            INNER JOIN MedicalSpecialties.MedicalSpecialty ms ON ms.Id = dd.SpecialtyId
            WHERE dd.SectorId = @SectorId
              AND d.Status = 1
              AND d.ExecutionDate >= @StartDate AND d.ExecutionDate < @EndDate
            GROUP BY ms.Id, ms.[Name]
            ORDER BY COUNT(*) DESC;

            SELECT dd.[Type] AS DutyType, COUNT(*) AS Count
            FROM Duties.Duty d WITH (NOLOCK)
            INNER JOIN Duties.DutyDefinition dd ON dd.Id = d.DutyDefinitionId
            WHERE dd.SectorId = @SectorId
              AND d.UserDoctorId IS NOT NULL
              AND d.ExecutionDate >= @StartDate AND d.ExecutionDate < @EndDate
            GROUP BY dd.[Type];";

        var parameters = new
        {
            query.SectorId,
            StartDate = query.StartDate,
            EndDate = query.EndDate?.Date.AddDays(1)
        };

        using var con = CreateConnection();
        using var multi = await con.QueryMultipleAsync(sql, parameters);

        var sectorRow = await multi.ReadFirstOrDefaultAsync<dynamic>();
        var kpisRow = await multi.ReadFirstAsync<dynamic>();
        var deficitRows = (await multi.ReadAsync<dynamic>()).ToList();
        var typeRows = (await multi.ReadAsync<dynamic>()).ToList();

        int total = (int)kpisRow.TotalShifts;
        int shiftsWith = (int)kpisRow.ShiftsWithDoctors;
        int shiftsWithout = (int)kpisRow.ShiftsWithoutDoctors;
        int shiftsExecuted = (int)kpisRow.ShiftsExecuted;

        int typeTotal = typeRows.Sum(r => (int)r.Count);

        return new GetSectorSummaryResult
        {
            Sector = sectorRow is null ? null : new SectorInfo
            {
                Id = (Guid)sectorRow.Id,
                Name = sectorRow.Name?.ToString()
            },
            Kpis = new SectorKpis
            {
                ShiftsWithDoctors = new SectorMetricValue
                {
                    Value = shiftsWith,
                    Limit = total,
                    Percentage = total > 0 ? Math.Round((decimal)shiftsWith / total * 100, 1) : 0
                },
                ShiftsWithoutDoctors = new SectorMetricValue
                {
                    Value = shiftsWithout,
                    Limit = total,
                    Percentage = total > 0 ? Math.Round((decimal)shiftsWithout / total * 100, 1) : 0
                },
                ShiftsExecuted = new SectorMetricValue
                {
                    Value = shiftsExecuted,
                    Limit = total,
                    Percentage = total > 0 ? Math.Round((decimal)shiftsExecuted / total * 100, 1) : 0
                }
            },
            DeficitBySpecialty = deficitRows.Select(r => new SpecialtyDeficitItem
            {
                Specialty = r.Specialty?.ToString(),
                UnallocatedShifts = (int)r.UnallocatedShifts
            }).ToList(),
            ShiftTakersType = typeRows.Select(r => new ShiftTakerTypeItem
            {
                Type = (int)r.DutyType == 1 ? "Plantonistas fixos" : "Plantonistas extras",
                Percentage = typeTotal > 0 ? Math.Round((decimal)(int)r.Count / typeTotal * 100, 1) : 0
            }).ToList()
        };
    }
}

public class GetSectorSummaryResult : IRequestResult
{
    public SectorInfo? Sector { get; set; }
    public SectorKpis Kpis { get; set; } = new();
    public List<SpecialtyDeficitItem> DeficitBySpecialty { get; set; } = [];
    public List<ShiftTakerTypeItem> ShiftTakersType { get; set; } = [];
}

public record SectorInfo
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
}

public record SectorKpis
{
    public SectorMetricValue ShiftsWithDoctors { get; set; } = new();
    public SectorMetricValue ShiftsWithoutDoctors { get; set; } = new();
    public SectorMetricValue ShiftsExecuted { get; set; } = new();
}

public record SectorMetricValue
{
    public int Value { get; set; }
    public int Limit { get; set; }
    public decimal Percentage { get; set; }
}

public record SpecialtyDeficitItem
{
    public string? Specialty { get; set; }
    public int UnallocatedShifts { get; set; }
}

public record ShiftTakerTypeItem
{
    public string Type { get; set; } = string.Empty;
    public decimal Percentage { get; set; }
}

public record GetSectorSummaryQuery : IRequest<GetSectorSummaryResult>
{
    public Guid SectorId { get; init; }
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }
}
