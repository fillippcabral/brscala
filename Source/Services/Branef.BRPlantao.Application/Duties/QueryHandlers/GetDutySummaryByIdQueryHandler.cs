using Branef.BRPlantao.Application.Shifts.DTOs;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.Duties.QueryHandlers;

public class GetDutySummaryByIdQueryHandler(
        IConfiguration configuration) : BaseDataAccess(configuration),
        IRequestHandler<GetDutySummaryByIdQuery, GetDutySummaryByIdResult>
{
    public async Task<GetDutySummaryByIdResult> HandleAsync(GetDutySummaryByIdQuery query)
    {
        const string sql = $@"
                                SELECT
	                                d.Id,
	                                dd.Id AS InstitutionId,
	                                dd.SectorId,
	                                i.[Name] AS InstitutionName,
	                                dd.[Name] AS DutyDefinitionName,
	                                d.ExecutionDate,
	                                se.[Name] AS SectorName,
	                                dd.[Value] AS DutyDefinitionValue,
	                                ms.[Name] AS SpecialtyName,

	                                sh.Id,
	                                sh.[Name],
	                                sh.StartTime,
	                                sh.EndTime,
	                                sh.ColorHex

                                FROM Duties.Duty d
                                INNER JOIN Duties.DutySchedule ds ON d.DutyScheduleId = ds.Id
                                INNER JOIN Duties.DutyDefinition dd ON d.DutyDefinitionId = dd.Id
                                INNER JOIN Institutions.Institution i ON dd.InstitutionId = i.Id
                                INNER JOIN Institutions.Sector se ON dd.SectorId = se.Id
                                INNER JOIN Institutions.[Shift] sh ON dd.ShiftId = sh.Id
                                LEFT JOIN MedicalSpecialties.MedicalSpecialty ms ON dd.SpecialtyId = ms.Id AND ms.DeletedOn IS NULL
                                WHERE d.Id = @Id
                                AND ds.Id = @ScheduleId
                                AND i.DeletedOn IS NULL
                                AND se.DeletedOn IS NULL
                                AND sh.DeletedOn IS NULL;
                            ";

        using IDbConnection con = CreateConnection();
        using var multi = await con.QueryMultipleAsync(sql, new { query.Id, query.ScheduleId });

        var duty = multi.Read<GetDutySummaryByIdResult, ShiftDto, GetDutySummaryByIdResult>(
            (duty, shift) =>
            {
                duty.Shift = shift;
                return duty;
            }, splitOn: "Id").SingleOrDefault() ?? throw new BusinessException("Duty.NotFound", "Plantão não encontrado.");

        return duty;
    }
}

public record GetDutySummaryByIdResult : IRequestResult
{
    public Guid Id { get; init; }
    public Guid InstitutionId { get; init; }
    public Guid SectorId { get; init; }
    public string InstitutionName { get; init; }
    public string DutyDefinitionName { get; init; }
    public DateTime ExecutionDate { get; init; }
    public ShiftDto Shift { get; set; }
    public string SectorName { get; init; }
    public double DutyDefinitionValue { get; init; }
    public string? SpecialtyName { get; init; }
}

    public record GetDutySummaryByIdQuery : IRequest<GetDutySummaryByIdResult>
{
    [BindNever]
    public Guid Id { get; private set; }

    [BindNever]
    public Guid ScheduleId { get; private set; }

    public void SetIds(Guid scheduleId, Guid id) => (ScheduleId, Id) = (scheduleId, id);
}
