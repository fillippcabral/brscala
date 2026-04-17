using Branef.BRPlantao.Application.Common;
using Branef.BRPlantao.Domain.DutyAnnouncements.Enums;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Collections;
using Conecti.Common.Data;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace Branef.BRPlantao.Application.DutyAnnouncements.QueryHandlers;

public class GetDutyAnnouncementsByInstitutionQueryHandler(IConfiguration configuration)
    : BaseDataAccess(configuration), IRequestHandler<GetDutyAnnouncementsByInstitutionQuery, GetDutyAnnouncementsByInstitutionResult>
{
    public async Task<GetDutyAnnouncementsByInstitutionResult> HandleAsync(GetDutyAnnouncementsByInstitutionQuery query)
    {
        if (query.InstitutionId == Guid.Empty)
        {
            throw new BusinessException("GetDutyAnnouncementsByInstitution", "Necessário informar a instituição para buscar os anúncios.");
        }

        var parameters = new DynamicParameters();
        parameters.Add("InstitutionId", query.InstitutionId);
        parameters.Add("FirstResult", query.FirstResult);
        parameters.Add("LastResult", query.LastResult);

        var orderBy = BuildOrder(query);
        var filters = BuildFilters(query, parameters);

        string sql = $@"
            WITH Record AS (
                SELECT da.Id,
                       da.DutyExecutionDate,
                       dd.[Name] AS DutyName,
                       sh.[Name] AS ShiftName,
	                   sh.StartTime AS ShiftStartTime,
	                   sh.EndTime AS ShiftEndTime,
                       sh.ColorHex AS ShiftColorHex,
                       da.AnnouncementTargetType,
                       s.[Name] AS SectorName,
                       dd.[Value],
                       da.ClosesOn,
                       da.[Status],
                       da.IsExchange,
                       da.AnnouncerUserDoctorId,
                       announcer.[Name] AS AnnouncerUserDoctorName,
                       app.InterestedUserDoctorId,
                       interested.[Name] AS InterestedUserDoctorName,
                       ROW_NUMBER() OVER ({orderBy}) AS NumberLine,
                       COUNT(*) OVER() AS TotalRows
                FROM Duties.DutyAnnouncement da WITH (NOLOCK)
                INNER JOIN Duties.Duty d WITH (NOLOCK) ON d.Id = da.DutyId
                INNER JOIN Duties.DutyDefinition dd WITH (NOLOCK) ON dd.Id = d.DutyDefinitionId
                INNER JOIN Institutions.[Shift] sh WITH (NOLOCK) ON sh.Id = dd.ShiftId
                INNER JOIN Institutions.Sector s WITH (NOLOCK) ON s.Id = da.SectorId
                LEFT JOIN Users.[User] announcer WITH (NOLOCK) ON announcer.Id = da.AnnouncerUserDoctorId
                LEFT JOIN (
                    SELECT DutyAnnouncementId, InterestedUserDoctorId
                    FROM Duties.DutyApplication WITH (NOLOCK)
                ) app ON app.DutyAnnouncementId = da.Id
                LEFT JOIN Users.[User] interested WITH (NOLOCK) ON interested.Id = app.InterestedUserDoctorId
                WHERE da.DeletedOn IS NULL
                  AND da.InstitutionId = @InstitutionId
                  {filters}
            )
            SELECT *
            FROM Record
            WHERE NumberLine BETWEEN @FirstResult AND @LastResult
            ORDER BY NumberLine ASC;";

        var result = new GetDutyAnnouncementsByInstitutionResult
        {
            Page = query.Page,
            PageSize = query.PageSize
        };

        int? total = null;

        using var con = CreateConnection();

        var rows = await con.QueryAsync(sql, parameters);

        foreach (var row in rows)
        {
            total ??= (int)row.TotalRows;
            result.Itens.Add(new GetDutyAnnouncementsByInstitutionItem
            {
                Id = (Guid)row.Id,
                DutyExecutionDate = (DateTime)row.DutyExecutionDate,
                DutyName = row.DutyName,
                ShiftName = row.ShiftName,
                ShiftColorHex = row.ShiftColorHex,
                ShiftStartTime = row.ShiftStartTime,
                ShiftEndTime = row.ShiftEndTime,
                AnnouncementTargetType = Enum.Parse<DutyAnnouncementTargetTypeEnum>((string)row.AnnouncementTargetType),
                SectorName = row.SectorName,
                Value = (decimal)row.Value,
                ClosesOn = (DateTime)row.ClosesOn,
                Status = Enum.Parse<DutyAnnouncementStatusEnum>((string)row.Status),
                AnnouncerUserDoctorId = row.AnnouncerUserDoctorId as string,
                AnnouncerUserDoctorName = row.AnnouncerUserDoctorName as string,
                InterestedUserDoctorId = row.InterestedUserDoctorId as string,
                InterestedUserDoctorName = row.InterestedUserDoctorName as string
            });
        }

        result.TotalCount = total ?? 0;
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        return result;
    }

    private static string BuildFilters(GetDutyAnnouncementsByInstitutionQuery query, DynamicParameters parameters)
    {
        var filters = new List<string>();

        if (query.Month.HasValue)
        {
            filters.Add("AND MONTH(da.DutyExecutionDate) = @Month");
            parameters.Add("Month", query.Month.Value);
        }

        if (query.Year.HasValue)
        {
            filters.Add("AND YEAR(da.DutyExecutionDate) = @Year");
            parameters.Add("Year", query.Year.Value);
        }

        if (query.ShiftId.HasValue)
        {
            filters.Add("AND dd.ShiftId = @ShiftId");
            parameters.Add("ShiftId", query.ShiftId.Value);
        }

        if (query.SpecialtyId.HasValue)
        {
            filters.Add("AND dd.SpecialtyId = @SpecialtyId");
            parameters.Add("SpecialtyId", query.SpecialtyId.Value);
        }

        if (query.SectorId.HasValue)
        {
            filters.Add("AND da.SectorId = @SectorId");
            parameters.Add("SectorId", query.SectorId.Value);
        }

        if (query.Status.HasValue)
        {
            filters.Add("AND da.[Status] = @Status");
            parameters.Add("Status", query.Status.Value.ToString());
        }

        if (query.IsExchange.HasValue)
        {
            filters.Add("AND da.IsExchange = @IsExchange");
            parameters.Add("IsExchange", query.IsExchange.Value);
        }

        return string.Join("\n                  ", filters);
    }

    private static string BuildOrder(GetDutyAnnouncementsByInstitutionQuery query)
    {
        string column = query.OrderBy switch
        {
            GetDutyAnnouncementsByInstitutionQueryOrderBy.DutyExecutionDate => "da.[DutyExecutionDate]",
            GetDutyAnnouncementsByInstitutionQueryOrderBy.ClosesOn => "da.[ClosesOn]",
            GetDutyAnnouncementsByInstitutionQueryOrderBy.Value => "dd.[Value]",
            GetDutyAnnouncementsByInstitutionQueryOrderBy.DutyName => "dd.[Name]",
            _ => "da.[DutyExecutionDate]"
        };

        string direction = query.OrderByDirection == SortDirection.Asc
            ? "ASC"
            : "DESC";

        return $"ORDER BY {column} {direction}";
    }
}

