using System.ComponentModel;

namespace Branef.BRPlantao.Domain.DutyAnnouncements.Enums;

public enum DutyAnnouncementTargetTypeEnum
{
    [Description("Público")]
    Public = 1,

    [Description("Grupo")]
    Group = 2,

    [Description("Direcionado")]
    SpecificDoctor = 3,
}
