using System.ComponentModel;

namespace Branef.BRPlantao.Domain.DutyAnnouncements.Enums;

public enum DutyApplicationStatusEnum
{
    [Description("Pendente Aprovação da gestão")]
    PendingInstitutionApproval = 1,

    [Description("Aprovado")]
    Approved = 2,

    [Description("Recusado")]
    Rejected = 3,
}