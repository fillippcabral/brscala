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

public class GetDoctorAffiliationsByInstitutionIdQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration),
    IRequestHandler<GetInstitutionDoctorAffiliationsQuery, GetInstitutionDoctorAffiliationsResult>
{
    public async Task<GetInstitutionDoctorAffiliationsResult> HandleAsync(GetInstitutionDoctorAffiliationsQuery query)
    {
        string conditions = BuildConditions(query);
        string orderBy = BuildOrder(query);

        string sql = $@"
                        WITH Records AS (
                                       SELECT
                                            da.Id,
                                            da.UserDoctorId,
                                            us.[Name],
                                            us.Phone,
	                                        us.Email,
                                            da.Active,
                                            ROW_NUMBER() OVER ({orderBy}) AS NumberLine,
                                            COUNT(*) OVER() AS TotalRows
                                        FROM DoctorAffiliations.DoctorAffiliation da
                                        INNER JOIN Users.[User] us ON da.UserDoctorId = us.Id
                                        WHERE da.InstitutionId = @InstitutionId
                                        AND da.DeletedOn IS NULL
                                        {conditions}
                                        )

                                        SELECT *
                                        FROM Records
                                        WHERE NumberLine BETWEEN @FirstResult AND @LastResult
                                        ORDER BY NumberLine ASC;";

        var result = new GetInstitutionDoctorAffiliationsResult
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
            result.Itens.Add(new GetInstitutionDoctorAffiliationsResultItem
            {
                Id = (Guid)row.Id,
                UserDoctorId = (string)row.UserDoctorId,
                Name = (string)row.Name,
                Phone = (string)row.Phone,
                Email = (string)row.Email,
                Active = row.Active
            });
        }

        result.TotalCount = total ?? 0;
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        return result;
    }

    private static string BuildConditions(GetInstitutionDoctorAffiliationsQuery query)
    {
        var sb = new StringBuilder();

        if (!string.IsNullOrWhiteSpace(query.SearchInput))
            sb.Append(" AND (us.[Name] LIKE '%' + @SearchInput + '%' " +
                            "OR us.Email LIKE '%' + @SearchInput + '%')");

        return sb.ToString();
    }

    private static string BuildOrder(GetInstitutionDoctorAffiliationsQuery query)
    {
        string column = query.OrderByColumn switch
        {
            GetInstitutionDoctorAffiliationsQuery.GetInstitutionDoctorAffiliationsQueryOrderBy.Name => "us.[Name]",
            GetInstitutionDoctorAffiliationsQuery.GetInstitutionDoctorAffiliationsQueryOrderBy.Phone => "us.Phone",
            _ => "da.[Name]"
        };

        string direction = query.OrderByDirection == SortDirection.Asc
            ? "ASC"
            : "DESC";

        return $"ORDER BY {column} {direction}";
    }
}

public class GetInstitutionDoctorAffiliationsResult : PartialCollection<GetInstitutionDoctorAffiliationsResultItem>, IRequestResult
{
    public GetInstitutionDoctorAffiliationsResult() { }

    public GetInstitutionDoctorAffiliationsResult(IEnumerable<GetInstitutionDoctorAffiliationsResultItem> items) : base(items) { }

    public int TotalPages { get; set; }
    public int Page { get; init; }
    public int PageSize { get; init; }
}

public record GetInstitutionDoctorAffiliationsResultItem
{
    public Guid Id { get; init; }
    public string? UserDoctorId { get; init; }
    public string? Name { get; init; }
    public string? Email { get; init; }
    public string? Phone { get; init; }
    public bool Active { get; init; }
}

public record GetInstitutionDoctorAffiliationsQuery : PaginationCriteriaRecordModel, IRequest<GetInstitutionDoctorAffiliationsResult>
{
    [BindNever]
    public Guid InstitutionId { get; set; }
    public string? SearchInput { get; init; }
    public string? Status { get; init; }

    public GetInstitutionDoctorAffiliationsQueryOrderBy? OrderByColumn { get; set; } = GetInstitutionDoctorAffiliationsQueryOrderBy.Name;
    public SortDirection? OrderByDirection { get; set; } = SortDirection.Asc;

    public enum GetInstitutionDoctorAffiliationsQueryOrderBy
    {
        Name = 1,
        Phone = 2,
        Status = 3,
    }
}