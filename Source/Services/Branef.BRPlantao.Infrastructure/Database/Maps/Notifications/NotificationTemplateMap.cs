using Conecti.Notification.Domain;
using FluentNHibernate.Mapping;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.Notifications;

public class NotificationTemplateMap : ClassMap<NotificationTemplate>
{
    public NotificationTemplateMap()
    {
        Id(x => x.Id).GeneratedBy.Identity();
        Map(a => a.IsHtml).Not.Nullable();
        Map(a => a.Language).Not.Nullable();
        Map(a => a.Parameters).Nullable();
        Map(a => a.Name).Not.Nullable();
        Map(a => a.Server).Nullable();
        Map(a => a.FromName).Not.Nullable();
        Map(a => a.FromAddress).Not.Nullable();
        Map(a => a.ReplyToAddress).Nullable();
        Map(a => a.BounceAddress).Nullable();
        Map(a => a.Subject).Not.Nullable();
        Map(a => a.Body).Not.Nullable();
        Map(a => a.ClassBuilder).Nullable();
    }
}