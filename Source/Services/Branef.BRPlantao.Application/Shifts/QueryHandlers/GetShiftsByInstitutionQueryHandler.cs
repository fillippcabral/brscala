using Branef.BRPlantao.Application.Common;
using Branef.BRPlantao.Application.Shifts.Models;
using Conecti.Common.Collections;
using Conecti.Common.Data;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using static Branef.BRPlantao.Application.Shifts.QueryHandlers.GetShiftsByInstitutionQuery;

namespace Branef.BRPlantao.Application.Shifts.QueryHandlers;

public class GetShiftsByInstitutionQueryHandler(IConfiguration configuration)
    : BaseDataAccess(configuration), IRequestHandler<GetShiftsByInstitutionQuery, GetShiftsByInstitutionResult>
{
    public async Task<GetShiftsByInstitutionResult> HandleAsync(GetShiftsByInstitutionQuery query)
    {
        if (query.InstitutionId == Guid.Empty)
            throw new BusinessException("GetShiftsByInstitution", "Necessário informar a instituição para buscar os turnos.");

        var orderBy = BuildOrder(query);

        string sql = $@"
                WITH Record AS (
                    SELECT sh.Id,
                        sh.Name,
                        sh.InstitutionId,
                        sh.ColorHex,
                        sh.StartTime,
                        sh.EndTime,
                        sh.CreatedOn,
                        sh.UpdatedOn,
                        ROW_NUMBER() OVER ({orderBy}) AS NumberLine,
                        COUNT(*) OVER() AS TotalRows
                    FROM Institutions.Shift sh
                    WHERE sh.DeletedOn IS NULL
                        AND sh.InstitutionId = @InstitutionId
                )
                SELECT *
                FROM Record
                WHERE NumberLine BETWEEN @FirstResult AND @LastResult
                ORDER BY NumberLine ASC;
            ";

        var result = new GetShiftsByInstitutionResult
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
            result.Itens.Add(new ShiftModel
            {
                Id = row.Id,
                Name = row.Name,
                InstitutionId = row.InstitutionId,
                ColorHex = row.ColorHex,
                StartTime = row.StartTime,
                EndTime = row.EndTime,
                CreatedOn = row.CreatedOn,
                UpdatedOn = row.UpdatedOn
            });
        }

        result.TotalCount = total ?? 0;
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        return result;
    }

    private static string BuildOrder(GetShiftsByInstitutionQuery query)
    {
        string column = query.OrderBy switch
        {
            GetShiftsByInstitutionQuery.GetShiftsByInstitutionQueryOrderBy.Name => "sh.[Name]",
            GetShiftsByInstitutionQuery.GetShiftsByInstitutionQueryOrderBy.CreatedOn => "sh.[CreatedOn]",
            _ => "sh.[Name]"
        };

        string direction = query.OrderByDirection == SortDirection.Asc
            ? "ASC"
            : "DESC";

        return $"ORDER BY {column} {direction}";
    }
}

public record GetShiftsByInstitutionRequest : PaginationCriteriaRecordModel
{
    public GetShiftsByInstitutionQueryOrderBy OrderBy { get; set; } = GetShiftsByInstitutionQueryOrderBy.Name;
    public SortDirection OrderByDirection { get; set; } = SortDirection.Asc;
}

public record GetShiftsByInstitutionQuery : PaginationCriteriaRecordModel, IRequest<GetShiftsByInstitutionResult>
{
    public Guid InstitutionId { get; set; }

    public GetShiftsByInstitutionQueryOrderBy OrderBy { get; set; } = GetShiftsByInstitutionQueryOrderBy.Name;
    public SortDirection OrderByDirection { get; set; } = SortDirection.Asc;

    public enum GetShiftsByInstitutionQueryOrderBy
    {
        Name = 0,
        CreatedOn = 1
    }
}

public class GetShiftsByInstitutionResult : PartialCollection<ShiftModel>, IRequestResult
{
    public GetShiftsByInstitutionResult() { }

    public GetShiftsByInstitutionResult(IEnumerable<ShiftModel> items) : base(items) { }

    public int TotalPages { get; set; }
    public int Page { get; init; }
    public int PageSize { get; init; }
}