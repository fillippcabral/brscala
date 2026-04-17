using Branef.BRPlantao.Domain.Localities;
using FluentNHibernate.Mapping;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.Localities;

public class StateMap : ClassMap<State>
{
    public StateMap()
    {
        Schema("Localities");
        Id(x => x.Id);
        Map(x => x.Name).Not.Nullable();
        Map(x => x.Acronym).Not.Nullable();
        Map(x => x.Active).Not.Nullable();
        Map(x => x.CreatedOn).Not.Nullable();
        Map(x => x.UpdatedOn).Not.Nullable();
        Map(x => x.DeletedOn).Nullable();
    }
}