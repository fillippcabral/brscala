using FluentMigrator;

namespace Branef.BRPlantao.Migrations;

[Migration(20260224120000)]
public class AlterDutyDefinitionSpecialtyIdNullable : Migration
{
    public override void Up()
    {
        Delete.ForeignKey("FK_DutyDefinition_MedicalSpecialty")
            .OnTable("DutyDefinition").InSchema("Duties");

        Alter.Table("DutyDefinition").InSchema("Duties")
            .AlterColumn("SpecialtyId").AsInt32().Nullable();

        Create.ForeignKey("FK_DutyDefinition_MedicalSpecialty")
            .FromTable("DutyDefinition").InSchema("Duties").ForeignColumn("SpecialtyId")
            .ToTable("MedicalSpecialty").InSchema("MedicalSpecialties").PrimaryColumn("Id");
    }

    public override void Down()
    {
        Delete.ForeignKey("FK_DutyDefinition_MedicalSpecialty")
            .OnTable("DutyDefinition").InSchema("Duties");

        Alter.Table("DutyDefinition").InSchema("Duties")
            .AlterColumn("SpecialtyId").AsInt32().NotNullable();

        Create.ForeignKey("FK_DutyDefinition_MedicalSpecialty")
            .FromTable("DutyDefinition").InSchema("Duties").ForeignColumn("SpecialtyId")
            .ToTable("MedicalSpecialty").InSchema("MedicalSpecialties").PrimaryColumn("Id");
    }
}
