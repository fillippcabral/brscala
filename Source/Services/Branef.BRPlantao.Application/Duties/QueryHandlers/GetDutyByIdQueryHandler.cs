using Branef.BRPlantao.Application.Shifts.DTOs;
using Branef.BRPlantao.Application.UserDoctors.DTOs;
using Branef.BRPlantao.Domain.DutySchedules.Enums;
using Branef.BRPlantao.SharedKernel.Enums;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.Duties.QueryHandlers
{
    public class GetDutyByIdQueryHandler(
        IConfiguration configuration) : BaseDataAccess(configuration),
        IRequestHandler<GetDutyByIdQuery, GetDutyByIdResult>
    {
        public async Task<GetDutyByIdResult> HandleAsync(GetDutyByIdQuery query)
        {
            const string sql = $@"
                                SELECT 
                                    d.Id,
                                    d.DoctorAssignmentType,
                                    d.ExecutionDate,
                                    d.Blocked,

                                    d.UserDoctorId AS Id,
                                    u.ProfilePictureUrl,
                                    u.[Name],
                                    ud.CRM,
                                    (
                                        SELECT STRING_AGG(ms.[Name], ', ') WITHIN GROUP (ORDER BY ms.[Name])
                                        FROM Users.DoctorProfessionalRecord dpr
                                        INNER JOIN MedicalSpecialties.MedicalSpecialty ms ON ms.Id = dpr.SpecialtyId
                                        WHERE dpr.UserDoctorId = u.Id 
                                          AND dpr.DeletedOn IS NULL 
                                          AND ms.DeletedOn IS NULL
                                    ) AS SpecialtyName,

                                    dd.Id,
                                    dd.[Name],
                                    dd.[Value],
                                    se.[Name] AS SectorName,
                                    dd.[Description],
                                    dd.IsCriticalCare,
                                    dd.[Day],

                                    dr.Id,
                                    dr.RecurrenceType,

                                    sh.Id, 
                                    sh.[Name], 
                                    sh.StartTime, 
                                    sh.EndTime, 
                                    sh.ColorHex

                                FROM Duties.Duty d
                                INNER JOIN Duties.DutySchedule ds ON d.DutyScheduleId = ds.Id
                                INNER JOIN Duties.DutyDefinition dd ON d.DutyDefinitionId = dd.Id
                                INNER JOIN Institutions.[Shift] sh ON dd.ShiftId = sh.Id
                                INNER JOIN Institutions.Sector se ON dd.SectorId = se.Id
                                LEFT JOIN Duties.DutyRecurrence dr ON d.DutyRecurrenceId = dr.Id
                                LEFT JOIN Users.[User] u ON d.UserDoctorId = u.Id AND u.DeletedOn IS NULL
                                LEFT JOIN Users.UserDoctor ud ON ud.Id = u.Id

                                WHERE d.Id = @Id
                                  AND d.DutyScheduleId = @ScheduleId
                                  AND sh.DeletedOn IS NULL
                                  AND se.DeletedOn IS NULL;
                                ";

            using IDbConnection con = CreateConnection();
            using var multi = await con.QueryMultipleAsync(sql, new { query.Id, query.ScheduleId });

            var duty = multi.Read<GetDutyByIdResult, UserDoctorDto, DutyDefinitionDto, DutyRecurrenceDto, ShiftDto, GetDutyByIdResult>(
                (duty, doctor, dutyDefinition, recurrence, shift) =>
                {
                    duty.Doctor = doctor;
                    duty.DutyDefinition = dutyDefinition;
                    duty.Recurrence = recurrence;
                    duty.Shift = shift;
                    return duty;
                }, splitOn: "Id,Id,Id,Id").SingleOrDefault() ?? throw new BusinessException("Duty.NotFound", "Plantão não encontrado.");

            return duty;
        }
    }

    public record GetDutyByIdResult : IRequestResult
    {
        public Guid Id { get; init; }
        public DutyDoctorAssignmentTypeEnum DoctorAssignmentType { get; init; }
        public DateTime ExecutionDate { get; init; }
        public bool Blocked { get; init; }

        public UserDoctorDto? Doctor { get; set; }
        public DutyDefinitionDto DutyDefinition { get; set; }
        public DutyRecurrenceDto? Recurrence { get; set; }
        public ShiftDto Shift { get; set; }
    }

    public record DutyDefinitionDto
    {
        public Guid Id { get; init; }
        public string Name { get; init; }
        public decimal Value { get; init; }
        public string SectorName { get; init; }
        public string? Description { get; init; }
        public bool IsCriticalCare { get; init; }
        public DayOfWeek Day { get; init; }
    }

    public record DutyRecurrenceDto
    {
        public Guid? Id { get; init; }
        public RecurrenceTypeEnum? RecurrenceType { get; init; }
    }

    public record GetDutyByIdQuery : IRequest<GetDutyByIdResult>
    {
        public Guid Id { get; init; }
        public Guid ScheduleId { get; init; }
    }

}
