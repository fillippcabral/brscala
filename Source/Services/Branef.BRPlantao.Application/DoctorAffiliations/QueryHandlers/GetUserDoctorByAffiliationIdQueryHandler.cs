using Branef.BRPlantao.Domain.Users.DTOs;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.DoctorAffiliations.QueryHandlers;

public class GetUserDoctorByAffiliationIdQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration),
                                            IRequestHandler<GetUserDoctorByAffiliationIdQuery, GetUserDoctorByAffiliationIdResult>
{
    public async Task<GetUserDoctorByAffiliationIdResult> HandleAsync(GetUserDoctorByAffiliationIdQuery query)
    {
        string sql = $@"
                        SELECT
                            ud.Id,
		                    u.[Name],
		                    ud.CRM,
		                    u.Email,
		                    u.Phone,
                            u.ProfilePictureUrl,
		                    s.[Name] AS StateName,
		                    c.[Name] AS CityName
                            FROM Users.UserDoctor ud
                            INNER JOIN Users.[User] u ON ud.Id = u.Id
                            LEFT JOIN Localities.[State] s ON ud.StateId = s.Id AND s.DeletedOn IS NULL
                            LEFT JOIN Localities.City c ON ud.CityId = c.Id AND c.DeletedOn IS NULL
	                        LEFT JOIN DoctorAffiliations.DoctorAffiliation da ON da.UserDoctorId = u.Id
                            WHERE u.Id = @UserDoctorId AND da.Id = @DoctorAffiliationId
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
                            WHERE u.Id = @UserDoctorId
                            AND dpr.DeletedOn IS NULL;";

        using IDbConnection con = CreateConnection();
        using var multi = await con.QueryMultipleAsync(
            new CommandDefinition(sql, new { query.UserDoctorId, query.DoctorAffiliationId }, commandType: CommandType.Text)).ConfigureAwait(false);

        var userDoctor = await multi.ReadSingleOrDefaultAsync<GetUserDoctorByAffiliationIdResult>().ConfigureAwait(false)
            ?? throw new BusinessException("UserDoctor.NotFound", "Médico não encontrado.");

        var professionalRecords = await multi.ReadAsync<DoctorProfessionalRecordDto>().ConfigureAwait(false);

        userDoctor.ProfessionalRecords = [.. professionalRecords];

        return userDoctor;
    }
}

public record GetUserDoctorByAffiliationIdResult : IRequestResult
{
    public string Id { get; set; }
    public string Name { get; init; }
    public string CRM { get; init; }
    public string Email { get; init; }
    public string? Phone { get; init; }
    public string? ProfilePictureUrl { get; init; }
    public string StateName { get; init; }
    public string CityName { get; init; }
    public ICollection<DoctorProfessionalRecordDto> ProfessionalRecords { get; set; } = [];
}

public record GetUserDoctorByAffiliationIdQuery(string? UserDoctorId, Guid DoctorAffiliationId) : IRequest<GetUserDoctorByAffiliationIdResult>;