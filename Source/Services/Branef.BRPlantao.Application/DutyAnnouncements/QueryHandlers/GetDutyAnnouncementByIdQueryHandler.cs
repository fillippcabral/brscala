using Branef.BRPlantao.Domain.DutyAnnouncements.Enums;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace Branef.BRPlantao.Application.DutyAnnouncements.QueryHandlers;

public class GetDutyAnnouncementByIdQueryHandler(IConfiguration configuration)
    : BaseDataAccess(configuration), IRequestHandler<GetDutyAnnouncementByIdQuery, GetDutyAnnouncementByIdResult>
{
    public async Task<GetDutyAnnouncementByIdResult> HandleAsync(GetDutyAnnouncementByIdQuery query)
    {
        if (query.Id == Guid.Empty)
        {
            throw new BusinessException("GetDutyAnnouncementById", "Necessário informar o Id do anúncio.");
        }

        string sql = @"
            SELECT da.Id,
                   da.InstitutionId,
                   da.SectorId,
                   s.[Name] AS SectorName,
                   da.DutyId,
                   da.Status,
                   da.AnnouncementTargetType,
                   da.IsExchange,
                   da.DutyExecutionDate,
                   da.ClosesOn,
                   da.IsPaused,
                   da.Description,
                   da.AnnouncerUserDoctorId,
                   announcer.[Name] AS AnnouncerUserDoctorName,
                   da.TargetUserDoctorId,
                   target.[Name] AS TargetUserDoctorName,
                   da.TargetDoctorStatus,
                   da.CreatedOn,
                   da.UpdatedOn,
                   dd.[Name] AS DutyName,
                   sh.[Name] AS ShiftName,
                   sh.ColorHex AS ShiftColorHex,
                   sh.StartTime AS ShiftStartTime,
                   sh.EndTime AS ShiftEndTime,
                   dd.[Value] AS DutyValue,
                   dd.[Description] AS DutyDescription,
                   dd.IsCriticalCare AS DutyIsCriticalCare,
                   i.[Name] AS InstitutionName,
                   ms.[Name] AS SpecialtyName
            FROM Duties.DutyAnnouncement da WITH (NOLOCK)
            INNER JOIN Duties.Duty d WITH (NOLOCK) ON d.Id = da.DutyId
            INNER JOIN Duties.DutyDefinition dd WITH (NOLOCK) ON dd.Id = d.DutyDefinitionId
            INNER JOIN Institutions.[Shift] sh WITH (NOLOCK) ON sh.Id = dd.ShiftId
            INNER JOIN Institutions.Sector s WITH (NOLOCK) ON s.Id = da.SectorId
            INNER JOIN Institutions.Institution i WITH (NOLOCK) ON i.Id = da.InstitutionId
            LEFT JOIN Users.[User] announcer WITH (NOLOCK) ON announcer.Id = da.AnnouncerUserDoctorId
            LEFT JOIN Users.[User] target WITH (NOLOCK) ON target.Id = da.TargetUserDoctorId
            LEFT JOIN MedicalSpecialties.MedicalSpecialty ms WITH (NOLOCK) ON ms.Id = dd.SpecialtyId AND ms.DeletedOn IS NULL
            WHERE da.Id = @Id
              AND da.DeletedOn IS NULL
              AND i.DeletedOn IS NULL;";

        string groupsSql = @"
            SELECT tg.GroupId,
                   g.[Name] AS GroupName
            FROM Duties.DutyTargetGroup tg WITH (NOLOCK)
            INNER JOIN Institutions.[Group] g WITH (NOLOCK) ON g.Id = tg.GroupId
            WHERE tg.DutyAnnouncementId = @Id
              AND tg.DeletedOn IS NULL;";

        using var con = CreateConnection();
        var row = await con.QueryFirstOrDefaultAsync(sql, new { query.Id }) 
            ?? throw new BusinessException("GetDutyAnnouncementById", "Anúncio não encontrado.");

        var result = new GetDutyAnnouncementByIdResult
        {
            Id = (Guid)row.Id,
            InstitutionId = (Guid)row.InstitutionId,
            SectorId = (Guid)row.SectorId,
            SectorName = (string)row.SectorName,
            DutyId = (Guid)row.DutyId,
            Status = Enum.Parse<DutyAnnouncementStatusEnum>((string)row.Status),
            AnnouncementTargetType = Enum.Parse<DutyAnnouncementTargetTypeEnum>((string)row.AnnouncementTargetType),
            IsExchange = (bool)row.IsExchange,
            DutyExecutionDate = (DateTime)row.DutyExecutionDate,
            ClosesOn = (DateTime)row.ClosesOn,
            IsPaused = (bool)row.IsPaused,
            Description = row.Description as string,
            AnnouncerUserDoctorId = row.AnnouncerUserDoctorId as string,
            AnnouncerUserDoctorName = row.AnnouncerUserDoctorName as string,
            TargetUserDoctorId = row.TargetUserDoctorId as string,
            TargetUserDoctorName = row.TargetUserDoctorName as string,
            TargetDoctorStatus = row.TargetDoctorStatus != null
                ? Enum.Parse<TargetDoctorStatusEnum>((string)row.TargetDoctorStatus)
                : null,
            CreatedOn = (DateTime)row.CreatedOn,
            UpdatedOn = row.UpdatedOn as DateTime?,
            DutyName = (string)row.DutyName,
            ShiftName = (string)row.ShiftName,
            ShiftColorHex = (string)row.ShiftColorHex,
            ShiftStartTime = (TimeSpan)row.ShiftStartTime,
            ShiftEndTime = (TimeSpan)row.ShiftEndTime,
            DutyValue = (decimal)row.DutyValue,
            DutyDescription = row.DutyDescription as string,
            DutyIsCriticalCare = (bool)row.DutyIsCriticalCare,
            InstitutionName = (string)row.InstitutionName,
            SpecialtyName = row.SpecialtyName
        };

        var groups = await con.QueryAsync(groupsSql, new { query.Id });
        foreach (var group in groups)
        {
            result.TargetGroups.Add(new GetDutyAnnouncementByIdTargetGroup
            {
                GroupId = (Guid)group.GroupId,
                GroupName = (string)group.GroupName
            });
        }

        return result;
    }
}

