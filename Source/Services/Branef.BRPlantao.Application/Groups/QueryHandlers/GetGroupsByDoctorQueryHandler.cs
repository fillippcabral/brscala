using Conecti.Common.Collections;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.Groups.QueryHandlers
{
    public class GetGroupsByDoctorQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration),
                                            IRequestHandler<GetGroupsByDoctorQuery, GetGroupsByDoctorResult>
    {
        public async Task<GetGroupsByDoctorResult> HandleAsync(GetGroupsByDoctorQuery query)
        {
            const string sql = $@"
                                    SELECT
                                        g.Id,
                                        g.[Name],
                                        i.[Name] AS InstitutionName,
                                        ms.[Name] AS SpecialtyName,
                                        se.[Name] AS SectorName,
                                        (
                                                SELECT COUNT(igm.Id) 
                                                FROM Institutions.GroupMember igm 
                                                WHERE igm.GroupId = g.Id
                                            ) AS MembersCount
                                    FROM Institutions.Institution i
                                    INNER JOIN DoctorAffiliations.DoctorAffiliation da ON da.InstitutionId = i.Id
                                    INNER JOIN Users.[User] u ON da.UserDoctorId = u.Id
                                    INNER JOIN Institutions.[Group] g ON g.InstitutionId = i.Id
                                    INNER JOIN Institutions.GroupMember gm ON gm.GroupId = g.Id
                                    LEFT JOIN MedicalSpecialties.MedicalSpecialty ms ON g.SpecialtyId = ms.Id AND ms.DeletedOn IS NULL
                                    LEFT JOIN Institutions.Sector se ON g.SectorId = se.Id AND se.DeletedOn IS NULL
                                    WHERE u.AutenticatorId = @Id
                                    AND da.InstitutionId = @InstitutionId
                                    AND gm.DoctorAffiliationId = da.Id
                                    AND i.DeletedOn IS NULL
                                    AND da.DeletedOn IS NULL
                                    AND u.DeletedOn IS NULL
                                    AND g.DeletedOn IS NULL
                                    AND gm.DeletedOn IS NULL;
                                 ";

            var result = new GetGroupsByDoctorResult();

            using IDbConnection con = CreateConnection();
            using var multi = await con.QueryMultipleAsync(sql, query);

            var rows = await multi.ReadAsync();

            foreach (var row in rows)
            {
                result.Itens.Add(new GetGroupsByDoctorResultItem
                {
                    Id = (Guid)row.Id,
                    Name = (string)row.Name,
                    InstitutionName = (string)row.InstitutionName,
                    SpecialtyName = row.SpecialtyName,
                    SectorName = row.SectorName,
                    MembersCount = (int)row.MembersCount
                });
            }

            return result;
        }
    }

    public class GetGroupsByDoctorResult : PartialCollection<GetGroupsByDoctorResultItem>, IRequestResult
    {
        public GetGroupsByDoctorResult() { }

        public GetGroupsByDoctorResult(IEnumerable<GetGroupsByDoctorResultItem> items) : base(items) { }
    }

    public record GetGroupsByDoctorResultItem
    {
        public Guid Id { get; init; }
        public string Name { get; init; }
        public string InstitutionName { get; init; }
        public string? SpecialtyName { get; init; }
        public string? SectorName { get; init; }
        public int MembersCount { get; init; }
    }

    public record GetGroupsByDoctorQuery(string? Id, Guid InstitutionId) : IRequest<GetGroupsByDoctorResult>;
}
