using System.ComponentModel;

namespace Branef.BRPlantao.Domain.DutyAnnouncements.Enums;

public enum DutyAnnouncementStatusEnum
{
    [Description("Em Aberto")]
    Open = 1,

    [Description("Pendente Aprovação da gestão")]
    PendingApproval = 2,

    [Description("Aguardando profissional aceitar")]
    PendingUserToAccept = 3,

    [Description("Encerrado")]
    Closed = 4,
}