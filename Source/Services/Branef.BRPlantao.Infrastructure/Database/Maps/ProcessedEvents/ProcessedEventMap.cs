using Branef.BRPlantao.Domain.ProcessedEvents;
using FluentNHibernate.Mapping;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.ProcessedEvents
{
    public class ProcessedEventMap : ClassMap<ProcessedEvent>
    {
        public ProcessedEventMap()
        {
            Schema("ProcessedEvents");
            Table("ProcessedEvent");

            Id(x => x.Id).Column("Id").GeneratedBy.GuidComb();

            Map(x => x.MessageId).Length(128).Not.Nullable().UniqueKey("UX_ProcessedEvent_MessageId_Source");
            Map(x => x.Source).Length(256).Not.Nullable().UniqueKey("UX_ProcessedEvent_MessageId_Source");

            Map(x => x.StartedOn).Not.Nullable();
            Map(x => x.ProcessedOn).Nullable();
            Map(x => x.Status).Length(16).Not.Nullable();
            Map(x => x.Error).Nullable();
            Map(x => x.ExpiresOn).Nullable();
        }
    }
}
