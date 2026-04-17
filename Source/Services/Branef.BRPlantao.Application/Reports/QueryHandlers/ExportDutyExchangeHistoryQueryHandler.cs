using Branef.BRPlantao.Application.Reports.Sql;
using Branef.BRPlantao.Domain.DutyAnnouncements.Enums;
using Branef.BRPlantao.SharedKernel.Utils.CsvUtils;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.Reports.QueryHandlers;

public class ExportDutyExchangeHistoryQueryHandler(
    IConfiguration configuration) : BaseDataAccess(configuration),
    IRequestHandler<ExportDutyExchangeHistoryQuery, ExportQueryResult<DutyExchangeHistoryExportItem>>
{
    public async Task<ExportQueryResult<DutyExchangeHistoryExportItem>> HandleAsync(ExportDutyExchangeHistoryQuery query)
    {
        string conditions = ExchangeHistoryReportSql.BuildConditions(
            query.Search, query.UserDoctorId, query.ShiftId, query.SectorId,
            query.Month, query.Year);

        string sql = ExchangeHistoryReportSql.BuildExportQuery(conditions);

        using IDbConnection con = CreateConnection();
        var rows = await con.QueryAsync(sql, query);

        var items = rows.Select(row => new DutyExchangeHistoryExportItem
        {
            DutyExecutionDate = (DateTime)row.DutyExecutionDate,
            AnnouncementTargetType = (string?)row.AnnouncementTargetType,
            AnnouncerDoctorName = (string?)row.AnnouncerDoctorName,
            AnnouncerDoctorEmail = (string?)row.AnnouncerDoctorEmail,
            AnnouncerDoctorCRM = (string?)row.AnnouncerDoctorCRM,
            AnnouncerDoctorState = (string?)row.AnnouncerDoctorState,
            TargetDoctorName = (string?)row.TargetDoctorName,
            TargetDoctorEmail = (string?)row.TargetDoctorEmail,
            TargetDoctorCRM = (string?)row.TargetDoctorCRM,
            TargetDoctorState = (string?)row.TargetDoctorState,
            ShiftName = (string?)row.ShiftName,
            ShiftStartTime = (TimeSpan?)row.ShiftStartTime,
            ShiftEndTime = (TimeSpan?)row.ShiftEndTime,
            Value = (decimal)row.Value,
            ResponsibleUserName = (string?)row.ResponsibleUserName,
            ResponsibleUserEmail = (string?)row.ResponsibleUserEmail,
        }).ToList();

        return new ExportQueryResult<DutyExchangeHistoryExportItem>
        {
            Items = items,
        };
    }
}

public record ExportDutyExchangeHistoryQuery : IRequest<ExportQueryResult<DutyExchangeHistoryExportItem>>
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

public sealed class DutyExchangeHistoryExportItem
{
    [CsvColumn("Data de Execução", Order = 0, Format = "dd/MM/yyyy")]
    public DateTime DutyExecutionDate { get; init; }

    [CsvColumn("Tipo", Order = 1, EnumType = typeof(DutyAnnouncementTargetTypeEnum))]
    public string? AnnouncementTargetType { get; init; }

    [CsvColumn("Médico Anunciante", Order = 2)]
    public string? AnnouncerDoctorName { get; init; }

    [CsvColumn("E-mail", Order = 3)]
    public string? AnnouncerDoctorEmail { get; init; }

    [CsvColumn("CRM", Order = 4)]
    public string? AnnouncerDoctorCRM { get; init; }

    [CsvColumn("UF", Order = 5)]
    public string? AnnouncerDoctorState { get; init; }

    [CsvColumn("Médico Alvo", Order = 6)]
    public string? TargetDoctorName { get; init; }

    [CsvColumn("E-mail", Order = 7)]
    public string? TargetDoctorEmail { get; init; }

    [CsvColumn("CRM", Order = 8)]
    public string? TargetDoctorCRM { get; init; }

    [CsvColumn("UF", Order = 9)]
    public string? TargetDoctorState { get; init; }

    [CsvColumn("Turno", Order = 10)]
    public string? ShiftName { get; init; }

    [CsvColumn("Início", Order = 11, Format = @"hh\:mm")]
    public TimeSpan? ShiftStartTime { get; init; }

    [CsvColumn("Fim", Order = 12, Format = @"hh\:mm")]
    public TimeSpan? ShiftEndTime { get; init; }

    [CsvColumn("Valor", Order = 13, Format = "F2", Prefix = "R$ ")]
    public decimal Value { get; init; }

    [CsvColumn("Responsável", Order = 14)]
    public string? ResponsibleUserName { get; init; }

    [CsvColumn("E-mail Responsável", Order = 15)]
    public string? ResponsibleUserEmail { get; init; }
}
