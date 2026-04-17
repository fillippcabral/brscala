using System.ComponentModel;

namespace Branef.BRPlantao.Domain.Institutions.Enums;

public enum PublicBondEnum
{
    [Description("Gestora (OS)")]
    Management = 1,

    [Description("Unidade Local (Direto)")]
    LocalUnit = 2,
}