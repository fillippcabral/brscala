using System.ComponentModel;

namespace Branef.BRPlantao.Domain.Users.Enums;

public enum UserTypeEnum
{
    [Description("BackOffice")]
    BackOffice = 1,

    [Description("Instituição")]
    Institution = 2,

    [Description("Médico(a)")]
    Doctor = 3,
}