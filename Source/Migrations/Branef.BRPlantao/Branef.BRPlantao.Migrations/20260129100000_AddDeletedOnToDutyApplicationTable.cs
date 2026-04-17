using FluentMigrator;

namespace Branef.BRPlantao.Migrations;

[Migration(20260129100000)]
public class AddDeletedOnToDutyApplicationTable : Migration
{
    public override void Up()
    {
        Alter.Table("DutyApplication").InSchema("Duties")
            .AddColumn("DeletedOn").AsDateTime2().Nullable();
    }

    public override void Down()
    {
        Delete.Column("DeletedOn").FromTable("DutyApplication").InSchema("Duties");
    }
}
