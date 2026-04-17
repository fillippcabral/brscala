using FluentMigrator;
namespace Branef.BRPlantao.Migrations;

[Migration(20260111150500)]
public class UpdateAuditLogsTable : Migration
{
    public override void Up()
    {
        Delete.ForeignKey("FK_AuditLog_User")
            .OnTable("AuditLog").InSchema("AuditLogs");

        Delete.ForeignKey("FK_AuditLogInternal_User")
            .OnTable("AuditLogInternal").InSchema("AuditLogs");

        Delete.Table("AuditLogInternal").InSchema("AuditLogs");
        Delete.Table("AuditLog").InSchema("AuditLogs");

        // Recriar tabelas
        Create.Table("AuditLog")
            .InSchema("AuditLogs")
            .WithColumn("Id").AsGuid().NotNullable().PrimaryKey()
            .WithColumn("ApplicationType").AsString(50).NotNullable()
            .WithColumn("EntityId").AsString(255).Nullable().Indexed()
            .WithColumn("ParentEntityId").AsString(255).Nullable()
            .WithColumn("UserAutenticatorId").AsString(50).NotNullable()
            .WithColumn("EntityName").AsString(255).Nullable().Indexed()
            .WithColumn("EventName").AsString(255).Nullable().Indexed()
            .WithColumn("ClientIpAddress").AsString(64).Nullable()
            .WithColumn("KeyName").AsString(128).Nullable().Indexed()
            .WithColumn("Description").AsString(500).Nullable()
            .WithColumn("Message").AsString(1000).Nullable()
            .WithColumn("OldValue").AsCustom("nvarchar(max)").Nullable()
            .WithColumn("CurrentValue").AsCustom("nvarchar(max)").Nullable()
            .WithColumn("CreatedOn").AsDateTime().NotNullable();

        Create.Table("AuditLogInternal")
            .InSchema("AuditLogs")
            .WithColumn("Id").AsGuid().NotNullable().PrimaryKey()
            .WithColumn("ApplicationType").AsString(50).NotNullable()
            .WithColumn("UserAutenticatorId").AsString(50).NotNullable()
            .WithColumn("Method").AsString(10).NotNullable()
            .WithColumn("Route").AsString(1000).NotNullable()
            .WithColumn("IpAddress").AsString(100).NotNullable()
            .WithColumn("StatusCode").AsInt32().NotNullable()
            .WithColumn("CreatedOn").AsDateTime().NotNullable();

        Execute.Sql(@"
            IF EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'Logs')
            BEGIN
                ALTER SCHEMA AuditLogs TRANSFER Logs.NLogger;
                DROP SCHEMA Logs;
            END
        ");
    }

    public override void Down()
    {
        Execute.Sql(@"
            IF EXISTS (SELECT 1 FROM sys.tables t 
                       INNER JOIN sys.schemas s ON t.schema_id = s.schema_id 
                       WHERE s.name = 'AuditLogs' AND t.name = 'NLogger')
            BEGIN
                IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'Logs')
                    CREATE SCHEMA Logs;
                ALTER SCHEMA Logs TRANSFER AuditLogs.NLogger;
            END
        ");

        Delete.ForeignKey("FK_AuditLogInternal_User")
            .OnTable("AuditLogInternal").InSchema("AuditLogs");

        Delete.ForeignKey("FK_AuditLog_User")
            .OnTable("AuditLog").InSchema("AuditLogs");

        Delete.Table("AuditLogInternal").InSchema("AuditLogs");

        Delete.Table("AuditLog").InSchema("AuditLogs");

        Delete.Schema("AuditLogs");
    }
}