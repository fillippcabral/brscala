using Branef.BRPlantao.Application.Common;
using Branef.BRPlantao.Domain.DutyAnnouncements.Enums;
using Branef.BRPlantao.Domain.DutyDefinitions.Enums;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Collections;
using Conecti.Common.Data;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;

namespace Branef.BRPlantao.Application.DutyAnnouncements.QueryHandlers;

public class GetDutyAnnouncementsQueryHandler(IConfiguration configuration)
    : BaseDataAccess(configuration), IRequestHandler<GetDutyAnnouncementsQuery, GetDutyAnnouncementsResult>
{
    public async Task<GetDutyAnnouncementsResult> HandleAsync(GetDutyAnnouncementsQuery query)
    {
        if (string.IsNullOrEmpty(query.UserDoctorAutenticatorId))
        {
            throw new BusinessException("GetDutyAnnouncements", "Necessário informar O UserDoctorAutenticatorId para buscar os anúncios.");
        }

        var orderBy = BuildOrder(query);
        var filters = BuildFilters(query);

        string sql = $@"
            WITH Record AS (
                SELECT DISTINCT
                       da.Id,
                       da.[Description],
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
                       dd.IsCriticalCare,
                       dd.SpecialtyId,
                       ms.[Name] AS SpecialtyName,
                       i.Id AS InstitutionId,
                       i.[Name] AS InstitutionName,
                       dtg.GroupId,
                       g.[Name] AS GroupName,
                       ROW_NUMBER() OVER ({orderBy}) AS NumberLine,
                       COUNT(*) OVER() AS TotalRows
                FROM Duties.DutyAnnouncement da WITH (NOLOCK)
                INNER JOIN Duties.Duty d WITH (NOLOCK) ON d.Id = da.DutyId
                INNER JOIN Duties.DutyDefinition dd WITH (NOLOCK) ON dd.Id = d.DutyDefinitionId
                LEFT JOIN Institutions.Institution i WITH (NOLOCK) ON i.Id = da.InstitutionId
                INNER JOIN Institutions.[Shift] sh WITH (NOLOCK) ON sh.Id = dd.ShiftId
                INNER JOIN Institutions.Sector s WITH (NOLOCK) ON s.Id = da.SectorId
                LEFT JOIN MedicalSpecialties.MedicalSpecialty ms WITH (NOLOCK) ON ms.Id = dd.SpecialtyId
                LEFT JOIN Duties.DutyTargetGroup dtg WITH (NOLOCK) ON dtg.DutyAnnouncementId = da.Id AND dtg.DeletedOn IS NULL
                LEFT JOIN Institutions.[Group] g WITH (NOLOCK) ON g.Id = dtg.GroupId
                LEFT JOIN Users.[User] announcer WITH (NOLOCK) ON announcer.Id = da.AnnouncerUserDoctorId
                LEFT JOIN (
                    SELECT DutyAnnouncementId, InterestedUserDoctorId
                    FROM Duties.DutyApplication WITH (NOLOCK)
                    WHERE DeletedOn IS NULL
                ) app ON app.DutyAnnouncementId = da.Id
                LEFT JOIN Users.[User] interested WITH (NOLOCK) ON interested.Id = app.InterestedUserDoctorId
                -- Join para verificar se o usuário logado é membro do grupo alvo
                LEFT JOIN Users.[User] authUser WITH (NOLOCK) ON authUser.AutenticatorId = @UserDoctorAutenticatorId AND authUser.DeletedOn IS NULL
                LEFT JOIN DoctorAffiliations.DoctorAffiliation daff WITH (NOLOCK) ON daff.UserDoctorId = authUser.Id AND daff.InstitutionId = da.InstitutionId AND daff.DeletedOn IS NULL
                LEFT JOIN Institutions.GroupMember gm WITH (NOLOCK) ON gm.GroupId = dtg.GroupId AND gm.DoctorAffiliationId = daff.Id AND gm.DeletedOn IS NULL
                WHERE da.DeletedOn IS NULL
                  AND da.IsPaused = 0
                  AND d.Blocked = 0
                  AND da.[Status] = 'Open'
                  AND (
                      da.AnnouncementTargetType != 'Group'
                      OR gm.Id IS NOT NULL
                  )
                  AND (da.AnnouncerUserDoctorId IS NULL OR da.AnnouncerUserDoctorId <> authUser.Id)
                  {filters}
            )
            SELECT *
            FROM Record
            WHERE NumberLine BETWEEN @FirstResult AND @LastResult
            ORDER BY NumberLine ASC;";

        var result = new GetDutyAnnouncementsResult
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
            result.Itens.Add(new GetDutyAnnouncementsItem
            {
                Id = (Guid)row.Id,
                Description = row.Description as string,
                DutyExecutionDate = (DateTime)row.DutyExecutionDate,
                DutyName = row.DutyName,
                ShiftName = row.ShiftName,
                ShiftStartTime = row.ShiftStartTime,
                ShiftEndTime = row.ShiftEndTime,
                ShiftColorHex = row.ShiftColorHex as string,
                AnnouncementTargetType = Enum.Parse<DutyAnnouncementTargetTypeEnum>((string)row.AnnouncementTargetType),
                SectorName = row.SectorName,
                Value = (decimal)row.Value,
                ClosesOn = (DateTime)row.ClosesOn,
                Status = Enum.Parse<DutyAnnouncementStatusEnum>((string)row.Status),
                IsExchange = (bool)row.IsExchange,
                AnnouncerUserDoctorId = row.AnnouncerUserDoctorId as string,
                AnnouncerUserDoctorName = row.AnnouncerUserDoctorName as string,
                InterestedUserDoctorId = row.InterestedUserDoctorId as string,
                InterestedUserDoctorName = row.InterestedUserDoctorName as string,
                IsCriticalCare = (bool)row.IsCriticalCare,
                SpecialtyId = row.SpecialtyId,
                SpecialtyName = row.SpecialtyName as string,
                InstitutionId = (Guid)row.InstitutionId,
                InstitutionName = row.InstitutionName as string,
                GroupId = row.GroupId as Guid?,
                GroupName = row.GroupName as string
            });
        }

        result.TotalCount = total ?? 0;
        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        return result;
    }

    private static string BuildFilters(GetDutyAnnouncementsQuery query)
    {
        var filters = new List<string>();

        if (query.InstitutionId.HasValue)
        {
            filters.Add("AND da.InstitutionId = @InstitutionId");
        }

        if (query.IsExchange.HasValue)
        {
            filters.Add("AND da.IsExchange = @IsExchange");
        }

        if (query.StartTime.HasValue)
        {
            filters.Add("AND sh.StartTime >= @StartTime");
        }

        if (query.EndTime.HasValue)
        {
            filters.Add("AND sh.EndTime <= @EndTime");
        }

        if (query.DutyExecutionDate.HasValue)
        {
            filters.Add("AND da.DutyExecutionDate = @DutyExecutionDate");
        }

        if (query.GroupIds?.Count > 0)
        {
            filters.Add("AND dtg.GroupId IN @GroupIds");
        }

        if (query.SpecialtyIds?.Count > 0)
        {
            filters.Add("AND dd.SpecialtyId IN @SpecialtyIds");
        }

        if (query.MinValue.HasValue)
        {
            filters.Add("AND dd.[Value] >= @MinValue");
        }

        if (query.MaxValue.HasValue)
        {
            filters.Add("AND dd.[Value] <= @MaxValue");
        }

        if (query.IsCriticalCare.HasValue)
        {
            filters.Add("AND dd.IsCriticalCare = @IsCriticalCare");
        }

        return string.Join("\n                  ", filters);
    }

    private static string BuildOrder(GetDutyAnnouncementsQuery query)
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

