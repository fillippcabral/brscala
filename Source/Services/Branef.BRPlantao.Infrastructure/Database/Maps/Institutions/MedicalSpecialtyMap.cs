using Branef.BRPlantao.Domain.MedicalSpecialty;
using FluentNHibernate.Mapping;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.Institutions;

public class MedicalSpecialtyMap : ClassMap<MedicalSpecialty>
{
    public MedicalSpecialtyMap()
    {
        Schema("MedicalSpecialties");

        Id(x => x.Id).GeneratedBy.Assigned();
        Map(x => x.Name).Length(200).Not.Nullable();
        Map(x => x.CreatedOn).Not.Nullable();
        Map(x => x.UpdatedOn).Not.Nullable();
        Map(x => x.DeletedOn).Nullable();

    }
}
