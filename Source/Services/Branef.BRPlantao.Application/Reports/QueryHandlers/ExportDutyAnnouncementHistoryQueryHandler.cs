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

public class ExportDutyAnnouncementHistoryQueryHandler(
    IConfiguration configuration) : BaseDataAccess(configuration),
    IRequestHandler<ExportDutyAnnouncementHistoryQuery, ExportQueryResult<DutyAnnouncementHistoryExportItem>>
{
    public async Task<ExportQueryResult<DutyAnnouncementHistoryExportItem>> HandleAsync(ExportDutyAnnouncementHistoryQuery query)
    {
        string conditions = AnnouncementHistoryReportSql.BuildConditions(
            query.Search, query.UserDoctorId, query.ShiftId, query.SectorId,
            query.Month, query.Year);

        string sql = AnnouncementHistoryReportSql.BuildExportQuery(conditions);

        using IDbConnection con = CreateConnection();
        var rows = await con.QueryAsync(sql, query);

        var items = rows.Select(row => new DutyAnnouncementHistoryExportItem
        {
            DutyExecutionDate = (DateTime)row.DutyExecutionDate,
            AnnouncementTargetType = (string?)row.AnnouncementTargetType,
            DoctorName = (string?)row.DoctorName,
            DoctorEmail = (string?)row.DoctorEmail,
            DoctorCRM = (string?)row.DoctorCRM,
            DoctorState = (string?)row.DoctorState,
            SectorName = (string?)row.SectorName,
            ShiftName = (string?)row.ShiftName,
            ShiftStartTime = (TimeSpan?)row.ShiftStartTime,
            ShiftEndTime = (TimeSpan?)row.ShiftEndTime,
            Value = (decimal)row.Value,
            ResponsibleUserName = (string?)row.ResponsibleUserName,
            ResponsibleUserEmail = (string?)row.ResponsibleUserEmail,
        }).ToList();

        return new ExportQueryResult<DutyAnnouncementHistoryExportItem>
        {
            Items = items,
        };
    }
}

public record ExportDutyAnnouncementHistoryQuery : IRequest<ExportQueryResult<DutyAnnouncementHistoryExportItem>>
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

public sealed class DutyAnnouncementHistoryExportItem
{
    [CsvColumn("Data de Execução", Order = 0, Format = "dd/MM/yyyy")]
    public DateTime DutyExecutionDate { get; init; }

    [CsvColumn("Tipo", Order = 1, EnumType = typeof(DutyAnnouncementTargetTypeEnum))]
    public string? AnnouncementTargetType { get; init; }

    [CsvColumn("Médico", Order = 2)]
    public string? DoctorName { get; init; }

    [CsvColumn("E-mail", Order = 3)]
    public string? DoctorEmail { get; init; }

    [CsvColumn("CRM", Order = 4)]
    public string? DoctorCRM { get; init; }

    [CsvColumn("UF", Order = 5)]
    public string? DoctorState { get; init; }

    [CsvColumn("Setor", Order = 6)]
    public string? SectorName { get; init; }

    [CsvColumn("Turno", Order = 7)]
    public string? ShiftName { get; init; }

    [CsvColumn("Início", Order = 8, Format = @"hh\:mm")]
    public TimeSpan? ShiftStartTime { get; init; }

    [CsvColumn("Fim", Order = 9, Format = @"hh\:mm")]
    public TimeSpan? ShiftEndTime { get; init; }

    [CsvColumn("Valor", Order = 10, Format = "F2", Prefix = "R$ ")]
    public decimal Value { get; init; }

    [CsvColumn("Responsável", Order = 11)]
    public string? ResponsibleUserName { get; init; }

    [CsvColumn("E-mail Responsável", Order = 12)]
    public string? ResponsibleUserEmail { get; init; }
}
