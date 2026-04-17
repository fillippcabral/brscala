using Branef.BRPlantao.Application.Shifts.DTOs;
using Branef.BRPlantao.Domain.DutyDefinitions.Enums;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.DutyDefinitions.QueryHandlers;

public class GetDutyDefinitionByIdQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration),
    IRequestHandler<GetDutyDefinitionByIdQuery, GetDutyDefinitionByIdResult>
{
    public async Task<GetDutyDefinitionByIdResult> HandleAsync(GetDutyDefinitionByIdQuery query)
    {
        string sql = $@"
                        SELECT 
                            dd.Id,
                            dd.[Name],
                            dd.[Value],
                            dd.IsCriticalCare,
                            dd.[Type],
                            dd.Active,
                            dd.[Description],
                            dd.[Day],
                            dd.ScheduledDate,
                            se.Id, 
                            se.[Name],
                            ms.Id, 
                            ms.[Name],
                            sh.Id, sh.[Name], sh.StartTime, sh.EndTime, sh.ColorHex
                        FROM Duties.DutyDefinition dd
                        INNER JOIN Institutions.Sector se ON dd.SectorId = se.Id
                        LEFT JOIN MedicalSpecialties.MedicalSpecialty ms ON dd.SpecialtyId = ms.Id
                        INNER JOIN Institutions.[Shift] sh ON dd.ShiftId = sh.Id
                        WHERE dd.Id = @Id;";

        using IDbConnection con = CreateConnection();
        using var multi = await con.QueryMultipleAsync(sql, new { query.Id });

        var dutyDefinition = multi.Read
            <GetDutyDefinitionByIdResult, DutyDefinitionSectorDto, DutyDefinitionSpecialtyDto, ShiftDto, GetDutyDefinitionByIdResult>(
                (dutyDefinition, sector, specialty, shift) =>
                {
                    dutyDefinition.Sector = sector;
                    dutyDefinition.Specialty = specialty;
                    dutyDefinition.Shift = shift;

                    return dutyDefinition;
                }, splitOn: "Id,Id,Id").SingleOrDefault() ?? throw new BusinessException("DutyDefinition.NotFound", "Plantão não encontrado.");

        return dutyDefinition;
    }
}

public record GetDutyDefinitionByIdResult : IRequestResult
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public decimal Value { get; init; }
    public bool IsCriticalCare { get; init; }
    public DutyDefinitionTypeEnum Type { get; init; }
    public bool Active { get; init; }
    public string? Description { get; init; }
    public DayOfWeek? Day { get; init; }
    public DateTime? ScheduledDate { get; init; }

    public DutyDefinitionSectorDto Sector { get; set; }
    public DutyDefinitionSpecialtyDto Specialty { get; set; }
    public ShiftDto Shift { get; set; }
}

public record DutyDefinitionSectorDto(Guid Id, string Name);
public record DutyDefinitionSpecialtyDto(int Id, string Name);

public record GetDutyDefinitionByIdQuery : IRequest<GetDutyDefinitionByIdResult>
{
    public Guid Id { get; init; }
}