public record GetDutyAnnouncementByIdQuery : IRequest<GetDutyAnnouncementByIdResult>
{
    public Guid Id { get; set; }
}

public record GetDutyAnnouncementByIdResult : IRequestResult
{
    public Guid Id { get; set; }
    public Guid InstitutionId { get; set; }
    public Guid SectorId { get; set; }
    public string SectorName { get; set; } = string.Empty;
    public Guid DutyId { get; set; }
    public DutyAnnouncementStatusEnum Status { get; set; }
    public string StatusDescription => Status.GetDescription();
    public DutyAnnouncementTargetTypeEnum AnnouncementTargetType { get; set; }
    public string AnnouncementTargetTypeDescription => AnnouncementTargetType.GetDescription();
    public bool IsExchange { get; set; }
    public DateTime DutyExecutionDate { get; set; }
    public DateTime ClosesOn { get; set; }
    public bool IsPaused { get; set; }
    public string? Description { get; set; }
    public string? AnnouncerUserDoctorId { get; set; }
    public string? AnnouncerUserDoctorName { get; set; }
    public string? TargetUserDoctorId { get; set; }
    public string? TargetUserDoctorName { get; set; }
    public TargetDoctorStatusEnum? TargetDoctorStatus { get; set; }
    public string? TargetDoctorStatusDescription => TargetDoctorStatus?.GetDescription();
    public DateTime CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public string DutyName { get; set; } = string.Empty;
    public string ShiftName { get; set; } = string.Empty;
    public string ShiftColorHex { get; set; } = string.Empty;
    public TimeSpan ShiftStartTime { get; set; }
    public TimeSpan ShiftEndTime { get; set; }
    public decimal DutyValue { get; set; }
    public string? DutyDescription { get; set; }
    public bool DutyIsCriticalCare { get; set; }
    public string InstitutionName { get; set; }
    public string? SpecialtyName { get; set; }

    public List<GetDutyAnnouncementByIdTargetGroup> TargetGroups { get; set; } = [];
}

public record GetDutyAnnouncementByIdTargetGroup
{
    public Guid GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
}
