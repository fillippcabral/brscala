using Branef.BRPlantao.Domain.Notifications;
using FluentNHibernate.Mapping;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.Notifications
{
    public class NotificationMap : ClassMap<Notification>
    {
        public NotificationMap()
        {
            Id(x => x.Id);

            Map(x => x.RecipientId).Not.Nullable();
            Map(x => x.TemplateId).Not.Nullable();
            Map(x => x.Title).Length(200).Nullable();
            Map(x => x.Message).Nullable();
            Map(x => x.CreatedOn).Not.Nullable();
            Map(x => x.UpdatedOn).Not.Nullable();
            Map(x => x.DeletedOn).Nullable();
        }
    }
}
