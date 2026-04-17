using Branef.BRPlantao.Application.Common;
using Conecti.Common.Collections;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.UserDoctors.QueryHandlers;

public class SearchUserDoctorsQueryHandler(
    IConfiguration configuration) : BaseDataAccess(configuration),
    IRequestHandler<SearchUserDoctorsQuery, SearchUserDoctorsResult>
{
    public async Task<SearchUserDoctorsResult> HandleAsync(SearchUserDoctorsQuery query)
    {
        if (string.IsNullOrWhiteSpace(query.Name))
            throw new BusinessException("UserDoctor.NameRequired", "O nome é obrigatório para a busca.");

        const string sql = @"
            WITH Records AS (
                SELECT
                    u.Id,
                    u.[Name],
                    ud.CRM,
                    u.ProfilePictureUrl,
                    ROW_NUMBER() OVER (ORDER BY u.[Name]) AS NumberLine,
                    COUNT(*) OVER() AS TotalRows
                FROM Users.UserDoctor ud
                INNER JOIN Users.[User] u ON ud.Id = u.Id
                WHERE u.[Name] LIKE @NameFormatted
                AND u.DeletedOn IS NULL
            )
            SELECT *
            FROM Records
            WHERE NumberLine BETWEEN @FirstResult AND @LastResult
            ORDER BY NumberLine ASC;";

        int? total = null;

        using IDbConnection con = CreateConnection();
        var rows = await con.QueryAsync(sql, query);

        var resultItems = new List<SearchUserDoctorsItemResult>();

        foreach (var row in rows)
        {
            total ??= (int)row.TotalRows;

            resultItems.Add(new SearchUserDoctorsItemResult
            {
                Id = (string)row.Id,
                Name = (string)row.Name,
                CRM = (string)row.CRM,
                ProfilePictureUrl = (string?)row.ProfilePictureUrl
            });
        }

        var result = new SearchUserDoctorsResult(resultItems)
        {
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = total ?? 0
        };

        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        return result;
    }
}

public class SearchUserDoctorsResult : PartialCollection<SearchUserDoctorsItemResult>, IRequestResult
{
    public SearchUserDoctorsResult() { }
    public SearchUserDoctorsResult(IEnumerable<SearchUserDoctorsItemResult> items) : base(items) { }

    public int TotalPages { get; set; }
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
}

public record SearchUserDoctorsItemResult
{
    public string Id { get; init; }
    public string Name { get; init; }
    public string CRM { get; init; }
    public string? ProfilePictureUrl { get; init; }
}

public record SearchUserDoctorsQuery : PaginationCriteriaRecordModel, IRequest<SearchUserDoctorsResult>
{
    public string? Name { get; init; }

    [BindNever]
    public string NameFormatted => $"%{Name}%";
}
