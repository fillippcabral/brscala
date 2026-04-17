using Branef.BRPlantao.Domain.Logs;
using Branef.BRPlantao.SharedKernel.Enums;
using FluentNHibernate.Mapping;
using NHibernate.Type;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.AuditLogs;

public class AuditDataAccessMap : ClassMap<AuditDataAccess>
{
    public AuditDataAccessMap()
    {
        Schema("AuditLogs");
        Table("AuditDataAccess");

        Id(x => x.Id).GeneratedBy.Assigned();

        Map(x => x.UserAutenticatorId).Not.Nullable().Length(50);
        Map(x => x.ApplicationType)
            .CustomType<EnumStringType<ApplicationTypeEnum>>()
            .Length(50)
            .Not.Nullable();
        Map(x => x.EntityName).Not.Nullable().Length(255).Indexed();
        Map(x => x.EntityId).Nullable().Length(255).Indexed();
        Map(x => x.Origin).Not.Nullable().Length(100);
        Map(x => x.AccessedOn).Not.Nullable();
    }
}
