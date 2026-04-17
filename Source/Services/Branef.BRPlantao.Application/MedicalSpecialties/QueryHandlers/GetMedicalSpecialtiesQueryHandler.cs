using Branef.BRPlantao.Application.Common;
using Conecti.Common.Collections;
using Conecti.Common.Data;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace Branef.BRPlantao.Application.MedicalSpecialties.QueryHandlers;

public class GetMedicalSpecialtiesQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration),
    IRequestHandler<GetMedicalSpecialtiesQuery, GetMedicalSpecialtiesResult>
{
    public async Task<GetMedicalSpecialtiesResult> HandleAsync(GetMedicalSpecialtiesQuery query)
    {
        var orderBy = BuildOrder(query);

        string sql = $@"
                WITH Record AS (
                    SELECT 
                        ms.Id,
                        ms.[Name],
                        ROW_NUMBER() OVER ({orderBy}) AS NumberLine,
                        COUNT(*) OVER() AS TotalRows
                    FROM MedicalSpecialties.MedicalSpecialty ms
                    WHERE ms.DeletedOn IS NULL
                )
                SELECT *
                FROM Record
                WHERE NumberLine BETWEEN @FirstResult AND @LastResult
                ORDER BY NumberLine ASC;";

        var result = new GetMedicalSpecialtiesResult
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
            result.Itens.Add(new GetMedicalSpecialtiesResultItem
            {
                Id = row.Id,
                Name = row.Name
            });
        }

        result.TotalCount = total ?? 0;
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        return result;
    }

    private static string BuildOrder(GetMedicalSpecialtiesQuery query)
    {
        string column = query.OrderBy switch
        {
            GetMedicalSpecialtiesQuery.GetMedicalSpecialtiesQueryOrderBy.Name => "ms.[Name]",
            GetMedicalSpecialtiesQuery.GetMedicalSpecialtiesQueryOrderBy.Id => "ms.[Id]",
            _ => "ms.[Name]"
        };

        string direction = query.OrderByDirection == SortDirection.Asc
            ? "ASC"
            : "DESC";

        return $"ORDER BY {column} {direction}";
    }
}

public class GetMedicalSpecialtiesResult : PartialCollection<GetMedicalSpecialtiesResultItem>, IRequestResult
{
    public GetMedicalSpecialtiesResult() { }

    public GetMedicalSpecialtiesResult(IEnumerable<GetMedicalSpecialtiesResultItem> items) : base(items) { }

    public int TotalPages { get; set; }
    public int Page { get; init; }
    public int PageSize { get; init; }
}

public record GetMedicalSpecialtiesResultItem
{
    public int Id { get; init; }
    public string Name { get; init; }
}

public record GetMedicalSpecialtiesQuery : PaginationCriteriaRecordModel, IRequest<GetMedicalSpecialtiesResult>
{
    public GetMedicalSpecialtiesQueryOrderBy OrderBy { get; set; } = GetMedicalSpecialtiesQueryOrderBy.Name;
    public SortDirection OrderByDirection { get; set; } = SortDirection.Asc;

    public enum GetMedicalSpecialtiesQueryOrderBy
    {
        Name = 0,
        Id = 1
    }
}