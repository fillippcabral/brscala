using FluentMigrator;

namespace Branef.BRPlantao.Migrations;

[Migration(20260417100000)]
public class CreateAuditDataAccessTable : Migration
{
    public override void Up()
    {
        Create.Table("AuditDataAccess")
            .InSchema("AuditLogs")
            .WithColumn("Id").AsGuid().NotNullable().PrimaryKey()
            .WithColumn("UserAutenticatorId").AsString(50).NotNullable()
            .WithColumn("ApplicationType").AsString(50).NotNullable()
            .WithColumn("EntityName").AsString(255).NotNullable().Indexed()
            .WithColumn("EntityId").AsString(255).Nullable().Indexed()
            .WithColumn("Origin").AsString(100).NotNullable()
            .WithColumn("AccessedOn").AsDateTime().NotNullable();
    }

    public override void Down()
    {
        Delete.Table("AuditDataAccess").InSchema("AuditLogs");
    }
}
