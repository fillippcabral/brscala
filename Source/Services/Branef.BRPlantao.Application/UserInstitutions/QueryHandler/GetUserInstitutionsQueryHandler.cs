using Branef.BRPlantao.Application.Common;
using System.Text;
using Conecti.Common.Collections;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace Branef.BRPlantao.Application.UserInstitutions.QueryHandler;

public class GetUserInstitutionsQueryHandler(IConfiguration configuration)
    : BaseDataAccess(configuration), IRequestHandler<GetUserInstitutionsQuery, GetUserInstitutionsResult>
{
    public async Task<GetUserInstitutionsResult> HandleAsync(GetUserInstitutionsQuery query)
    {
        if (query.InstitutionId == Guid.Empty)
        {
            throw new BusinessException("GetUsersByInstitutionId", "Necessário informar o Id da instituição.");
        }

        var where = BuildConditions(query);

        string sql = $@"
            WITH BaseRecords AS (
                SELECT DISTINCT
                    u.Id,
                    u.[Name],
                    u.Email,
                    u.Phone,
                    u.Active,
                    m.IsResponsible,
                    u.LastLoginOn,
                    u.CreatedOn,
                    u.UpdatedOn
                FROM Users.[User] u WITH (NOLOCK)
                LEFT JOIN Institutions.[Member] m WITH (NOLOCK) ON m.UserInstitutionId = u.Id
                WHERE (m.InstitutionId = @InstitutionId OR m.ParentInstitutionId = @InstitutionId)
                  AND u.DeletedOn IS NULL
                  {where}
            ),
            Records AS (
                SELECT *,
                    ROW_NUMBER() OVER (ORDER BY [Name] ASC) AS NumberLine,
                    COUNT(*) OVER() AS TotalRows
                FROM BaseRecords
            )
            SELECT * FROM Records
            WHERE NumberLine BETWEEN @FirstResult AND @LastResult
            ORDER BY NumberLine ASC;";

        using var con = CreateConnection();
        var rows = await con.QueryAsync(sql, query);

        int? total = null;
        var items = new List<GetUserInstitutionsItem>();

        foreach (var row in rows)
        {
            total ??= (int)row.TotalRows;

            items.Add(new GetUserInstitutionsItem
            {
                Id = (string)row.Id,
                Name = (string)row.Name,
                Email = (string)row.Email,
                Phone = row.Phone as string,
                Active = (bool)row.Active,
                IsResponsible = (bool)row.IsResponsible,
                LastLoginOn = row.LastLoginOn as DateTime?,
                CreatedOn = row.CreatedOn as DateTime?,
                UpdatedOn = row.UpdatedOn as DateTime?
            });
        }

        var result = new GetUserInstitutionsResult(items)
        {
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = total ?? 0
        };

        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        return result;
    }

    private static string BuildConditions(GetUserInstitutionsQuery query)
    {
        var sb = new StringBuilder();

        if (!string.IsNullOrWhiteSpace(query.Name))
            sb.Append(" AND u.[Name] LIKE '%' + @Name + '%'");

        if (!string.IsNullOrWhiteSpace(query.Email))
            sb.Append(" AND u.[Email] LIKE '%' + @Email + '%'");

        if (query.Active.HasValue)
            sb.Append(" AND u.[Active] = @Active");

        return sb.ToString();
    }
}

public record GetUserInstitutionsQuery : PaginationCriteriaRecordModel, IRequest<GetUserInstitutionsResult>
{
    public Guid InstitutionId { get; set; }
    public string? Name { get; set; }
    public string? Email { get; set; }
    public bool? Active { get; set; }
}

public class GetUserInstitutionsResult : PartialCollection<GetUserInstitutionsItem>, IRequestResult
{
    public GetUserInstitutionsResult() { }
    public GetUserInstitutionsResult(IEnumerable<GetUserInstitutionsItem> items) : base(items) { }

    public int TotalPages { get; set; }
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
}

public record GetUserInstitutionsItem
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public bool Active { get; set; }
    public bool IsResponsible { get; set; }
    public DateTime? LastLoginOn { get; set; }
    public DateTime? CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
}
