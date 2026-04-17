using Branef.BRPlantao.Application.Common;
using Branef.BRPlantao.Application.Shifts.DTOs;
using Branef.BRPlantao.Domain.DutyDefinitions.Enums;
using Branef.BRPlantao.Domain.DutySchedules.Enums;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Collections;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace Branef.BRPlantao.Application.DutySchedules.QueryHandlers;

public class GetDutyScheduleByInstitutionIdQueryHandler(
    IConfiguration configuration) : BaseDataAccess(configuration),
    IRequestHandler<GetDutyScheduleByInstitutionIdQuery, GetDutyScheduleByInstitutionIdResult>
{
    public async Task<GetDutyScheduleByInstitutionIdResult> HandleAsync(GetDutyScheduleByInstitutionIdQuery query)
    {
        string conditions = BuildConditions(query);

        string sql = $@"
                            WITH Records AS (
                                SELECT
	                                ds.Id,
	                                d.Id AS DutyId,
	                                d.[Status] AS DutyStatus,
	                                d.ExecutionDate AS DutyExecutionDate,
	                                d.DoctorAssignmentType AS DutyDoctorAssignmentType,
	                                u.[Name] AS DutyDoctorName,
                                    dd.Id AS DutyDefinitionId,
	                                dd.[Name] AS DutyDefinitionName,
	                                dd.[Type] AS DutyDefinitionType,
                                    dd.SpecialtyId AS DutyDefinitionSpecialtyId,
                                    dd.IsCriticalCare AS DutyDefinitionIsCriticalCare,
                                    dd.[Value] AS DutyDefinitionValue,
	                                sh.Id AS ShiftId,
	                                sh.[Name] AS ShiftName,
	                                sh.StartTime AS ShiftStartTime,
	                                sh.EndTime AS ShiftEndTime,
	                                sh.ColorHex AS ShiftColorHex,
                                    ROW_NUMBER() OVER (ORDER BY d.ExecutionDate, sh.StartTime) AS NumberLine,
                                    COUNT(*) OVER() AS TotalRows
                                FROM Duties.DutySchedule ds
                                INNER JOIN Institutions.Institution i ON ds.InstitutionId = i.Id
                                INNER JOIN Duties.Duty d ON d.DutyScheduleId = ds.Id
                                INNER JOIN Duties.DutyDefinition dd ON d.DutyDefinitionId = dd.Id
                                INNER JOIN Institutions.[Shift] sh ON dd.ShiftId = sh.Id
                                LEFT JOIN Users.[User] u ON d.UserDoctorId = u.Id AND u.DeletedOn IS NULL
                                WHERE ds.InstitutionId = @InstitutionId
                                AND dd.SectorId = @SectorId
                                AND d.ExecutionDate BETWEEN @SearchStartDate AND @SearchEndDate
                                AND i.DeletedOn IS NULL
                                AND sh.DeletedOn IS NULL
                                {conditions}
                            )
                            SELECT *
                            FROM Records
                            WHERE NumberLine BETWEEN @FirstResult AND @LastResult
                            ORDER BY NumberLine ASC;
                            ";

        int? total = null;
        Guid? scheduleId = null;

        using IDbConnection con = CreateConnection();
        var rows = await con.QueryAsync(sql, query);

        var resultItems = new List<GetDutyScheduleByIdResultItem>();

        foreach (var row in rows)
        {
            total ??= (int)row.TotalRows;
            scheduleId ??= (Guid)row.Id;

            ShiftDto shift = new()
            {
                Id = (Guid)row.ShiftId,
                Name = (string)row.ShiftName,
                StartTime = (TimeSpan)row.ShiftStartTime,
                EndTime = (TimeSpan)row.ShiftEndTime,
                ColorHex = (string)row.ShiftColorHex,
            };

            resultItems.Add(new GetDutyScheduleByIdResultItem
            {
                DutyId = (Guid)row.DutyId,
                DutyStatus = (DutyStatusEnum)row.DutyStatus,
                DutyExecutionDate = (DateTime)row.DutyExecutionDate,
                DutyDefinitionId = (Guid)row.DutyDefinitionId,
                DutyDefinitionType = (DutyDefinitionTypeEnum)row.DutyDefinitionType,
                DutyDefinitionName = (string)row.DutyDefinitionName,
                DutyDefinitionIsCriticalCare = (bool)row.DutyDefinitionIsCriticalCare,
                DutyDefinitionValue = (decimal)row.DutyDefinitionValue,
                DutyShift = shift,
                DutyDoctorAssignmentType = (DutyDoctorAssignmentTypeEnum?)row.DutyDoctorAssignmentType,
                DutyDoctorName = (string?)row.DutyDoctorName,
                DutyDefinitionSpecialtyId = row.DutyDefinitionSpecialtyId
            });
        }

        var result = new GetDutyScheduleByInstitutionIdResult(resultItems)
        {
            Page = query.Page,
            PageSize = query.PageSize,
            Id = scheduleId ?? Guid.Empty,
            TotalCount = total ?? 0
        };

        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        return result;
    }

    private static string BuildConditions(GetDutyScheduleByInstitutionIdQuery query)
    {
        var sb = new StringBuilder();

        if (query.ShiftId.HasValue)
            sb.Append(" AND sh.Id = @ShiftId");

        if (query.UserDoctorIds.Count != 0)
            sb.Append(" AND d.UserDoctorId IN @UserDoctorIds");

        if (query.DutyDefinitionType.HasValue)
            sb.Append(" AND dd.[Type] = @DutyDefinitionType");

        if (query.DutyStatus.HasValue)
            sb.Append(" AND d.[Status] = @DutyStatus");

        if (query.DutyDoctorAssignmentType.HasValue)
            sb.Append(" AND d.DoctorAssignmentType = @DutyDoctorAssignmentType");

        return sb.ToString();
    }
}

