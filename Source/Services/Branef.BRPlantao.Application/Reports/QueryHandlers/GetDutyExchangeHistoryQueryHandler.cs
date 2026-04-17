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

public class GetDutyExchangeHistoryQueryHandler(
    IConfiguration configuration) : BaseDataAccess(configuration),
    IRequestHandler<GetDutyExchangeHistoryQuery, GetDutyExchangeHistoryResult>
{
    public async Task<GetDutyExchangeHistoryResult> HandleAsync(GetDutyExchangeHistoryQuery query)
    {
        string conditions = ExchangeHistoryReportSql.BuildConditions(
            query.Search, query.UserDoctorId, query.ShiftId, query.SectorId,
            query.Month, query.Year);

        string sql = ExchangeHistoryReportSql.BuildPaginatedQuery(conditions);

        int? total = null;

        using IDbConnection con = CreateConnection();
        var rows = await con.QueryAsync(sql, query);

        var resultItems = new List<GetDutyExchangeHistoryItemResult>();

        foreach (var row in rows)
        {
            total ??= (int)row.TotalRows;

            resultItems.Add(new GetDutyExchangeHistoryItemResult
            {
                Id = (Guid)row.Id,
                DutyExecutionDate = (DateTime)row.DutyExecutionDate,
                AnnouncementTargetType = (string)row.AnnouncementTargetType,
                Value = (decimal)row.Value,
                AnnouncerDoctorName = (string?)row.AnnouncerDoctorName,
                AnnouncerDoctorEmail = (string?)row.AnnouncerDoctorEmail,
                AnnouncerDoctorCRM = (string?)row.AnnouncerDoctorCRM,
                AnnouncerDoctorState = (string?)row.AnnouncerDoctorState,
                TargetDoctorName = (string?)row.TargetDoctorName,
                TargetDoctorEmail = (string?)row.TargetDoctorEmail,
                TargetDoctorCRM = (string?)row.TargetDoctorCRM,
                TargetDoctorState = (string?)row.TargetDoctorState,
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

        var result = new GetDutyExchangeHistoryResult(resultItems)
        {
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = total ?? 0
        };

        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        return result;
    }
}

public class GetDutyExchangeHistoryResult : PartialCollection<GetDutyExchangeHistoryItemResult>, IRequestResult
{
    public GetDutyExchangeHistoryResult() { }
    public GetDutyExchangeHistoryResult(IEnumerable<GetDutyExchangeHistoryItemResult> items) : base(items) { }

    public int TotalPages { get; set; }
    public int Page { get; init; }
    public int PageSize { get; init; }
}

public record GetDutyExchangeHistoryItemResult
{
    public Guid Id { get; init; }
    public DateTime DutyExecutionDate { get; init; }
    public string AnnouncementTargetType { get; init; }
    public ShiftDto Shift { get; init; }
    public decimal Value { get; init; }
    public string? AnnouncerDoctorName { get; init; }
    public string? AnnouncerDoctorEmail { get; init; }
    public string? AnnouncerDoctorCRM { get; init; }
    public string? AnnouncerDoctorState { get; init; }
    public string? TargetDoctorName { get; init; }
    public string? TargetDoctorEmail { get; init; }
    public string? TargetDoctorCRM { get; init; }
    public string? TargetDoctorState { get; init; }
    public string? ResponsibleUserName { get; init; }
    public string? ResponsibleUserEmail { get; init; }
}

public record GetDutyExchangeHistoryQuery : PaginationCriteriaRecordModel, IRequest<GetDutyExchangeHistoryResult>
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
