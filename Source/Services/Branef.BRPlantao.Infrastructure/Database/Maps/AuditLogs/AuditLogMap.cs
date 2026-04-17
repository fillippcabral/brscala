using Branef.BRPlantao.Domain.Logs;
using Branef.BRPlantao.SharedKernel.Enums;
using FluentNHibernate.Mapping;
using NHibernate.Type;

namespace Branef.BRPlantao.Infrastructure.Database.Maps.AuditLogs;

public class AuditLogMap : ClassMap<AuditLog>
{
    public AuditLogMap()
    {
        Schema("AuditLogs");
        Table("AuditLog");

        Id(x => x.Id).GeneratedBy.Assigned();

        Map(x => x.EntityId).Nullable().Length(255);
        Map(x => x.ParentEntityId).Nullable().Length(255);
        Map(x => x.UserAutenticatorId).Not.Nullable().Length(50);
        Map(x => x.EntityName).Nullable().Length(255);
        Map(x => x.EventName).Nullable().Length(255);
        Map(x => x.ClientIpAddress).Nullable().Length(64);
        Map(x => x.KeyName).Nullable().Length(128);
        Map(x => x.Description).Nullable().Length(500);
        Map(x => x.Message).Nullable().Length(1000);
        Map(x => x.OldValue).Nullable().CustomSqlType("nvarchar(max)");
        Map(x => x.CurrentValue).Nullable().CustomSqlType("nvarchar(max)");
        Map(x => x.CreatedOn).Column("CreatedOn").Not.Nullable();
        Map(x => x.ApplicationType)
           .CustomType<EnumStringType<ApplicationTypeEnum>>()
           .Length(50)
           .Not.Nullable();
    }
}