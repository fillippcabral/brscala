using Branef.BRPlantao.Application.Common;
using Branef.BRPlantao.Domain.Institutions.Enums;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Collections;
using Conecti.Common.Data;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.ComponentModel;
using System.Text;

namespace Branef.BRPlantao.Application.Institutions.QueryHandlers;

public class GetInstitutionsQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration), IRequestHandler<GetInstitutionsQuery, GetInstitutionsResult>
{
    public async Task<GetInstitutionsResult> HandleAsync(GetInstitutionsQuery query)
    {
        var where = BuildConditions(query); 
        var orderBy = "ORDER BY u.[Name] DESC";

        string sql = $@"
            WITH ResponsibleCTE AS (
                SELECT 
                    r.InstitutionId,
                    ui.[Name] AS ResponsibleName,
                    ui.[Email] AS ResponsibleEmail,
                    ROW_NUMBER() OVER (PARTITION BY r.InstitutionId ORDER BY r.CreatedOn ASC) AS RowNum
                FROM Institutions.[Member] AS r WITH (NOLOCK)
                LEFT JOIN Users.[User] ui ON ui.Id = r.UserInstitutionId
                WHERE r.DeletedOn IS NULL AND r.IsResponsible = 1
            ),
            UnitCountCTE AS (
                SELECT 
                    ui.ParentInstitutionId AS InstitutionId,
                    COUNT(ui.Id) AS UnitCount
                FROM Institutions.UnitInstitution AS ui WITH (NOLOCK)
                INNER JOIN Institutions.Institution AS u ON u.Id = ui.Id
                WHERE u.DeletedOn IS NULL
                GROUP BY ui.ParentInstitutionId
            ),
            Records AS (
                SELECT
                    u.Id,
                    u.[Name],
                    u.CityId,
                    c.[Name] AS CityName,
                    u.StateId,
                    s.[Name] AS StateName,
                    u.ManagementType,
                    COALESCE(pi.CNPJ, hi.CNPJ, ui.CNPJ, NULL) AS CNPJ,
                    u.Active,
                    CASE WHEN uq.UnitCount > 0 THEN 1 ELSE 0 END AS HasUnities,
                    pub.PublicBond,
                    u.CreatedOn,
                    u.UpdatedOn,
                    r.ResponsibleName,
                    r.ResponsibleEmail,
                    ISNULL(uq.UnitCount, 0) AS UnitCount,
                    ROW_NUMBER() OVER ({orderBy}) AS NumberLine,
                    COUNT(*) OVER() AS TotalRows
                FROM Institutions.Institution AS u WITH (NOLOCK)
                LEFT JOIN Institutions.PrivateInstitution AS pi ON pi.Id = u.Id
                LEFT JOIN Institutions.HeadInstitution AS hi ON hi.Id = u.Id
                LEFT JOIN Institutions.UnitInstitution AS ui ON ui.Id = u.Id
                LEFT JOIN Institutions.PublicInstitution AS pub ON pub.Id = u.Id
                LEFT JOIN ResponsibleCTE AS r ON r.InstitutionId = u.Id AND r.RowNum = 1
                LEFT JOIN UnitCountCTE AS uq ON uq.InstitutionId = u.Id
                LEFT JOIN Localities.City AS c ON u.CityId = c.Id
                LEFT JOIN Localities.[State] AS s ON u.StateId = s.Id
                WHERE 1 = 1
                  AND u.DeletedOn IS NULL
                  {where}
            )
            SELECT *
            FROM Records
            WHERE NumberLine BETWEEN @FirstResult AND @LastResult
            ORDER BY NumberLine ASC;";

        var result = new GetInstitutionsResult
        {
            Page = query.Page,
            PageSize = query.PageSize
        };

        int? total = null;

        var parameters = new
        {
            ManagementType = query.ManagementType?.Select(mt => mt.ToString()).ToList(),
            query.Name,
            query.CNPJ,
            query.Active,
            query.StateId,
            query.CityId,
            query.FirstResult,
            query.LastResult
        };

        using var con = CreateConnection();
        var rows = await con.QueryAsync<dynamic>(sql, parameters);

        foreach (var row in rows)
        {
            total ??= (int)row.TotalRows;
            result.Itens.Add(new GetInstitutionsResultItem
            {
                Id = (Guid)row.Id,
                Name = row.Name?.ToString(),
                ManagementType = GetManagementTypeDescription(row.ManagementType),
                ManagementTypeId = row.ManagementType?.ToString(),
                CityName = row.CityName?.ToString(),
                CityId = NumberUtils.GetNullableInt(row.CityId),
                StateName = row.StateName?.ToString(),
                StateId = NumberUtils.GetNullableInt(row.StateId),
                ResponsibleName = row.ResponsibleName?.ToString(),
                ResponsibleEmail = row.ResponsibleEmail?.ToString(),
                CNPJ = row.CNPJ?.ToString(),
                Active = BooleanUtils.GetBoolean(row.Active),
                HasUnities = BooleanUtils.GetBoolean(row.HasUnities),
                UnitCount = NumberUtils.GetNullableInt(row.UnitCount),
                CreatedOn = DateTimeUtils.GetNullableDateTime(row.CreatedOn),
                UpdatedOn = DateTimeUtils.GetNullableDateTime(row.UpdatedOn),
            });
        }

        result.TotalCount = total ?? 0;
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        return result;

    }
    
