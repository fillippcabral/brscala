using Branef.BRPlantao.Application.Common;
using Branef.BRPlantao.Domain.DutyAnnouncements.Enums;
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

public class GetDutyAnnouncementsByUserAutenticatorIdQueryHandler(IConfiguration configuration)
    : BaseDataAccess(configuration), IRequestHandler<GetDutyAnnouncementsByUserAutenticatorIdQuery, GetDutyAnnouncementsByUserAutenticatorIdResult>
{
    public async Task<GetDutyAnnouncementsByUserAutenticatorIdResult> HandleAsync(GetDutyAnnouncementsByUserAutenticatorIdQuery query)
    {
        if (string.IsNullOrEmpty(query.UserDoctorAutenticatorId))
        {
            throw new BusinessException("GetDutyAnnouncements", "Necessário informar O UserDoctorAutenticatorId para buscar os anúncios.");
        }

        var orderBy = BuildOrder(query);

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
                       interested.ProfilePictureUrl AS InterestedUserDoctorProfilePictureUrl,
                       interestedDoctor.CRM AS InterestedUserDoctorCRM,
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
                LEFT JOIN Users.UserDoctor interestedDoctor WITH (NOLOCK) ON interestedDoctor.Id = interested.Id
                INNER JOIN Users.[User] authUser WITH (NOLOCK) ON authUser.AutenticatorId = @UserDoctorAutenticatorId AND authUser.DeletedOn IS NULL
                WHERE da.DeletedOn IS NULL
                  AND da.IsPaused = 0
                  AND d.Blocked = 0
                  AND da.[Status] = 'Open'
                  AND da.AnnouncerUserDoctorId = authUser.Id
            )
            SELECT *
            FROM Record
            WHERE NumberLine BETWEEN @FirstResult AND @LastResult
            ORDER BY NumberLine ASC;";

        var result = new GetDutyAnnouncementsByUserAutenticatorIdResult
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
            result.Itens.Add(new GetDutyAnnouncementsByUserAutenticatorItem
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
                InterestedUserDoctorProfilePictureUrl = row.InterestedUserDoctorProfilePictureUrl as string,
                InterestedUserDoctorCRM = row.InterestedUserDoctorCRM as string,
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

    private static string BuildOrder(GetDutyAnnouncementsByUserAutenticatorIdQuery query)
    {
        string column = query.OrderBy switch
        {
            GetDutyAnnouncementsByUserAutenticatorOrderBy.DutyExecutionDate => "da.[DutyExecutionDate]",
            GetDutyAnnouncementsByUserAutenticatorOrderBy.ClosesOn => "da.[ClosesOn]",
            GetDutyAnnouncementsByUserAutenticatorOrderBy.Value => "dd.[Value]",
            GetDutyAnnouncementsByUserAutenticatorOrderBy.DutyName => "dd.[Name]",
            _ => "da.[DutyExecutionDate]"
        };

        string direction = query.OrderByDirection == SortDirection.Asc
            ? "ASC"
            : "DESC";

        return $"ORDER BY {column} {direction}";
    }
}

public enum GetDutyAnnouncementsByUserAutenticatorOrderBy
{
    DutyExecutionDate = 1,
    ClosesOn = 2,
    Value = 3,
    DutyName = 4
}

public record GetDutyAnnouncementsByUserAutenticatorIdQuery : PaginationCriteriaRecordModel, IRequest<GetDutyAnnouncementsByUserAutenticatorIdResult>
{
    [BindNever]
    public string? UserDoctorAutenticatorId { get; set; }

    public SortDirection? OrderByDirection { get; set; } = SortDirection.Desc;
    public GetDutyAnnouncementsByUserAutenticatorOrderBy? OrderBy { get; set; } = GetDutyAnnouncementsByUserAutenticatorOrderBy.DutyExecutionDate;

}

public class GetDutyAnnouncementsByUserAutenticatorIdResult : PartialCollection<GetDutyAnnouncementsByUserAutenticatorItem>, IRequestResult
{
    public GetDutyAnnouncementsByUserAutenticatorIdResult() { }
    public int TotalPages { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}

public record GetDutyAnnouncementsByUserAutenticatorItem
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
    public string? InterestedUserDoctorProfilePictureUrl { get; set; }
    public string? InterestedUserDoctorCRM { get; set; }
    public bool IsCriticalCare { get; set; }
    public int? SpecialtyId { get; set; }
    public string? SpecialtyName { get; set; }
    public Guid InstitutionId { get; set; }
    public string? InstitutionName { get; set; }
    public Guid? GroupId { get; set; }
    public string? GroupName { get; set; }
}
