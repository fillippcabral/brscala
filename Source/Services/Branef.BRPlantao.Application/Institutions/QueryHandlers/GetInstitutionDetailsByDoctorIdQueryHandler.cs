using Branef.BRPlantao.Application.Localities.DTOs;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.Institutions.QueryHandlers
{
    public class GetInstitutionDetailsByDoctorIdQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration),
                                            IRequestHandler<GetInstitutionDetailsByDoctorIdQuery, GetInstitutionDetailsByDoctorIdResult>
    {
        public async Task<GetInstitutionDetailsByDoctorIdResult> HandleAsync(GetInstitutionDetailsByDoctorIdQuery query)
        {
            const string sql = $@"                              
                              SELECT
                                  i.Id,
                                  i.[Name],
                                  ui.[Name] AS ResponsibleName,
                                  ui.Email AS ResponsibleEmail,
                                  c.[Name] AS CityName,
                                  s.[Name] AS StateName,
                                  s.Acronym AS StateAcronym,
                                  i.Number,
                                  i.Zipcode,
                                  i.Street,
                                  i.Neighborhood,
                                  i.Complement
                              FROM Institutions.Institution i
                              INNER JOIN DoctorAffiliations.DoctorAffiliation da ON da.InstitutionId = i.Id
                              INNER JOIN Users.[User] u ON da.UserDoctorId = u.Id
                              INNER JOIN Localities.City c ON i.CityId = c.Id
                              INNER JOIN Localities.[State] s ON i.StateId = s.Id
                              LEFT JOIN Institutions.[Member] ir ON ir.InstitutionId = i.Id OR ir.ParentInstitutionId = i.Id AND ir.DeletedOn IS NULL AND ir.IsResponsible = 1
                              LEFT JOIN Users.[User] ui ON ir.UserInstitutionId = ui.Id AND ui.DeletedOn IS NULL
                                WHERE da.InstitutionId = @Id
                                AND u.AutenticatorId = @UserAutenticatorId
                                AND i.DeletedOn IS NULL
                                AND da.DeletedOn IS NULL
                                AND u.DeletedOn IS NULL
                                AND s.DeletedOn IS NULL
                                AND c.DeletedOn IS NULL;
                                ";

            using IDbConnection con = CreateConnection();
            using var multi = await con.QueryMultipleAsync(sql, new { query.UserAutenticatorId, query.Id });

            var result = multi.Read<GetInstitutionDetailsByDoctorIdResult, AddressDto, GetInstitutionDetailsByDoctorIdResult>(
                (institution, address) =>
                {
                    institution.Address = address;
                    return institution;
                },
                splitOn: "CityName")
                    .SingleOrDefault() ?? throw new BusinessException("InstitutionDetails.NotFound", "Médico ou instituição não encontrados.");

            return result;
        }
    }

    public record GetInstitutionDetailsByDoctorIdResult : IRequestResult
    {
        public Guid Id { get; init; }
        public string Name { get; init; }
        public AddressDto Address { get; set; }
        public string? ResponsibleName { get; init; }
        public string? ResponsibleEmail { get; init; }
    }

    public record GetInstitutionDetailsByDoctorIdQuery(string? UserAutenticatorId, Guid Id) : IRequest<GetInstitutionDetailsByDoctorIdResult>;
}