public class GetDutyScheduleByInstitutionIdResult : PartialCollection<GetDutyScheduleByIdResultItem>, IRequestResult
{
    public GetDutyScheduleByInstitutionIdResult() { }
    public GetDutyScheduleByInstitutionIdResult(IEnumerable<GetDutyScheduleByIdResultItem> items) : base(items) { }

    public int TotalPages { get; set; }
    public int Page { get; init; }
    public int PageSize { get; init; }

    public Guid Id { get; init; }
}

public record GetDutyScheduleByIdResultItem
{
    public Guid DutyId { get; init; }
    public DutyStatusEnum DutyStatus { get; init; }
    public DateTime DutyExecutionDate { get; init; }
    public Guid DutyDefinitionId { get; init; }
    public DutyDefinitionTypeEnum DutyDefinitionType { get; init; }
    public string DutyDefinitionName { get; init; }
    public DutyDoctorAssignmentTypeEnum? DutyDoctorAssignmentType { get; init; }
    public int? DutyDefinitionSpecialtyId { get; init; }
    public bool DutyDefinitionIsCriticalCare { get; init; }
    public decimal DutyDefinitionValue { get; init; }
    public string? DutyDoctorName { get; init; }
    public ShiftDto DutyShift { get; init; }
}

public record GetDutyScheduleByInstitutionIdQuery : PaginationCriteriaRecordModel, IRequest<GetDutyScheduleByInstitutionIdResult>
{
    [BindNever]
    public Guid InstitutionId { get; private set; }

    [BindRequired]
    public Guid SectorId { get; init; }

    public DateTime SearchStartDate
    {
        get => _searchStartDate ?? DateTimeUtils.GetFirstDayOfWeek(DateTime.Today);
        init => _searchStartDate = value;
    }

    public DateTime SearchEndDate
    {
        get => _searchEndDate ?? DateTimeUtils.GetLastDayOfWeek(DateTime.Today);
        init => _searchEndDate = value;
    }

    public Guid? ShiftId { get; init; }
    public ICollection<Guid?> UserDoctorIds { get; init; } = [];
    public DutyDefinitionTypeEnum? DutyDefinitionType { get; init; }
    public DutyStatusEnum? DutyStatus { get; init; }
    public DutyDoctorAssignmentTypeEnum? DutyDoctorAssignmentType { get; init; }

    public void SetId(Guid institutionId) => InstitutionId = institutionId;

    #region backing fields

    private DateTime? _searchStartDate;
    private DateTime? _searchEndDate;


    #endregion
}