public enum GetDutyAnnouncementsByInstitutionQueryOrderBy
{
    DutyExecutionDate = 1,
    ClosesOn = 2,
    Value = 3,
    DutyName = 4
}

public record GetDutyAnnouncementsByInstitutionRequest : PaginationCriteriaRecordModel
{
    public int? Month { get; set; }
    public int? Year { get; set; }
    public Guid? ShiftId { get; set; }
    public int? SpecialtyId { get; set; }
    public bool? IsExchange { get; set; }
    public Guid? SectorId { get; set; }
    public DutyAnnouncementStatusEnum? Status { get; set; }
    public SortDirection? OrderByDirection { get; set; } = SortDirection.Desc;
    public GetDutyAnnouncementsByInstitutionQueryOrderBy? OrderBy { get; set; } = GetDutyAnnouncementsByInstitutionQueryOrderBy.DutyExecutionDate;
}

public record GetDutyAnnouncementsByInstitutionQuery : PaginationCriteriaRecordModel, IRequest<GetDutyAnnouncementsByInstitutionResult>
{
    public Guid InstitutionId { get; set; }
    public int? Month { get; set; }
    public int? Year { get; set; }
    public Guid? ShiftId { get; set; }
    public int? SpecialtyId { get; set; }
    public Guid? SectorId { get; set; }
    public bool? IsExchange { get; set; }
    public DutyAnnouncementStatusEnum? Status { get; set; }
    public SortDirection? OrderByDirection { get; set; } = SortDirection.Desc;
    public GetDutyAnnouncementsByInstitutionQueryOrderBy? OrderBy { get; set; } = GetDutyAnnouncementsByInstitutionQueryOrderBy.DutyExecutionDate;
}

public class GetDutyAnnouncementsByInstitutionResult : PartialCollection<GetDutyAnnouncementsByInstitutionItem>, IRequestResult
{
    public GetDutyAnnouncementsByInstitutionResult() { }
    public int TotalPages { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

public record GetDutyAnnouncementsByInstitutionItem
{
    public Guid Id { get; set; }
    public DateTime DutyExecutionDate { get; set; }
    public string DutyName { get; set; } = string.Empty;
    public string ShiftName { get; set; } = string.Empty;
    public string ShiftColorHex { get; set; } = string.Empty;
    public TimeSpan ShiftStartTime { get; set; }
    public TimeSpan ShiftEndTime { get; set; }
    public DutyAnnouncementTargetTypeEnum AnnouncementTargetType { get; set; }
    public string AnnouncementTargetTypeDescription => AnnouncementTargetType.GetDescription();
    public string SectorName { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public DateTime ClosesOn { get; set; }
    public DutyAnnouncementStatusEnum Status { get; set; }
    public string StatusDescription => Status.GetDescription();
    public string? AnnouncerUserDoctorId { get; set; }
    public string? AnnouncerUserDoctorName { get; set; }
    public string? InterestedUserDoctorId { get; set; }
    public string? InterestedUserDoctorName { get; set; }
    public bool IsExchange { get; set; }
}
