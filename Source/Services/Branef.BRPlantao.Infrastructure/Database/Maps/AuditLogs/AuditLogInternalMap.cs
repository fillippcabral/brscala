using Branef.BRPlantao.Domain.Logs;
using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.SharedKernel.Enums;
using FluentNHibernate.Mapping;
using NHibernate.Type;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.AuditLogs;

public class AuditLogInternalMap : ClassMap<AuditLogInternal>
{
    public AuditLogInternalMap()
    {
        Schema("AuditLogs");
        Id(x => x.Id).GeneratedBy.GuidComb();

        Map(x => x.UserAutenticatorId).Length(1000).Not.Nullable();
        Map(x => x.ApplicationType)
           .CustomType<EnumStringType<ApplicationTypeEnum>>()
           .Length(50)
           .Not.Nullable();
        Map(x => x.Route).Length(1000).Not.Nullable();
        Map(x => x.IpAddress).Length(50).Nullable();
        Map(x => x.CreatedOn).Not.Nullable();
        Map(x => x.Method).Not.Nullable();
        Map(x => x.StatusCode).Not.Nullable();
    }
}