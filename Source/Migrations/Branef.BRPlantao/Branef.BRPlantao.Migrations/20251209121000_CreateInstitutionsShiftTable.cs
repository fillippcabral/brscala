using FluentMigrator;

namespace Branef.BRPlantao.Migrations;

[Migration(20251209121000)]
public class CreateInstitutionsShiftTable : Migration
{
    public override void Up()
    {
        Create.Table("Shift").InSchema("Institutions")
            .WithColumn("Id").AsGuid().PrimaryKey()
            .WithColumn("InstitutionId").AsGuid().NotNullable()
            .WithColumn("Name").AsString(100).NotNullable()
            .WithColumn("ColorHex").AsString(7).Nullable()
            .WithColumn("StartTime").AsCustom("time").NotNullable()
            .WithColumn("EndTime").AsCustom("time").NotNullable()
            .WithColumn("CreatedOn").AsDateTime2().NotNullable()
            .WithColumn("UpdatedOn").AsDateTime2().NotNullable()
            .WithColumn("DeletedOn").AsDateTime2().Nullable();

        Create.ForeignKey("FK_Shift_Institution")
            .FromTable("Shift").InSchema("Institutions").ForeignColumn("InstitutionId")
            .ToTable("Institution").InSchema("Institutions").PrimaryColumn("Id");

        Create.Index("IX_Shift_InstitutionId")
            .OnTable("Shift").InSchema("Institutions")
            .OnColumn("InstitutionId").Ascending();

    }

    public override void Down()
    {
        Delete.Index("IX_Shift_InstitutionId")
            .OnTable("Shift").InSchema("Institutions");

        Delete.ForeignKey("FK_Shift_UnitInstitution")
            .OnTable("Shift").InSchema("Institutions");

        Delete.ForeignKey("FK_Shift_Institution")
            .OnTable("Shift").InSchema("Institutions");

        Delete.Table("Shift").InSchema("Institutions");
    }
}
