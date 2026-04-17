using Branef.BRPlantao.SharedKernel.Enums;
using Conecti.Data;
using Conecti.Notification.Domain;

namespace Branef.BRPlantao.Domain.Notifications.Repositories
{
    public interface IEmailNotificationRepository : IRepository<Notification>
    {
        Task<NotificationTemplate?> GetTemplatAsync(ApplicationTypeEnum applicationType, string templateKey);
    }
}
