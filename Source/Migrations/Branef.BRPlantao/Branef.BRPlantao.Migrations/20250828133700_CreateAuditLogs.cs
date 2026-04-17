using FluentMigrator;

namespace Branef.BRPlantao.Migrations
{
    [Migration(20250828133700)]
    public class CreateAuditLogs : Migration
    {
        public override void Up()
        {
            Create.Schema("AuditLogs");

            Create.Table("AuditLog")
             .InSchema("AuditLogs")
             .WithColumn("Id").AsInt32().NotNullable().PrimaryKey().Identity()
             .WithColumn("Date").AsDateTime().NotNullable().Indexed()
             .WithColumn("UserId").AsCustom("nvarchar(50)").ForeignKey("FK_AuditLog_User", "Users", "User", "Id").Nullable()
             .WithColumn("ClientIpAddress").AsString(64).Nullable()
             .WithColumn("EntityName").AsString().NotNullable().Indexed()
             .WithColumn("EventName").AsString().NotNullable().Indexed()
             .WithColumn("Key").AsString(128).NotNullable().Indexed()
             .WithColumn("OldValue").AsCustom("nvarchar(max)").Nullable()
             .WithColumn("CurrentValue").AsCustom("nvarchar(max)").Nullable()
             .WithColumn("EndDate").AsCustom("nvarchar(max)").Nullable();

            Create.Table("AuditLogInternal")
            .InSchema("AuditLogs")
            .WithColumn("Id").AsGuid().PrimaryKey()
            .WithColumn("UserId").AsString(50).NotNullable()
            .WithColumn("IpAddress").AsString(100).NotNullable()
            .WithColumn("Method").AsString(10).NotNullable()
            .WithColumn("Route").AsString(1000).NotNullable()
            .WithColumn("CreatedOn").AsDateTime().NotNullable()
            .WithColumn("StatusCode").AsInt32().NotNullable();

            Create.ForeignKey("FK_AuditLogInternal_User")
                .FromTable("AuditLogInternal").InSchema("AuditLogs") 
                .ForeignColumn("UserId")
                .ToTable("User").InSchema("Users")                   
                .PrimaryColumn("Id");
        }

        public override void Down()
        {
            Delete.Table("AuditLog");
            Delete.ForeignKey("FK_AuditLogInternal_User").OnTable("AuditLogInternal");
            Delete.Table("AuditLogInternal");
            Delete.Schema("AuditLogs");
        }

    }
}
