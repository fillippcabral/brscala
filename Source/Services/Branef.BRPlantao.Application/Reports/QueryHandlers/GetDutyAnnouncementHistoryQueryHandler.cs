using Branef.BRPlantao.Application.Common;
using Branef.BRPlantao.Application.Reports.Sql;
using Branef.BRPlantao.Application.Shifts.DTOs;
using Conecti.Common.Collections;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.Reports.QueryHandlers;

public class GetDutyAnnouncementHistoryQueryHandler(
    IConfiguration configuration) : BaseDataAccess(configuration),
    IRequestHandler<GetDutyAnnouncementHistoryQuery, GetDutyAnnouncementHistoryResult>
{
    public async Task<GetDutyAnnouncementHistoryResult> HandleAsync(GetDutyAnnouncementHistoryQuery query)
    {
        string conditions = AnnouncementHistoryReportSql.BuildConditions(
            query.Search, query.UserDoctorId, query.ShiftId, query.SectorId,
            query.Month, query.Year);

        string sql = AnnouncementHistoryReportSql.BuildPaginatedQuery(conditions);

        int? total = null;

        using IDbConnection con = CreateConnection();
        var rows = await con.QueryAsync(sql, query);

        var resultItems = new List<GetDutyAnnouncementHistoryItemResult>();

        foreach (var row in rows)
        {
            total ??= (int)row.TotalRows;

            resultItems.Add(new GetDutyAnnouncementHistoryItemResult
            {
                Id = (Guid)row.Id,
                DutyExecutionDate = (DateTime)row.DutyExecutionDate,
                AnnouncementTargetType = (string)row.AnnouncementTargetType,
                Value = (decimal)row.Value,
                SectorName = (string)row.SectorName,
                DoctorName = (string?)row.DoctorName,
                DoctorEmail = (string?)row.DoctorEmail,
                DoctorId = (string?)row.DoctorId,
                DoctorCRM = (string?)row.DoctorCRM,
                DoctorState = (string?)row.DoctorState,
                ResponsibleUserName = (string?)row.ResponsibleUserName,
                ResponsibleUserEmail = (string?)row.ResponsibleUserEmail,
                Shift = new ShiftDto
                {
                    Id = (Guid)row.ShiftId,
                    Name = (string)row.ShiftName,
                    StartTime = (TimeSpan)row.ShiftStartTime,
                    EndTime = (TimeSpan)row.ShiftEndTime,
                    ColorHex = (string)row.ShiftColorHex,
                }
            });
        }

        var result = new GetDutyAnnouncementHistoryResult(resultItems)
        {
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = total ?? 0
        };

        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        return result;
    }

}

public class GetDutyAnnouncementHistoryResult : PartialCollection<GetDutyAnnouncementHistoryItemResult>, IRequestResult
{
    public GetDutyAnnouncementHistoryResult() { }
    public GetDutyAnnouncementHistoryResult(IEnumerable<GetDutyAnnouncementHistoryItemResult> items) : base(items) { }

    public int TotalPages { get; set; }
    public int Page { get; init; }
    public int PageSize { get; init; }
}

public record GetDutyAnnouncementHistoryItemResult
{
    public Guid Id { get; init; }
    public DateTime DutyExecutionDate { get; init; }
    public string AnnouncementTargetType { get; init; }
    public ShiftDto Shift { get; init; }
    public string SectorName { get; init; }
    public decimal Value { get; init; }
    public string? DoctorName { get; init; }
    public string? DoctorEmail { get; init; }
    public string? DoctorId { get; init; }
    public string? DoctorCRM { get; init; }
    public string? DoctorState { get; init; }
    public string? ResponsibleUserName { get; init; }
    public string? ResponsibleUserEmail { get; init; }
}

public record GetDutyAnnouncementHistoryQuery : PaginationCriteriaRecordModel, IRequest<GetDutyAnnouncementHistoryResult>
{
    [BindNever]
    public Guid InstitutionId { get; set; }

    public int? Month { get; init; }
    public int? Year { get; init; }

    public string? Search { get; init; }
    public string? UserDoctorId { get; init; }
    public Guid? ShiftId { get; init; }
    public Guid? SectorId { get; init; }

    [BindNever]
    public string? SearchFormatted => string.IsNullOrWhiteSpace(Search) ? null : $"%{Search}%";
}
