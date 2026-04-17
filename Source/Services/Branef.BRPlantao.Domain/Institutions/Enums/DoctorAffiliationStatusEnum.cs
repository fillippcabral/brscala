using System.ComponentModel;

namespace Branef.BRPlantao.Domain.Institutions.Enums;

public enum DoctorAffiliationStatusEnum
{
    [Description("Pendente")]
    Pending = 1,

    [Description("Aceito")]
    Accepted = 2,

    [Description("Recusado")]
    Rejected = 3,
}