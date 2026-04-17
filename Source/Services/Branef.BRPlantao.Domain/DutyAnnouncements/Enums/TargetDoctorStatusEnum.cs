using System.ComponentModel;

namespace Branef.BRPlantao.Domain.DutyAnnouncements.Enums;

public enum TargetDoctorStatusEnum
{
    [Description("Aprovação pendente")]
    Pending = 1,

    [Description("Aceito")]
    Accepted = 2,

    [Description("Recusado")]
    Rejected = 3,
}