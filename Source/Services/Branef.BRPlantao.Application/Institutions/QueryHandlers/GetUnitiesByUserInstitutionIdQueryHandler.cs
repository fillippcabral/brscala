using Branef.BRPlantao.Application.Common;
using Conecti.Common.Collections;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace Branef.BRPlantao.Application.Institutions.QueryHandlers;

public class GetUnitiesByUserInstitutionIdQueryHandler(IConfiguration configuration)
    : BaseDataAccess(configuration), IRequestHandler<GetUserInstitutionUnitiesByIdQuery, GetUserInstitutionUnitiesByIdResult>
{
    public async Task<GetUserInstitutionUnitiesByIdResult> HandleAsync(GetUserInstitutionUnitiesByIdQuery query)
    {
        if (string.IsNullOrEmpty(query.UserInstitutionId))
            throw new BusinessException("GetUserInstitutionUnitiesById", "Necessário informar o Id do usuário.");

        if (query.InstitutionId == Guid.Empty)
            throw new BusinessException("GetUserInstitutionUnitiesById", "Necessário informar o Id da instituição.");

        const string sql = @"
            WITH Records AS (
                SELECT
                    ui.Id,
                    ui.ParentInstitutionId,
                    i.[Name],
                    ui.CNPJ,
                    i.Active,
                    i.StateId,
                    s.[Name] AS StateName,
                    i.CityId,
                    c.[Name] AS CityName,
                    i.CreatedOn,
                    i.UpdatedOn,
                    ROW_NUMBER() OVER (ORDER BY i.[Name] ASC) AS NumberLine,
                    COUNT(*) OVER() AS TotalRows
                FROM Institutions.UnitInstitution AS ui WITH (NOLOCK)
                INNER JOIN Institutions.Institution AS i ON i.Id = ui.Id
                LEFT JOIN Localities.[State] s WITH (NOLOCK) ON s.Id = i.StateId
                LEFT JOIN Localities.City c WITH (NOLOCK) ON c.Id = i.CityId
                WHERE i.DeletedOn IS NULL
                  AND EXISTS (
                      SELECT 1 FROM Institutions.[Member] m WITH (NOLOCK)
                      WHERE m.InstitutionId = ui.Id
                        AND m.UserInstitutionId = @UserInstitutionId
                        AND m.ParentInstitutionId = @InstitutionId
                        AND m.DeletedOn IS NULL
                  )
            )
            SELECT *
            FROM Records
            WHERE NumberLine BETWEEN @FirstResult AND @LastResult
            ORDER BY NumberLine ASC;";

        using var con = CreateConnection();
        var rows = await con.QueryAsync(sql, new
        {
            query.UserInstitutionId,
            query.InstitutionId,
            query.FirstResult,
            query.LastResult
        });

        int? total = null;
        var items = new List<GetUserInstitutionUnitiesByIdItem>();

        foreach (var row in rows)
        {
            total ??= (int)row.TotalRows;

            items.Add(new GetUserInstitutionUnitiesByIdItem
            {
                Id = (Guid)row.Id,
                ParentInstitutionId = (Guid)row.ParentInstitutionId,
                Name = (string)row.Name,
                CNPJ = (string)row.CNPJ,
                Active = (bool)row.Active,
                StateId = row.StateId as int?,
                StateName = row.StateName as string,
                CityId = row.CityId as int?,
                CityName = row.CityName as string,
                CreatedOn = row.CreatedOn as DateTime?,
                UpdatedOn = row.UpdatedOn as DateTime?
            });
        }

        var result = new GetUserInstitutionUnitiesByIdResult(items)
        {
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = total ?? 0
        };

        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        return result;
    }
}

public record GetUserInstitutionUnitiesByIdQuery : PaginationCriteriaRecordModel, IRequest<GetUserInstitutionUnitiesByIdResult>
{
    public GetUserInstitutionUnitiesByIdQuery(string userInstitutionId, Guid institutionId)
    {
        UserInstitutionId = userInstitutionId;
        InstitutionId = institutionId;
    }

    public string UserInstitutionId { get; set; } = string.Empty;
    public Guid InstitutionId { get; set; }
}

public class GetUserInstitutionUnitiesByIdResult : PartialCollection<GetUserInstitutionUnitiesByIdItem>, IRequestResult
{
    public GetUserInstitutionUnitiesByIdResult() { }
    public GetUserInstitutionUnitiesByIdResult(IEnumerable<GetUserInstitutionUnitiesByIdItem> items) : base(items) { }

    public int TotalPages { get; set; }
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
}

public record GetUserInstitutionUnitiesByIdItem
{
    public Guid Id { get; set; }
    public Guid ParentInstitutionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CNPJ { get; set; } = string.Empty;
    public bool Active { get; set; }
    public int? StateId { get; set; }
    public string? StateName { get; set; }
    public int? CityId { get; set; }
    public string? CityName { get; set; }
    public DateTime? CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
}
