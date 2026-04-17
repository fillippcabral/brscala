using Branef.BRPlantao.Application.Common;
using Branef.BRPlantao.Domain.Users.Enums;
using Conecti.Common.Collections;
using Conecti.Common.Data;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Text;

namespace Branef.BRPlantao.Application.Users.QueryHandlers;

public class GetUsersQueryHandler : BaseDataAccess, IRequestHandler<GetUsersQuery, GetUsersResult>
{
    private readonly ILogger<GetUsersQueryHandler> _logger;

    public GetUsersQueryHandler(IConfiguration configuration, ILogger<GetUsersQueryHandler> logger)
        : base(configuration)
    {
        _logger = logger;
    }

    public async Task<GetUsersResult> HandleAsync(GetUsersQuery query)
    {
        var orderBy = "ORDER BY u.[Name] DESC";
        var where = BuildConditions(query);

        string sql = $@"
                WITH RecordsRN AS (
                    SELECT
                        u.Id,
                        u.[Name],
                        u.[Email],
                        u.[Phone],
                        u.[Active],
                        u.CreatedOn,
                        u.UpdatedOn,
                        u.LastLoginOn,
                        ROW_NUMBER() OVER({orderBy}) AS NumberLine,
                        COUNT(*) OVER() AS TotalRows
                    FROM Users.[User] AS u WITH(NOLOCK)
                    LEFT JOIN Users.UserBackoffice ub ON ub.Id = u.Id
                    WHERE 1=1 AND u.DeletedOn IS NULL
                    {where}
                )
                SELECT * 
                FROM RecordsRN WITH(NOLOCK)
                WHERE NumberLine BETWEEN @FirstResult AND @LastResult
                ORDER BY NumberLine ASC;";

        var parameters = new
        {
            Type = query.UserType.ToString(),
            query.Name,
            query.Email,
            query.Active,
            query.FirstResult,
            query.LastResult
        };

        using var con = CreateConnection();
        var rows = await con.QueryAsync(sql, parameters);

        var result = new GetUsersResult
        {
            Page = query.Page,
            PageSize = query.PageSize
        };

        int? total = null;

        foreach (var row in rows)
        {
            total ??= (int)row.TotalRows;
            result.Itens.Add(new GetUsersResultItem
            {
                Id = row.Id,
                Name = row.Name,
                Email = row.Email,
                Phone = row.Phone,
                Active = row.Active,
                LastLoginOn = row.LastLoginOn,
                CreatedOn = row.CreatedOn,
                UpdatedOn = row.UpdatedOn
            });
        }

        result.TotalCount = total ?? 0;
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        return result;
    }

    private static string BuildConditions(GetUsersQuery query)
    {
        var sb = new StringBuilder();

        sb.Append(" AND u.[UserType] = @Type");

        if (!string.IsNullOrWhiteSpace(query.Name))
            sb.Append(" AND u.[Name] = @Name");

        if (!string.IsNullOrWhiteSpace(query.Email))
            sb.Append(" AND u.[Email] = @Email");

        if (query.Active.HasValue)
            sb.Append(" AND u.[Active] = @Active");

        return sb.ToString();
    }
}

public class GetUsersResult : PartialCollection<GetUsersResultItem>, IRequestResult
{
    public GetUsersResult() { }
    public GetUsersResult(IEnumerable<GetUsersResultItem> items) : base(items) { }

    public int TotalPages { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

public record GetUsersResultItem
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public bool Active { get; set; }
    public DateTime? LastLoginOn { get; set; }
    public DateTime? CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
}

public record GetUsersQuery : PaginationCriteriaRecordModel, IRequest<GetUsersResult>
{
    [BindRequired]
    public UserTypeEnum UserType { get; set; }

    public string? Name { get; set; }
    public bool? Active { get; set; }
    public string? Email { get; set; }
    public SortDirection? OrderByDirection { get; set; } = SortDirection.Desc;

    public enum GetUsersQueryOrderBy
    {
        Name = 1,
        Email = 2,
        CreatedOn = 3,
    }

    public void SetType(UserTypeEnum type) => UserType = type;
}