    private static string BuildConditions(GetInstitutionsQuery query)
    {
        var sb = new StringBuilder();

        if (query.ManagementType != null && query.ManagementType.Any())
            sb.Append(" AND u.ManagementType IN @ManagementType ");

        if (!string.IsNullOrWhiteSpace(query.Name))
            sb.Append(" AND u.Name LIKE '%' + @Name + '%' ");

        if (!string.IsNullOrWhiteSpace(query.CNPJ))
            sb.Append(" AND (pi.CNPJ LIKE '%' + @CNPJ + '%' OR hi.CNPJ LIKE '%' + @CNPJ + '%' OR ui.CNPJ LIKE '%' + @CNPJ + '%') ");

        if (query.Active.HasValue)
            sb.Append(" AND u.Active = @Active ");

        if (query.StateId.HasValue)
            sb.Append(" AND u.StateId = @StateId ");

        if (query.CityId.HasValue)
            sb.Append(" AND u.CityId = @CityId ");

        return sb.ToString();
    }

    private static string? GetManagementTypeDescription(string? managementTypeValue)
    {
        if (string.IsNullOrWhiteSpace(managementTypeValue))
            return null;

        if (!Enum.TryParse<ManagementTypeEnum>(managementTypeValue, true, out var enumValue))
            return managementTypeValue; 

        var fieldInfo = enumValue.GetType().GetField(enumValue.ToString());
        
        if (fieldInfo == null)
            return managementTypeValue;

        var attributes = (DescriptionAttribute[])fieldInfo.GetCustomAttributes(typeof(DescriptionAttribute), false);
        
        return attributes.Length > 0 ? attributes[0].Description : enumValue.ToString();
    }
}

public class GetInstitutionsResult : PartialCollection<GetInstitutionsResultItem>, IRequestResult
{
    public GetInstitutionsResult() { }
    public GetInstitutionsResult(IEnumerable<GetInstitutionsResultItem> items) : base(items) { }
    public int TotalPages { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

public record GetInstitutionsResultItem
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? ManagementType { get; set; }
    public string? ManagementTypeId { get; set; }
    public string? CNPJ { get; set; }
    public string? CityName { get; set; }
    public int? CityId { get; set; }
    public string? StateName { get; set; }
    public int? StateId { get; set; }
    public string? ResponsibleName { get; set; }
    public string? ResponsibleEmail { get; set; }
    public bool Active { get; set; }
    public bool HasUnities { get; set; }
    public int? UnitCount { get; set; }
    public DateTime? CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
}

public record GetInstitutionsQuery : PaginationCriteriaRecordModel, IRequest<GetInstitutionsResult>
{
    public List<ManagementTypeEnum>? ManagementType { get; set; }
    public string? Name { get; set; }
    public bool? Active { get; set; }
    public string? CNPJ { get; set; }
    public int? StateId { get; set; }
    public int? CityId { get; set; }

    public SortDirection? OrderByDirection { get; set; } = SortDirection.Desc;

    public enum GetInstitutionsQueryOrderBy
    {
        Name = 1,
        CNPJ = 2,
        CreatedOn = 3,
    }
}