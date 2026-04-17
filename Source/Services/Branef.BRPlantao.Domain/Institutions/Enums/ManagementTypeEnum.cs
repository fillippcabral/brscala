using System.ComponentModel;

namespace Branef.BRPlantao.Domain.Institutions.Enums;

public enum ManagementTypeEnum
{
    [Description("Privada")]
    Private = 1,

    [Description("Pública")]
    Public = 2,

    [Description("Rede/gestora")]
    Head = 3,

    [Description("Unidade")]
    Unit = 4,
}