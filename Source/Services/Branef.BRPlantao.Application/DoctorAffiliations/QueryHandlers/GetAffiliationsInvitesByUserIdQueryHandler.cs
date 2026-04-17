using Branef.BRPlantao.Application.Common;
using Conecti.Common.Collections;
using Conecti.Common.Data;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace Branef.BRPlantao.Application.DoctorAffiliations.QueryHandlers;

public class GetAffiliationsInvitesByUserIdQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration),
    IRequestHandler<GetAffiliationsInvitesByUserIdQuery, GetAffiliationsInvitesByUserIdResult>
{
    public async Task<GetAffiliationsInvitesByUserIdResult> HandleAsync(GetAffiliationsInvitesByUserIdQuery query)
    {
        string conditions = BuildConditions(query);
        string orderBy = BuildOrder(query);

        string sql = $@"
                        WITH Records AS (
                                        SELECT
                                            ai.Id,
                                            i.[Name] AS InstitutionName,
                                            us.[Name] AS UserName,
                                            ai.[Status],
                                            ai.CreatedOn,
                                            ROW_NUMBER() OVER ({orderBy}) AS NumberLine,
                                            COUNT(*) OVER() AS TotalRows
                                        FROM DoctorAffiliations.AffiliationInvite ai
                                        INNER JOIN Users.[User] us ON ai.UserDoctorId = us.Id
                                        INNER JOIN Institutions.Institution i ON ai.InstitutionId = i.Id
                                        WHERE ai.UserDoctorId = @UserId
                                        AND ai.[Status] = 'Pending'
                                        AND ai.DeletedOn IS NULL
                                        {conditions}
                                        )

                                        SELECT *
                                        FROM Records
                                        WHERE NumberLine BETWEEN @FirstResult AND @LastResult
                                        ORDER BY NumberLine ASC;";

        var result = new GetAffiliationsInvitesByUserIdResult
        {
            Page = query.Page,
            PageSize = query.PageSize
        };

        int? total = null;

        using IDbConnection con = CreateConnection();
        var rows = await con.QueryAsync(sql, query);

        foreach (var row in rows)
        {
            total ??= (int)row.TotalRows;
            result.Itens.Add(new GetAffiliationsInvitesByUserIdResultItem
            {
                Id = (Guid)row.Id,
                InstitutionName = (string)row.InstitutionName,
                UserName = (string)row.UserName,
                Status = (string)row.Status,
                CreatedOn = row.CreatedOn,
            });
        }

        result.TotalCount = total ?? 0;
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        return result;
    }

    private static string BuildConditions(GetAffiliationsInvitesByUserIdQuery query)
    {
        var sb = new StringBuilder();

        if (!string.IsNullOrWhiteSpace(query.SearchInput))
            sb.Append(" AND (i.[Name] LIKE '%' + @SearchInput + '%')");

        return sb.ToString();
    }

    private static string BuildOrder(GetAffiliationsInvitesByUserIdQuery query)
    {
        string column = query.OrderByColumn switch
        {
            GetAffiliationsInvitesByUserIdQuery.GetInstitutionDoctorAffiliationsQueryOrderBy.Name => "i.[Name]",
            GetAffiliationsInvitesByUserIdQuery.GetInstitutionDoctorAffiliationsQueryOrderBy.Status => "ai.[Status]",
            _ => "ai.CreatedOn"
        };

        string direction = query.OrderByDirection == SortDirection.Asc
            ? "ASC"
            : "DESC";

        return $"ORDER BY {column} {direction}";
    }
}

public class GetAffiliationsInvitesByUserIdResult : PartialCollection<GetAffiliationsInvitesByUserIdResultItem>, IRequestResult
{
    public GetAffiliationsInvitesByUserIdResult() { }

    public GetAffiliationsInvitesByUserIdResult(IEnumerable<GetAffiliationsInvitesByUserIdResultItem> items) : base(items) { }

    public int TotalPages { get; set; }
    public int Page { get; init; }
    public int PageSize { get; init; }
}

public record GetAffiliationsInvitesByUserIdResultItem
{
    public Guid Id { get; init; }
    public string Status { get; init; }
    public string InstitutionName { get; init; }
    public string? UserName { get; init; }
    public DateTime? CreatedOn { get; init; }
}

public record GetAffiliationsInvitesByUserIdQuery : PaginationCriteriaRecordModel, IRequest<GetAffiliationsInvitesByUserIdResult>
{
    [BindNever]
    public string? UserId { get; set; }
    public string? SearchInput { get; init; }
    public string? Status { get; init; }

    public GetInstitutionDoctorAffiliationsQueryOrderBy? OrderByColumn { get; set; } = GetInstitutionDoctorAffiliationsQueryOrderBy.Name;
    public SortDirection? OrderByDirection { get; set; } = SortDirection.Asc;

    public enum GetInstitutionDoctorAffiliationsQueryOrderBy
    {
        Name = 1,
        Status = 2,
    }
}