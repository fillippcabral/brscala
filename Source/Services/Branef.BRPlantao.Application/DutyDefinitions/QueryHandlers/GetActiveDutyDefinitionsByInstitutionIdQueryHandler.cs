using Branef.BRPlantao.Application.Common;
using Branef.BRPlantao.Application.Shifts.DTOs;
using Branef.BRPlantao.Domain.DutyDefinitions.Enums;
using Conecti.Common.Collections;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.DutyDefinitions.QueryHandlers;

public class GetActiveDutyDefinitionsByInstitutionIdQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration),
    IRequestHandler<GetActiveDutyDefinitionsByInstitutionIdQuery, GetActiveDutyDefinitionsByInstitutionIdResult>
{
    public async Task<GetActiveDutyDefinitionsByInstitutionIdResult> HandleAsync(GetActiveDutyDefinitionsByInstitutionIdQuery query)
    {
        const string sql = $@"
                            WITH Records AS (
                                SELECT
                                    dd.Id,
                                    dd.[Name],
                                    dd.[Day],
                                    dd.ScheduledDate,
                                    sh.Id AS ShiftId,
                                    sh.[Name] AS ShiftName,
                                    sh.ColorHex AS ShiftColorHex,
                                    sh.StartTime AS ShiftStartTime,
                                    sh.EndTime AS ShiftEndTime,
                                    ROW_NUMBER() OVER (ORDER BY sh.StartTime, sh.EndTime) AS NumberLine,
                                    COUNT(*) OVER() AS TotalRows
                                FROM Duties.DutyDefinition dd
                                INNER JOIN Institutions.Sector se ON dd.SectorId = se.Id
                                INNER JOIN Institutions.[Shift] sh ON dd.ShiftId = sh.Id
                                INNER JOIN Institutions.Institution i ON dd.InstitutionId = i.Id
                                WHERE dd.InstitutionId = @InstitutionId
                                  AND dd.[Type] = @Type
                                  AND dd.SectorId = @SectorId
                                  AND dd.Active = 1
                                  AND sh.DeletedOn IS NULL
                                  AND se.DeletedOn IS NULL
                                  AND i.DeletedOn IS NULL
                            )
                            SELECT *
                            FROM Records
                            WHERE NumberLine BETWEEN @FirstResult AND @LastResult
                            ORDER BY NumberLine ASC;
                            ";

        var result = new GetActiveDutyDefinitionsByInstitutionIdResult
        {
            Page = query.Page,
            PageSize = query.PageSize
        };

        int? total = null;

        using IDbConnection con = CreateConnection();
        using var multi = await con.QueryMultipleAsync(sql, query);

        var rows = await multi.ReadAsync();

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

            result.Itens.Add(new GetActiveDutyDefinitionsByInstitutionIdResultItem
            {
                Id = (Guid)row.Id,
                Name = (string)row.Name,
                Day = (DayOfWeek?)row.Day,
                ScheduledDate = (DateTime?)row.ScheduledDate,
                Shift = shift,
            });
        }

        result.TotalCount = total ?? 0;
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        return result;
    }
}

public class GetActiveDutyDefinitionsByInstitutionIdResult : PartialCollection<GetActiveDutyDefinitionsByInstitutionIdResultItem>, IRequestResult
{
    public GetActiveDutyDefinitionsByInstitutionIdResult() { }

    public GetActiveDutyDefinitionsByInstitutionIdResult(IEnumerable<GetActiveDutyDefinitionsByInstitutionIdResultItem> items) : base(items) { }

    public int TotalPages { get; set; }
    public int Page { get; init; }
    public int PageSize { get; init; }
}

public record GetActiveDutyDefinitionsByInstitutionIdResultItem
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public DayOfWeek? Day { get; init; }
    public DateTime? ScheduledDate { get; init; }
    public ShiftDto Shift { get; init; }
}

public record GetActiveDutyDefinitionsByInstitutionIdQuery : PaginationCriteriaRecordModel, IRequest<GetActiveDutyDefinitionsByInstitutionIdResult>
{
    [BindNever]
    public Guid InstitutionId { get; set; }

    [BindRequired]
    public Guid SectorId { get; init; }

    public DutyDefinitionTypeEnum Type { get; init; } = DutyDefinitionTypeEnum.Fixed;
}