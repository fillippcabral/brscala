using System.ComponentModel;

namespace Branef.BRPlantao.Domain.DutySchedules.Enums;

public enum DutyStatusEnum
{
    [Description("Não alocado")]
    NotAssigned = 1,

    [Description("Alocado")]
    Assigned = 2,

    [Description("Anunciado")]
    Announced = 3
}