public enum GetDutyAnnouncementsQueryHandlerOrderBy
{
    DutyExecutionDate = 1,
    ClosesOn = 2,
    Value = 3,
    DutyName = 4
}

public record GetDutyAnnouncementsQuery : PaginationCriteriaRecordModel, IRequest<GetDutyAnnouncementsResult>
{
    [BindNever]
    public string? UserDoctorAutenticatorId { get; set; }

    public Guid? InstitutionId { get; set; }
    public TimeSpan? StartTime { get; set; }
    public TimeSpan? EndTime { get; set; }
    public DateTime? DutyExecutionDate { get; set; }
    public DutyDefinitionTypeEnum? DutyDefinitionType { get; set; }
    public List<Guid>? GroupIds { get; set; }
    public List<int>? SpecialtyIds { get; set; }
    public decimal? MinValue { get; set; }
    public decimal? MaxValue { get; set; }
    public bool? IsCriticalCare { get; set; }
    public bool? IsExchange { get; set; }
    public SortDirection? OrderByDirection { get; set; } = SortDirection.Desc;
    public GetDutyAnnouncementsByInstitutionQueryOrderBy? OrderBy { get; set; } = GetDutyAnnouncementsByInstitutionQueryOrderBy.DutyExecutionDate;

}

public class GetDutyAnnouncementsResult : PartialCollection<GetDutyAnnouncementsItem>, IRequestResult
{
    public GetDutyAnnouncementsResult() { }
    public int TotalPages { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

public record GetDutyAnnouncementsItem
{
    public Guid Id { get; set; }
    public string? Description { get; set; }
    public DateTime DutyExecutionDate { get; set; }
    public string DutyName { get; set; } = string.Empty;
    public string ShiftName { get; set; } = string.Empty;
    public string? ShiftColorHex { get; set; }
    public TimeSpan ShiftStartTime { get; set; }
    public TimeSpan ShiftEndTime { get; set; }
    public DutyAnnouncementTargetTypeEnum AnnouncementTargetType { get; set; }
    public string AnnouncementTargetTypeDescription => AnnouncementTargetType.GetDescription();
    public string SectorName { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public DateTime ClosesOn { get; set; }
    public DutyAnnouncementStatusEnum Status { get; set; }
    public string StatusDescription => Status.GetDescription();
    public bool IsExchange { get; set; }
    public string? AnnouncerUserDoctorId { get; set; }
    public string? AnnouncerUserDoctorName { get; set; }
    public string? InterestedUserDoctorId { get; set; }
    public string? InterestedUserDoctorName { get; set; }
    public bool IsCriticalCare { get; set; }
    public int? SpecialtyId { get; set; }
    public string? SpecialtyName { get; set; }
    public Guid InstitutionId { get; set; }
    public string? InstitutionName { get; set; }
    public Guid? GroupId { get; set; }
    public string? GroupName { get; set; }
}
