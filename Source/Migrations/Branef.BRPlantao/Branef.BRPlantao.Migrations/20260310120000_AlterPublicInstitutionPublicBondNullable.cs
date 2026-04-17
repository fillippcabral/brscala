using FluentMigrator;

namespace Branef.BRPlantao.Migrations;

[Migration(20260310120000)]
public class AlterPublicInstitutionPublicBondNullable : Migration
{
    public override void Up()
    {
        Alter.Table("PublicInstitution").InSchema("Institutions")
            .AlterColumn("PublicBond").AsString(50).Nullable();
    }

    public override void Down()
    {
        Alter.Table("PublicInstitution").InSchema("Institutions")
            .AlterColumn("PublicBond").AsString(50).NotNullable();
    }
}
