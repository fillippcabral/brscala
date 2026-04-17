using Branef.BRPlantao.Application.Common;
using Conecti.Common.Collections;
using Conecti.Common.Data;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace Branef.BRPlantao.Application.Groups.QueryHandlers;

public class GetGroupsByInstitutionQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration), IRequestHandler<GetGroupsByInstitutionQuery, GetGroupsByInstitutionResult>
{
    public async Task<GetGroupsByInstitutionResult> HandleAsync(GetGroupsByInstitutionQuery query)
    {
        if (query.InstitutionId == Guid.Empty)
        {
            throw new BusinessException("GetGroupsByInstitution", "Necessário informar a instituição para buscar os grupos.");
        }

        var orderBy = BuildOrder(query);

        string sql = $@"
                WITH Record AS (
                    SELECT g.Id,
                           g.[Name],
                           g.Description,
                           g.InstitutionId,
                           g.SpecialtyId,
                           ms.Name AS SpecialtyName,
                           g.SectorId,
                           g.[Type],
                           g.UpdatedOn,
                           g.CreatedOn,
                           s.[Name] AS SectorName,
                           ISNULL(mc.MemberCount, 0) AS MemberCount,
                           ROW_NUMBER() OVER ({orderBy}) AS NumberLine,
                           COUNT(*) OVER() AS TotalRows
                    FROM Institutions.[Group] g WITH (NOLOCK)
                    LEFT JOIN Institutions.Sector s ON s.Id = g.SectorId
                    LEFT JOIN MedicalSpecialties.MedicalSpecialty ms ON ms.Id = g.SpecialtyId
                    LEFT JOIN (
                        SELECT GroupId, COUNT(*) AS MemberCount
                        FROM Institutions.GroupMember WITH (NOLOCK)
                        WHERE DeletedOn IS NULL
                        GROUP BY GroupId
                    ) mc ON mc.GroupId = g.Id
                    WHERE g.DeletedOn IS NULL
                      AND g.InstitutionId = @InstitutionId
                )
                SELECT *
                FROM Record
                WHERE NumberLine BETWEEN @FirstResult AND @LastResult
                ORDER BY NumberLine ASC;";

        var result = new GetGroupsByInstitutionResult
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
            result.Itens.Add(new GetGroupsByInstitutionItem
            {
                Id = (Guid)row.Id,
                Name = row.Name,
                Description = row.Description as string,
                InstitutionId = (Guid)row.InstitutionId,
                SpecialtyId = row.SpecialtyId as int?,
                SpecialtyName = row.SpecialtyName as string,
                SectorId = row.SectorId as Guid?,
                SectorName = row.SectorName as string,
                Type = row.Type,
                MemberCount = (int)row.MemberCount,
                CreatedOn = row.CreatedOn as DateTime?,
                UpdatedOn = row.UpdatedOn as DateTime?
            });
        }

        result.TotalCount = total ?? 0;
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        return result;
    }

    private static string BuildOrder(GetGroupsByInstitutionQuery query)
    {
        string column = query.OrderBy switch
        {
            GetGroupsByInstitutionQueryOrderBy.Name => "g.[Name]",
            GetGroupsByInstitutionQueryOrderBy.CreatedOn => "g.[CreatedOn]",
            _ => "g.[Name]"
        };

        string direction = query.OrderByDirection == SortDirection.Asc
            ? "ASC"
            : "DESC";

        return $"ORDER BY {column} {direction}";
    }
}

public enum GetGroupsByInstitutionQueryOrderBy
{
    Name = 1,
    CreatedOn = 3,
}

public record GetGroupsByInstitutionRequest : PaginationCriteriaRecordModel
{
    public SortDirection? OrderByDirection { get; set; } = SortDirection.Desc;
    public GetGroupsByInstitutionQueryOrderBy? OrderBy { get; set; } = GetGroupsByInstitutionQueryOrderBy.Name;
}

public record GetGroupsByInstitutionQuery : PaginationCriteriaRecordModel, IRequest<GetGroupsByInstitutionResult>
{
    public Guid InstitutionId { get; set; }
    public SortDirection? OrderByDirection { get; set; } = SortDirection.Desc;
    public GetGroupsByInstitutionQueryOrderBy? OrderBy { get; set; } = GetGroupsByInstitutionQueryOrderBy.Name;
}

public class GetGroupsByInstitutionResult : PartialCollection<GetGroupsByInstitutionItem>, IRequestResult
{
    public GetGroupsByInstitutionResult() { }
    public int TotalPages { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

public record GetGroupsByInstitutionItem
{
    public Guid Id { get; set; }
    public Guid InstitutionId { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public int? SpecialtyId { get; set; }
    public string? SpecialtyName { get; set; }
    public Guid? SectorId { get; set; }
    public string? SectorName { get; set; }
    public string Type { get; set; }
    public int MemberCount { get; set; }
    public DateTime? CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
}
