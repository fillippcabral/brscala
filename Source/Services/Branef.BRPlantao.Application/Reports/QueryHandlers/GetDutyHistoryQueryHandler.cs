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

public class GetDutyHistoryQueryHandler(
    IConfiguration configuration) : BaseDataAccess(configuration),
    IRequestHandler<GetDutyHistoryQuery, GetDutyHistoryResult>
{
    public async Task<GetDutyHistoryResult> HandleAsync(GetDutyHistoryQuery query)
    {
        string conditions = DutyHistoryReportSql.BuildConditions(
            query.Search, query.UserDoctorId, query.ShiftId, query.SpecialtyId, query.SectorId,
            query.Month, query.Year);

        string sql = DutyHistoryReportSql.BuildPaginatedQuery(conditions);

        int? total = null;

        using IDbConnection con = CreateConnection();
        var rows = await con.QueryAsync(sql, query);

        var resultItems = new List<GetDutyHistoryItemResult>();

        foreach (var row in rows)
        {
            total ??= (int)row.TotalRows;

            resultItems.Add(new GetDutyHistoryItemResult
            {
                Id = (Guid)row.Id,
                ExecutionDate = (DateTime)row.ExecutionDate,
                DoctorName = (string)row.DoctorName,
                DoctorEmail = (string)row.DoctorEmail,
                DoctorId = (string)row.DoctorId,
                Value = (decimal)row.Value,
                SpecialtyName = (string)row.SpecialtyName,
                SectorName = (string)row.SectorName,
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

        var result = new GetDutyHistoryResult(resultItems)
        {
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = total ?? 0
        };

        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        return result;
    }

}

public class GetDutyHistoryResult : PartialCollection<GetDutyHistoryItemResult>, IRequestResult
{
    public GetDutyHistoryResult() { }
    public GetDutyHistoryResult(IEnumerable<GetDutyHistoryItemResult> items) : base(items) { }

    public int TotalPages { get; set; }
    public int Page { get; init; }
    public int PageSize { get; init; }
}

public record GetDutyHistoryItemResult
{
    public Guid Id { get; init; }
    public DateTime ExecutionDate { get; init; }
    public string DoctorName { get; init; }
    public string DoctorEmail { get; init; }
    public string DoctorId { get; init; }
    public decimal Value { get; init; }
    public string SpecialtyName { get; init; }
    public string SectorName { get; init; }
    public ShiftDto Shift { get; init; }
}

public record GetDutyHistoryQuery : PaginationCriteriaRecordModel, IRequest<GetDutyHistoryResult>
{
    [BindNever]
    public Guid InstitutionId { get; set; }

    public int? Month { get; init; }
    public int? Year { get; init; }

    public string? Search { get; init; }
    public string? UserDoctorId { get; init; }
    public Guid? ShiftId { get; init; }
    public int? SpecialtyId { get; init; }
    public Guid? SectorId { get; init; }

    [BindNever]
    public string? SearchFormatted => string.IsNullOrWhiteSpace(Search) ? null : $"%{Search}%";
}
