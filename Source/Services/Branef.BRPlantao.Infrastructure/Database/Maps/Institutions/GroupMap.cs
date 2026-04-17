using Branef.BRPlantao.Domain.Institutions.Entities;
using Branef.BRPlantao.Domain.Institutions.Enums;
using FluentNHibernate.Mapping;
using NHibernate.Type;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.Institutions;

public class GroupMap : ClassMap<Group>
{
    public GroupMap()
    {
        Schema("Institutions");

        Id(x => x.Id).GeneratedBy.Assigned();
        Map(x => x.Name).Length(200).Not.Nullable();
        Map(x => x.Description).Length(200).Nullable();
        Map(x => x.Type).CustomType<EnumStringType<GroupTypeEnum>>().Length(50).Not.Nullable();
        Map(x => x.InstitutionId).Not.Nullable();
        Map(x => x.SpecialtyId).Nullable();
        Map(x => x.SectorId).Nullable();
        Map(x => x.CreatedOn).Not.Nullable();
        Map(x => x.UpdatedOn).Not.Nullable();
        Map(x => x.DeletedOn).Nullable();

        HasMany(x => x.Members).KeyColumn("GroupId").Fetch.Join().AsBag().Inverse().Cascade.AllDeleteOrphan();

    }
}
