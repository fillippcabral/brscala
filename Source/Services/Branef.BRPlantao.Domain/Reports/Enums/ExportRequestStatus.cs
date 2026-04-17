using System.ComponentModel;

namespace Branef.BRPlantao.Domain.Reports.Enums;

public enum ExportRequestStatus
{
    [Description("Pendente")]
    Pending = 0,
    [Description("Em processamento")]
    Processing = 1,
    [Description("Concluído")]
    Completed = 2,
    [Description("Falhado")]
    Failed = 3
}
