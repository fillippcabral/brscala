using System.ComponentModel;

namespace Branef.BRPlantao.Domain.Reports.Enums;

public enum ExportReportTypeEnum
{
    [Description("Histórico de Plantões")]
    DutyHistory = 1,
    [Description("Histórico de Anúncios")]
    AnnouncementHistory = 2,
    [Description("Histórico de Trocas")]
    ExchangeHistory = 3,
    [Description("Logs de Auditoria")]
    AuditLogs = 4
}
