using Branef.BRPlantao.Application.Common;
using Conecti.Common.Collections;
using Conecti.Common.Data;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Sectors.QueryHandlers;

public class GetSectorsByInstitutionQueryHandler(IConfiguration configuration)
: BaseDataAccess(configuration), IRequestHandler<GetSectorsByInstitutionQuery, GetSectorsByInstitutionResult>
{
    public async Task<GetSectorsByInstitutionResult> HandleAsync(GetSectorsByInstitutionQuery query)
    {
        if (!query.InstitutionId.HasValue)
        {
            throw new BusinessException("GetSectorsByInstitution", "Necessário informar a insituição para buscar os setores.");
        }

        var orderBy = BuildOrder(query);

        string sql = $@"               
                WITH Record AS (
                    SELECT isec.Id, 
                	isec.Name, 
                	isec.InstitutionId, 
                	isec.IsCriticalCare,
                	isec.UpdatedOn,
                	isec.CreatedOn,
                	isp.Name AS CategoryName,
                	isp.Id AS CategoryId,
                	ROW_NUMBER() OVER ({orderBy}) AS NumberLine,
                    COUNT(*) OVER() AS TotalRows
                    FROM Institutions.Sector isec
                	INNER JOIN Institutions.SectorCategory isp on isp.Id = isec.CategoryId
                	WHERE
                	 isec.DeletedOn IS NULL
                     AND isec.InstitutionId = @InstitutionId
                )
                SELECT *
                FROM Record
                WHERE NumberLine BETWEEN @FirstResult AND @LastResult
                ORDER BY NumberLine ASC;

            ";

        var result = new GetSectorsByInstitutionResult
        {
            Page = query.Page,
            PageSize = query.PageSize
        };

        int? total = null;

        using var con = CreateConnection();
        var rows = await con.QueryAsync(sql, query);

        foreach (var row in rows)
        {
            total ??= (int)row.TotalRows;
            result.Itens.Add(new GetSectorsByInstitutionItem
            {
                Id = (Guid)row.Id,
                Name = row.Name,
                CategoryName = row.CategoryName,
                CategoryId = row.CategoryId,
                InstitutionId = (Guid)row.InstitutionId,
                IsCriticalCare = (bool)row.IsCriticalCare,
                CreatedOn = row.CreatedOn as DateTime?,
                UpdatedOn = row.UpdatedOn as DateTime?
            });
        }

        result.TotalCount = total ?? 0;
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        return result;
    }

    private static string BuildOrder(GetSectorsByInstitutionQuery query)
    {

        string column = query.OrderBy switch
        {
            GetSectorsByInstitutionQuery.GetSectorsByInstitutionQueryOrderBy.Name => "isec.[Name]",
            GetSectorsByInstitutionQuery.GetSectorsByInstitutionQueryOrderBy.CreatedOn => "isec.[CreatedOn]",
            _ => "isec.[Name]"
        };

        string direction = query.OrderByDirection == SortDirection.Asc
            ? "ASC"
            : "DESC";

        return $"ORDER BY {column} {direction}";
    }
}

public record GetSectorsByInstitutionQuery : PaginationCriteriaRecordModel, IRequest<GetSectorsByInstitutionResult>
{
    [JsonIgnore]
    public Guid? InstitutionId { get; set; }
    public SortDirection? OrderByDirection { get; set; } = SortDirection.Desc;
    public GetSectorsByInstitutionQueryOrderBy? OrderBy { get; set; } = GetSectorsByInstitutionQueryOrderBy.Name;

    public enum GetSectorsByInstitutionQueryOrderBy
    {
        Name = 1,
        CreatedOn = 3,
    }

    public void SetInstitutionId(Guid institutionId) => InstitutionId = institutionId;
}

public class GetSectorsByInstitutionResult : PartialCollection<GetSectorsByInstitutionItem>, IRequestResult
{
    public GetSectorsByInstitutionResult() { }
    public int TotalPages { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

public record GetSectorsByInstitutionItem
{
    public Guid Id { get; set; }
    public Guid InstitutionId { get; set; }
    public string Name { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; }
    public bool IsCriticalCare { get; set; }
    public DateTime? CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
}
