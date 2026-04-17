using FluentMigrator;

namespace Branef.BRPlantao.Migrations;

[Migration(20260311120000)]
public class AlterInstitutionStateIdCityIdNullable : Migration
{
    public override void Up()
    {
        Alter.Table("Institution").InSchema("Institutions")
            .AlterColumn("StateId").AsInt64().Nullable();

        Alter.Table("Institution").InSchema("Institutions")
            .AlterColumn("CityId").AsInt64().Nullable();
    }

    public override void Down()
    {
        Alter.Table("Institution").InSchema("Institutions")
            .AlterColumn("StateId").AsInt64().NotNullable();

        Alter.Table("Institution").InSchema("Institutions")
            .AlterColumn("CityId").AsInt64().NotNullable();
    }
}
