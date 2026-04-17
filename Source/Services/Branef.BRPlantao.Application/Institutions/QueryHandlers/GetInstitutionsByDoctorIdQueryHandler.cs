using Branef.BRPlantao.Application.Common;
using Conecti.Common.Collections;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.Institutions.QueryHandlers
{
    public class GetInstitutionsByDoctorIdQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration),
                                            IRequestHandler<GetInstitutionsByDoctorIdQuery, GetInstitutionsByDoctorIdResult>
    {
        public async Task<GetInstitutionsByDoctorIdResult> HandleAsync(GetInstitutionsByDoctorIdQuery query)
        {
            const string sql = $@"
                            WITH Records AS (                               
                                SELECT
                                    i.Id,
                                    i.[Name],
                                    c.[Name] AS CityName,
                                    st.Acronym AS StateAcronym,
                                    ui.[Name] AS ResponsibleName,
                                    ROW_NUMBER() OVER (ORDER BY i.[Name]) AS NumberLine,
                                    COUNT(*) OVER() AS TotalRows
                                FROM Institutions.Institution i
                                INNER JOIN DoctorAffiliations.DoctorAffiliation da ON da.InstitutionId = i.Id
                                INNER JOIN Users.[User] u ON da.UserDoctorId = u.Id
                                INNER JOIN Localities.City c ON i.CityId = c.Id
                                INNER JOIN Localities.[State] st ON i.StateId = st.Id
                                LEFT JOIN Institutions.[Member] ir ON ir.InstitutionId = i.Id AND ir.DeletedOn IS NULL AND ir.IsResponsible = 1
                                LEFT JOIN Users.[User] ui ON ir.UserInstitutionId = ui.Id AND ui.DeletedOn IS NULL
                                WHERE u.AutenticatorId = @UserAutenticatorId
                                AND i.DeletedOn IS NULL
                                AND da.DeletedOn IS NULL
                                AND u.DeletedOn IS NULL
                                AND st.DeletedOn IS NULL
                                AND c.DeletedOn IS NULL
                                AND da.Active = 1
                            )

                            SELECT *
                            FROM Records
                            WHERE NumberLine BETWEEN @FirstResult AND @LastResult
                            ORDER BY NumberLine ASC;
                            ";

            var result = new GetInstitutionsByDoctorIdResult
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

                result.Itens.Add(new GetInstitutionsByDoctorIdResultItem
                {
                    Id = (Guid)row.Id,
                    Name = (string)row.Name,
                    CityName = (string)row.CityName,
                    StateAcronym = (string)row.StateAcronym,
                    ResponsibleName = row.ResponsibleName
                });
            }

            result.TotalCount = total ?? 0;
            result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

            return result;
        }
    }

    public class GetInstitutionsByDoctorIdResult : PartialCollection<GetInstitutionsByDoctorIdResultItem>, IRequestResult
    {
        public GetInstitutionsByDoctorIdResult() { }

        public GetInstitutionsByDoctorIdResult(IEnumerable<GetInstitutionsByDoctorIdResultItem> items) : base(items) { }

        public int TotalPages { get; set; }
        public int Page { get; init; }
        public int PageSize { get; init; }
    }

    public record GetInstitutionsByDoctorIdResultItem
    {
        public Guid Id { get; init; }
        public string Name { get; init; }
        public string CityName { get; init; }
        public string StateAcronym { get; init; }
        public string? ResponsibleName { get; init; }
    }

    public record GetInstitutionsByDoctorIdQuery(string? UserAutenticatorId) : PaginationCriteriaRecordModel, IRequest<GetInstitutionsByDoctorIdResult>;
}
