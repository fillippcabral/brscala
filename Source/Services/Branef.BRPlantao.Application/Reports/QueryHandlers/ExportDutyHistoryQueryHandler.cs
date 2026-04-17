using Branef.BRPlantao.Application.Reports.Sql;
using Branef.BRPlantao.SharedKernel.Utils.CsvUtils;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.Reports.QueryHandlers;

public class ExportDutyHistoryQueryHandler(
    IConfiguration configuration) : BaseDataAccess(configuration),
    IRequestHandler<ExportDutyHistoryQuery, ExportQueryResult<DutyHistoryExportItem>>
{
    public async Task<ExportQueryResult<DutyHistoryExportItem>> HandleAsync(ExportDutyHistoryQuery query)
    {
        string conditions = DutyHistoryReportSql.BuildConditions(
            query.Search, query.UserDoctorId, query.ShiftId, query.SpecialtyId, query.SectorId,
            query.Month, query.Year);

        string sql = DutyHistoryReportSql.BuildExportQuery(conditions);

        using IDbConnection con = CreateConnection();
        var rows = await con.QueryAsync(sql, query);

        var items = rows.Select(row => new DutyHistoryExportItem
        {
            ExecutionDate = (DateTime)row.ExecutionDate,
            DoctorName = (string?)row.DoctorName,
            DoctorEmail = (string?)row.DoctorEmail,
            SpecialtyName = (string?)row.SpecialtyName,
            SectorName = (string?)row.SectorName,
            ShiftName = (string?)row.ShiftName,
            ShiftStartTime = (TimeSpan?)row.ShiftStartTime,
            ShiftEndTime = (TimeSpan?)row.ShiftEndTime,
            Value = (decimal)row.Value,
        }).ToList();

        return new ExportQueryResult<DutyHistoryExportItem>
        {
            Items = items,
        };
    }
}

public record ExportDutyHistoryQuery : IRequest<ExportQueryResult<DutyHistoryExportItem>>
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

public sealed class DutyHistoryExportItem
{
    [CsvColumn("Data de Execução", Order = 0, Format = "dd/MM/yyyy")]
    public DateTime ExecutionDate { get; init; }

    [CsvColumn("Médico", Order = 1)]
    public string? DoctorName { get; init; }

    [CsvColumn("E-mail", Order = 2)]
    public string? DoctorEmail { get; init; }

    [CsvColumn("Especialidade", Order = 3)]
    public string? SpecialtyName { get; init; }

    [CsvColumn("Setor", Order = 4)]
    public string? SectorName { get; init; }

    [CsvColumn("Turno", Order = 5)]
    public string? ShiftName { get; init; }

    [CsvColumn("Início", Order = 6, Format = @"hh\:mm")]
    public TimeSpan? ShiftStartTime { get; init; }

    [CsvColumn("Fim", Order = 7, Format = @"hh\:mm")]
    public TimeSpan? ShiftEndTime { get; init; }

    [CsvColumn("Valor", Order = 8, Format = "F2", Prefix = "R$ ")]
    public decimal Value { get; init; }
}
