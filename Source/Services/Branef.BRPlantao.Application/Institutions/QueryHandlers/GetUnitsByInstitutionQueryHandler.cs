using Branef.BRPlantao.Application.Common;
using Conecti.Common.Collections;
using Conecti.Common.Data;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Text.Json.Serialization;
using System.Text;

namespace Branef.BRPlantao.Application.Institutions.QueryHandlers;

public class GetUnitsByInstitutionQueryHandler(IConfiguration configuration)
    : BaseDataAccess(configuration), IRequestHandler<GetUnitsByInstitutionQuery, GetUnitsByInstitutionResult>
{
    public async Task<GetUnitsByInstitutionResult> HandleAsync(GetUnitsByInstitutionQuery query)
    {
        if (!query.InstitutionId.HasValue)
        {
            throw new BusinessException("GetUnitsByInstitution", "Necessário informar a insituição para buscar as unidades.");
        }

        var where = BuildConditions(query);
        var orderBy = "ORDER BY i.[Name] DESC";

        string sql = $@"
            WITH UnitUsersCountCTE AS (
                     SELECT 
                        uu.InstitutionId, 
                        COUNT(uu.Id) AS UsersCount
                    FROM Institutions.[Member] uu WITH (NOLOCK)
                    LEFT JOIN Users.[User] u ON u.Id = uu.UserInstitutionId
                    WHERE uu.DeletedOn IS NULL AND u.DeletedOn IS NULL AND uu.IsResponsible = 0
                    GROUP BY uu.InstitutionId
            ),
            Records AS (
                SELECT
                    ui.Id,
                    ui.ParentInstitutionId,
                    i.[Name],
                    ui.CNPJ,
                    i.CityId,
                    c.[Name] AS CityName,
                    i.StateId,
                    s.[Name] AS StateName,
                    i.Active,
                    i.CreatedOn,
                    i.UpdatedOn,
                    ISNULL(uq.UsersCount, 0) AS UsersCount,
                    ROW_NUMBER() OVER ({orderBy}) AS NumberLine,
                    COUNT(*) OVER() AS TotalRows
                FROM Institutions.UnitInstitution AS ui WITH (NOLOCK)
                INNER JOIN Institutions.Institution AS i ON i.Id = ui.Id
                LEFT JOIN UnitUsersCountCTE AS uq ON ui.Id = uq.InstitutionId
                LEFT JOIN Localities.City AS c ON i.CityId = c.Id
                LEFT JOIN Localities.[State] AS s ON i.StateId = s.Id
                WHERE 
                    i.DeletedOn IS NULL AND ui.ParentInstitutionId = @InstitutionId
                    {where}
            )
            SELECT *
            FROM Records
            WHERE NumberLine BETWEEN @FirstResult AND @LastResult
            ORDER BY NumberLine ASC;";

        var result = new GetUnitsByInstitutionResult
        {
            Page = query.Page,
            PageSize = query.PageSize
        };

        int? total = null;

        using var con = CreateConnection();

        var parameters = new
        {
            InstitutionId = query.InstitutionId.Value,
            Active = query.Active,
            StateId = query.StateId,
            CityId = query.CityId,
            FirstResult = query.FirstResult,
            LastResult = query.LastResult
        };

        var rows = await con.QueryAsync(sql, parameters);

        foreach (var row in rows)
        {
            total ??= (int)row.TotalRows;
            result.Itens.Add(new GetUnitsByInstitutionItem
            {
                Id = (Guid)row.Id,
                Name = row.Name,
                CNPJ = row.CNPJ,
                CityName = row.CityName,
                CityId = row.CityId != null ? (int?)row.CityId : null,
                StateName = row.StateName,
                StateId = row.StateId != null ? (int?)row.StateId : null,
                Active = (bool)row.Active,
                UsersCount = row.UsersCount != null ? (int?)row.UsersCount : null,
                CreatedOn = row.CreatedOn != null ? (DateTime?)row.CreatedOn : null,
                UpdatedOn = row.UpdatedOn != null ? (DateTime?)row.UpdatedOn : null,
            });
        }

        result.TotalCount = total ?? 0;
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        return result;
    }

    private static string BuildConditions(GetUnitsByInstitutionQuery query)
    {
        var sb = new StringBuilder();

        if (query.Active.HasValue)
            sb.Append(" AND i.Active = @Active ");

        if (query.StateId.HasValue)
            sb.Append(" AND i.StateId = @StateId ");

        if (query.CityId.HasValue)
            sb.Append(" AND i.CityId = @CityId ");

        return sb.ToString();
    }
}

public record GetUnitsByInstitutionQuery : PaginationCriteriaRecordModel, IRequest<GetUnitsByInstitutionResult>
{
    [JsonIgnore]
    public Guid? InstitutionId { get; set; }
    public int? StateId { get; set; }
    public int? CityId { get; set; }
    public bool? Active { get; set; }

    public SortDirection? OrderByDirection { get; set; } = SortDirection.Desc;

    public enum GetUnitiesByInstitutionQueryOrderBy
    {
        Name = 1,
        CreatedOn = 3,
    }

    public void SetInstitutionId(Guid institutionId) => InstitutionId = institutionId;
}

public class GetUnitsByInstitutionResult : PartialCollection<GetUnitsByInstitutionItem>, IRequestResult
{
    public GetUnitsByInstitutionResult() { }
    public GetUnitsByInstitutionResult(IEnumerable<GetUnitsByInstitutionItem> items) : base(items) { }
    public int TotalPages { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

public record GetUnitsByInstitutionItem
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string CNPJ { get; set; }
    public bool Active { get; set; }
    public int? StateId { get; set; }
    public string? StateName { get; set; }
    public int? CityId { get; set; }
    public string? CityName { get; set; }
    public int? UsersCount { get; set; }
    public DateTime? CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
}