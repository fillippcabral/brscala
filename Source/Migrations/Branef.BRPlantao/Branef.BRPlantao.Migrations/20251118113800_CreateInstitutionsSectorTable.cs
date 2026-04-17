using FluentMigrator;

namespace Branef.BRPlantao.Migrations;

[Migration(20251118113800)]
public class CreateInstitutionsSectorTable : Migration
{
    public override void Up()
    {

        Create.Table("Sector").InSchema("Institutions")
        .WithColumn("Id").AsGuid().PrimaryKey()
        .WithColumn("InstitutionId").AsGuid().NotNullable()
        .WithColumn("CategoryId").AsInt32().NotNullable()
        .WithColumn("Name").AsString(200).NotNullable()
        .WithColumn("RequiresHighComplexityCare").AsBoolean().NotNullable().WithDefaultValue(false)
        .WithColumn("CreatedOn").AsDateTime2().NotNullable()
        .WithColumn("UpdatedOn").AsDateTime2().NotNullable()
        .WithColumn("DeletedOn").AsDateTime2().Nullable();

        Create.ForeignKey("FK_Sector_Institution")
            .FromTable("Sector").InSchema("Institutions").ForeignColumn("InstitutionId")
            .ToTable("Institution").InSchema("Institutions").PrimaryColumn("Id");

        Create.ForeignKey("FK_Sector_SectorCategory")
            .FromTable("Sector").InSchema("Institutions").ForeignColumn("CategoryId")
            .ToTable("SectorCategory").InSchema("Institutions").PrimaryColumn("Id");

        Create.Index("IX_Sector_InstitutionId")
            .OnTable("Sector").InSchema("Institutions")
            .OnColumn("InstitutionId").Ascending();

        Create.Index("IX_Sector_CategoryId")
            .OnTable("Sector").InSchema("Institutions")
            .OnColumn("CategoryId").Ascending();

    }
    public override void Down()
    {
        Delete.Index("IX_Sector_CategoryId")
        .OnTable("Sector").InSchema("Institutions");

        Delete.Index("IX_Sector_InstitutionId")
            .OnTable("Sector").InSchema("Institutions");

        Delete.ForeignKey("FK_Sector_UnitInstitution")
            .OnTable("Sector").InSchema("Institutions");

        Delete.ForeignKey("FK_Sector_SectorCategory")
            .OnTable("Sector").InSchema("Institutions");

        Delete.ForeignKey("FK_Sector_Institution")
            .OnTable("Sector").InSchema("Institutions");

        Delete.Table("Sector").InSchema("Institutions");

    }
  
}
