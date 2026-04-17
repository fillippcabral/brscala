using Branef.BRPlantao.Domain.Notifications;
using Branef.BRPlantao.Domain.Notifications.Repositories;
using Branef.BRPlantao.Infrastructure.EventsBus;
using Branef.BRPlantao.SharedKernel.Enums;
using Conecti.Data;
using Conecti.Notification.Domain;
using Microsoft.Extensions.Configuration;
using NHibernate;
using NHibernate.Linq;

namespace Branef.BRPlantao.Infrastructure.Database.Repositories;

public class NotificationNHRepository(IConfiguration configuration, IUnitOfWorkFactory<ISession> sessionManager, IServiceProvider serviceProvider) : EventBusRepository<Notification>(configuration, sessionManager, serviceProvider), IEmailNotificationRepository
{
    public async Task<NotificationTemplate?> GetTemplatAsync(ApplicationTypeEnum applicationType, string templateKey)
    {
        using (var uow = UnitOfWorkFactory.Get())
        {
            var session = uow.Context;

            var emailTemplate = await session.Query<NotificationTemplate>()
                               .Where(x => x.Name == templateKey)
                               .FirstOrDefaultAsync();
            return emailTemplate;
        }
    }
}
