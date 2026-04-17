using Branef.BRPlantao.Application.Common;
using Branef.BRPlantao.Domain.Institutions.Enums;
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

public class GetAffiliationInvitesByInstitutionIdQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration),
    IRequestHandler<GetInstitutionAffiliationInvitesQuery, GetInstitutionAffiliationInvitesResult>
{
    public async Task<GetInstitutionAffiliationInvitesResult> HandleAsync(GetInstitutionAffiliationInvitesQuery query)
    {
        string conditions = BuildConditions(query);
        string orderBy = BuildOrder(query);

        string sql = $@"
                        WITH Records AS (
                                       SELECT
                                            ai.Id,
                                            ai.UserDoctorId,
                                            ai.UserEmail,
                                            us.[Name],
                                            us.Phone,
                                            ai.Status,
                                            ai.CreatedOn,
                                            ai.AcceptedAt,
                                            ai.RejectedAt,
                                            ROW_NUMBER() OVER ({orderBy}) AS NumberLine,
                                            COUNT(*) OVER() AS TotalRows
                                        FROM DoctorAffiliations.AffiliationInvite ai
                                        LEFT JOIN Users.[User] us ON ai.UserDoctorId = us.Id
                                        WHERE ai.InstitutionId = @InstitutionId
                                        AND ai.DeletedOn IS NULL
                                         {conditions}
                                        )

                                        SELECT *
                                        FROM Records
                                        WHERE NumberLine BETWEEN @FirstResult AND @LastResult
                                        ORDER BY NumberLine ASC;";

        var result = new GetInstitutionAffiliationInvitesResult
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
            result.Itens.Add(new GetInstitutionAffiliationInvitesResultItem
            {
                Id = (Guid)row.Id,
                UserDoctorId = (string?)row.UserDoctorId,
                UserEmail = (string)row.UserEmail,
                Name = (string?)row.Name,
                Phone = (string?)row.Phone,
                Status = Enum.Parse<DoctorAffiliationStatusEnum>((string)row.Status),
                CreatedOn = (DateTime)row.CreatedOn,
                AcceptedAt = (DateTime?)row.AcceptedAt,
                RejectedAt = (DateTime?)row.RejectedAt
            });
        }

        result.TotalCount = total ?? 0;
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        return result;
    }

    private static string BuildConditions(GetInstitutionAffiliationInvitesQuery query)
    {
        var sb = new StringBuilder();

        if (!string.IsNullOrWhiteSpace(query.SearchInput))
            sb.Append(" AND (us.[Name] LIKE '%' + @SearchInput + '%' " +
                            "OR ai.UserEmail LIKE '%' + @SearchInput + '%')");

        if (!string.IsNullOrWhiteSpace(query.Status))
            sb.Append(" AND ai.[Status] = @Status");

        return sb.ToString();
    }

    private static string BuildOrder(GetInstitutionAffiliationInvitesQuery query)
    {
        string column = query.OrderByColumn switch
        {
            GetInstitutionAffiliationInvitesQuery.GetInstitutionAffiliationInvitesQueryOrderBy.Name => "us.[Name]",
            GetInstitutionAffiliationInvitesQuery.GetInstitutionAffiliationInvitesQueryOrderBy.Email => "ai.UserEmail",
            GetInstitutionAffiliationInvitesQuery.GetInstitutionAffiliationInvitesQueryOrderBy.Status => "ai.Status",
            GetInstitutionAffiliationInvitesQuery.GetInstitutionAffiliationInvitesQueryOrderBy.CreatedOn => "ai.CreatedOn",
            _ => "ai.CreatedOn"
        };

        string direction = query.OrderByDirection == SortDirection.Asc
            ? "ASC"
            : "DESC";

        return $"ORDER BY {column} {direction}";
    }
}

public class GetInstitutionAffiliationInvitesResult : PartialCollection<GetInstitutionAffiliationInvitesResultItem>, IRequestResult
{
    public GetInstitutionAffiliationInvitesResult() { }

    public GetInstitutionAffiliationInvitesResult(IEnumerable<GetInstitutionAffiliationInvitesResultItem> items) : base(items) { }

    public int TotalPages { get; set; }
    public int Page { get; init; }
    public int PageSize { get; init; }
}

public record GetInstitutionAffiliationInvitesResultItem
{
    public Guid Id { get; init; }
    public string? UserDoctorId { get; init; }
    public string? UserEmail { get; init; }
    public string? Name { get; init; }
    public string? Phone { get; init; }
    public DoctorAffiliationStatusEnum Status { get; init; }
    public DateTime CreatedOn { get; init; }
    public DateTime? AcceptedAt { get; init; }
    public DateTime? RejectedAt { get; init; }
}

public record GetInstitutionAffiliationInvitesQuery : PaginationCriteriaRecordModel, IRequest<GetInstitutionAffiliationInvitesResult>
{
    [BindNever]
    public Guid InstitutionId { get; set; }
    public string? SearchInput { get; init; }
    public string? Status { get; init; }

    public GetInstitutionAffiliationInvitesQueryOrderBy? OrderByColumn { get; set; } = GetInstitutionAffiliationInvitesQueryOrderBy.CreatedOn;
    public SortDirection? OrderByDirection { get; set; } = SortDirection.Desc;

    public enum GetInstitutionAffiliationInvitesQueryOrderBy
    {
        Name = 1,
        Email = 2,
        Status = 3,
        CreatedOn = 4
    }
}
