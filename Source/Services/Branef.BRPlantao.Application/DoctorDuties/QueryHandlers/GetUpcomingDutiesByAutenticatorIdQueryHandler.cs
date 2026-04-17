using Branef.BRPlantao.Application.Common;
using Branef.BRPlantao.Application.Shifts.DTOs;
using Branef.BRPlantao.Domain.DutyDefinitions.Enums;
using Branef.BRPlantao.Domain.DutySchedules.Enums;
using Conecti.Common.Collections;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace Branef.BRPlantao.Application.DoctorDuties.QueryHandlers;

public class GetUpcomingDutiesByAutenticatorIdQueryHandler(
    IConfiguration configuration) : BaseDataAccess(configuration),
    IRequestHandler<GetUpcomingDutiesByAutenticatorIdQuery, GetUpcomingDutiesByAutenticatorIdResult>
{
    public async Task<GetUpcomingDutiesByAutenticatorIdResult> HandleAsync(GetUpcomingDutiesByAutenticatorIdQuery query)
    {
        string conditions = BuildConditions(query);

        string sql = $@"
                        WITH Records AS (
                            SELECT
                                d.Id,
                                d.ExecutionDate,
                                ds.Id AS ScheduleId,
                                i.[Name] AS InstitutionName,
                                se.[Name] AS SectorName,
                                ms.[Name] AS SpecialtyName,

                                sh.Id AS ShiftId,
                                sh.[Name] AS ShiftName,
                                sh.StartTime AS ShiftStartTime,
                                sh.EndTime AS ShiftEndTime,
                                sh.ColorHex AS ShiftColorHex,

                                ROW_NUMBER() OVER (ORDER BY d.ExecutionDate ASC, sh.StartTime) AS NumberLine,
                                COUNT(*) OVER() AS TotalRows
                            FROM Duties.Duty d
                            INNER JOIN Duties.DutyDefinition dd ON d.DutyDefinitionId = dd.Id
                            INNER JOIN Duties.DutySchedule ds ON d.DutyScheduleId = ds.Id
                            INNER JOIN Institutions.Institution i ON dd.InstitutionId = i.Id
                            INNER JOIN Institutions.[Shift] sh ON dd.ShiftId = sh.Id
                            INNER JOIN Institutions.Sector se ON dd.SectorId = se.Id
                            INNER JOIN Users.[User] u ON d.UserDoctorId = u.Id
                            LEFT JOIN MedicalSpecialties.MedicalSpecialty ms ON dd.SpecialtyId = ms.Id AND ms.DeletedOn IS NULL
                            CROSS APPLY (
                                SELECT ExecutionDateTime = DATEADD(
                                    day, 
                                    DATEDIFF(day, 0, d.ExecutionDate), 
                                    CAST(sh.StartTime AS DATETIME)
                                )
                            ) AS dsh
                            WHERE u.AutenticatorId = @AutenticatorId
                            AND dsh.ExecutionDateTime > GETDATE()
                            AND i.DeletedOn IS NULL
                            AND sh.DeletedOn IS NULL
                            AND se.DeletedOn IS NULL
                            AND u.DeletedOn IS NULL
                            {conditions}
                        )
                        SELECT *
                        FROM Records
                        WHERE NumberLine BETWEEN @FirstResult AND @LastResult
                        ORDER BY NumberLine ASC;
                        ";

        int? total = null;

        using IDbConnection con = CreateConnection();
        var rows = await con.QueryAsync(sql, query);

        var resultItems = new List<GetUpcomingDutiesByAutenticatorIdItemResult>();

        foreach (var row in rows)
        {
            total ??= (int)row.TotalRows;

            ShiftDto shift = new()
            {
                Id = (Guid)row.ShiftId,
                Name = (string)row.ShiftName,
                StartTime = (TimeSpan)row.ShiftStartTime,
                EndTime = (TimeSpan)row.ShiftEndTime,
                ColorHex = (string)row.ShiftColorHex,
            };

            resultItems.Add(new GetUpcomingDutiesByAutenticatorIdItemResult
            {
                Id = (Guid)row.Id,
                ExecutionDate = (DateTime)row.ExecutionDate,
                ScheduleId = (Guid)row.ScheduleId,
                InstitutionName = (string)row.InstitutionName,
                SectorName = (string)row.SectorName,
                SpecialtyName = row.SpecialtyName,
                Shift = shift,
            });
        }

        var result = new GetUpcomingDutiesByAutenticatorIdResult(resultItems)
        {
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = total ?? 0
        };

        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        return result;
    }

    private static string BuildConditions(GetUpcomingDutiesByAutenticatorIdQuery query)
    {
        var sb = new StringBuilder();

        if (query.InstitutionIds.Count > 0)
            sb.Append(" AND i.Id IN @InstitutionIds");

        if (query.ShiftIds.Count > 0)
            sb.Append(" AND sh.Id IN @ShiftIds");

        if (query.MedicalSpecialtyIds.Count > 0)
            sb.Append(" AND ms.Id IN @MedicalSpecialtyIds");

        if (query.DutyDefinitionType.HasValue)
            sb.Append(" AND dd.[Type] = @DutyDefinitionType");

        if (query.Status.HasValue)
            sb.Append(" AND d.[Status] = @Status");

        return sb.ToString();
    }

}
public class GetUpcomingDutiesByAutenticatorIdResult : PartialCollection<GetUpcomingDutiesByAutenticatorIdItemResult>, IRequestResult
{
    public GetUpcomingDutiesByAutenticatorIdResult() { }
    public GetUpcomingDutiesByAutenticatorIdResult(IEnumerable<GetUpcomingDutiesByAutenticatorIdItemResult> items) : base(items) {}

    public int TotalPages { get; set; }
    public int Page { get; init; }
    public int PageSize { get; init; }
}

public record GetUpcomingDutiesByAutenticatorIdItemResult
{
    public Guid Id { get; init; }
    public DateTime ExecutionDate { get; init; }
    public Guid ScheduleId { get; init; }
    public string InstitutionName { get; init; }
    public string SectorName { get; init; }
    public string SpecialtyName { get; init; }
    public ShiftDto Shift { get; init; }
}

public record GetUpcomingDutiesByAutenticatorIdQuery : PaginationCriteriaRecordModel, IRequest<GetUpcomingDutiesByAutenticatorIdResult>
{
    [BindNever]
    public string? AutenticatorId { get; init; }

    public ICollection<Guid> InstitutionIds { get; init; } = [];
    public ICollection<Guid> ShiftIds { get; init; } = [];
    public ICollection<int> MedicalSpecialtyIds { get; init; } = [];
    public DutyDefinitionTypeEnum? DutyDefinitionType { get; init; }
    public DutyStatusEnum? Status { get; init; }
}
