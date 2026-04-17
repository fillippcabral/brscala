using Branef.BRPlantao.Domain.Users.DTOs;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.UserDoctors.QueryHandlers;

public class GetUserDoctorByIdQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration),
                                            IRequestHandler<GetUserDoctorByIdQuery, GetUserDoctorByIdResult>
{
    public async Task<GetUserDoctorByIdResult> HandleAsync(GetUserDoctorByIdQuery query)
    {
        string sql = $@"
                        SELECT
                            ud.Id,
		                    u.[Name],
		                    ud.CRM,
		                    u.Email,
		                    u.Phone,
                            u.CPF,
                            u.ProfilePictureUrl,
		                    s.[Name] AS StateName,
		                    c.[Name] AS CityName
                            FROM Users.UserDoctor ud
                            INNER JOIN Users.[User] u ON ud.Id = u.Id
                            LEFT JOIN Localities.[State] s ON ud.StateId = s.Id AND s.DeletedOn IS NULL
                            LEFT JOIN Localities.City c ON ud.CityId = c.Id AND c.DeletedOn IS NULL
                            WHERE u.AutenticatorId = @Id
                            AND u.DeletedOn IS NULL;

                        SELECT
                            dpr.Id,
                            dpr.Course,
                            dpr.EducationalInstitution,
                            dpr.[Type],
                            dpr.RQE,
                            dpr.IsCompleted,
                            dpr.ProfessionalRecordName,
                            ms.[Name] AS SpecialtyName,
                            dpr.YearCompleted
                            FROM Users.DoctorProfessionalRecord dpr
                            INNER JOIN Users.[User] u ON dpr.UserDoctorId = u.Id
                            LEFT JOIN MedicalSpecialties.MedicalSpecialty ms ON ms.Id = dpr.SpecialtyId AND ms.DeletedOn IS NULL
                            WHERE u.AutenticatorId = @Id
                            AND dpr.DeletedOn IS NULL;";

        using IDbConnection con = CreateConnection();
        using var multi = await con.QueryMultipleAsync(
            new CommandDefinition(sql, new { query.Id }, commandType: CommandType.Text)).ConfigureAwait(false);

        var userDoctor = await multi.ReadSingleOrDefaultAsync<GetUserDoctorByIdResult>().ConfigureAwait(false)
            ?? throw new BusinessException("UserDoctor.NotFound", "Médico não encontrado.");

        var professionalRecords = await multi.ReadAsync<DoctorProfessionalRecordDto>().ConfigureAwait(false);

        userDoctor.ProfessionalRecords = [.. professionalRecords];

        return userDoctor;
    }
}

public record GetUserDoctorByIdResult : IRequestResult
{
    public string Id { get; set; }
    public string Name { get; init; }
    public string CRM { get; init; }
    public string CPF { get; init; }
    public string Email { get; init; }
    public string? Phone { get; init; }
    public string? ProfilePictureUrl { get; init; }
    public string StateName { get; init; }
    public string CityName { get; init; }
    public ICollection<DoctorProfessionalRecordDto> ProfessionalRecords { get; set; } = [];
}

public record GetUserDoctorByIdQuery(string? Id) : IRequest<GetUserDoctorByIdResult>;