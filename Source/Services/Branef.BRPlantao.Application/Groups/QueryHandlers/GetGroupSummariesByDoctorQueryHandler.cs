using Conecti.Common.Collections;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.Groups.QueryHandlers
{
    public class GetGroupSummariesByDoctorQueryHandler(
        IConfiguration configuration) : BaseDataAccess(configuration),
        IRequestHandler<GetGroupSummariesByDoctorQuery, GetGroupSummariesByDoctorResult>
    {
        public async Task<GetGroupSummariesByDoctorResult> HandleAsync(GetGroupSummariesByDoctorQuery query)
        {
            const string sql = $@"
                                SELECT
	                                g.Id,
	                                g.[Name],
	                                i.[Name] AS InstitutionName
                                FROM Institutions.[Group] g
                                INNER JOIN Institutions.GroupMember gm ON gm.GroupId = g.Id
                                INNER JOIN DoctorAffiliations.DoctorAffiliation da ON da.Id = gm.DoctorAffiliationId
                                INNER JOIN Users.[User] u ON u.Id = da.UserDoctorId
                                INNER JOIN Institutions.Institution i ON i.Id = g.InstitutionId
                                WHERE u.AutenticatorId = @UserAutenticatorId
                                AND g.DeletedOn IS NULL
                                AND gm.DeletedOn IS NULL
                                AND da.DeletedOn IS NULL
                                AND u.DeletedOn IS NULL
                                AND i.DeletedOn IS NULL;
                                ";

            var result = new GetGroupSummariesByDoctorResult();

            using IDbConnection con = CreateConnection();
            using var multi = await con.QueryMultipleAsync(sql, query);

            var rows = await multi.ReadAsync();

            foreach (var row in rows)
            {
                result.Itens.Add(new GetGroupSummariesByDoctorResultItem
                {
                    Id = (Guid)row.Id,
                    Name = (string)row.Name,
                    InstitutionName = (string)row.InstitutionName
                });
            }

            return result;
        }
    }

    public class GetGroupSummariesByDoctorResult : PartialCollection<GetGroupSummariesByDoctorResultItem>, IRequestResult
    {
        public GetGroupSummariesByDoctorResult() { }

        public GetGroupSummariesByDoctorResult(IEnumerable<GetGroupSummariesByDoctorResultItem> items) : base(items) { }
    }

    public record GetGroupSummariesByDoctorResultItem
    {
        public Guid Id { get; init; }
        public string Name { get; init; }
        public string InstitutionName { get; init; }
    }

    public record GetGroupSummariesByDoctorQuery(string? UserAutenticatorId) : IRequest<GetGroupSummariesByDoctorResult>;
}
