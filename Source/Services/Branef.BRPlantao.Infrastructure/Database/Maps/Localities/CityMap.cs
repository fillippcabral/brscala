using Branef.BRPlantao.Domain.Localities;
using FluentNHibernate.Mapping;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.Localities;

public class CityMap : ClassMap<City>
{
    public CityMap()
    {
        Schema("Localities");
        Id(x => x.Id);
        Map(x => x.StateId).Not.Nullable();
        Map(x => x.Name).Not.Nullable();
        Map(x => x.Active).Not.Nullable();
        Map(x => x.CreatedOn).Not.Nullable();
        Map(x => x.UpdatedOn).Not.Nullable();
        Map(x => x.DeletedOn).Nullable();
    }
}
