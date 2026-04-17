using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Institutions.Enums;
using FluentNHibernate.Mapping;
using NHibernate.Type;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.Institutions;

public class InstitutionMap : ClassMap<Institution>
{
    public InstitutionMap()
    {
        Schema("Institutions");
        Id(x => x.Id).GeneratedBy.Assigned();
        Map(x => x.Name).Not.Nullable();
        Map(x => x.StateId).Nullable();
        Map(x => x.CityId).Nullable();
        Map(x => x.Active).Not.Nullable();
        Map(x => x.Zipcode).Nullable();
        Map(x => x.Street).Nullable();
        Map(x => x.Neighborhood).Nullable();
        Map(x => x.Complement).Nullable();
        Map(x => x.Number).Nullable();

        Map(x => x.ManagementType)
                   .CustomType<EnumStringType<ManagementTypeEnum>>()
                   .Length(50)
                   .Not.Nullable();

        Map(x => x.CreatedOn).Not.Nullable();
        Map(x => x.UpdatedOn).Not.Nullable();
        Map(x => x.DeletedOn).Nullable();

        HasMany(c => c.Sectors).KeyColumn("InstitutionId").Where(" DeletedOn IS NULL ").ExtraLazyLoad().AsSet().BatchSize(15).Inverse().Cascade.AllDeleteOrphan();
        HasMany(c => c.Groups).KeyColumn("InstitutionId").Where(" DeletedOn IS NULL ").ExtraLazyLoad().AsSet().BatchSize(15).Inverse().Cascade.AllDeleteOrphan();
        HasMany(c => c.Shifts).KeyColumn("InstitutionId").Where(" DeletedOn IS NULL ").ExtraLazyLoad().AsSet().BatchSize(15).Inverse().Cascade.AllDeleteOrphan();
        HasMany(c => c.Members).KeyColumn("InstitutionId").Where(" DeletedOn IS NULL ").ExtraLazyLoad().AsSet().BatchSize(15).Inverse().Cascade.AllDeleteOrphan();
    }
}