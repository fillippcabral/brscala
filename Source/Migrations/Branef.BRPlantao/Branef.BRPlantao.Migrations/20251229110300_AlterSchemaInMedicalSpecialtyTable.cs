using FluentMigrator;

namespace Branef.BRPlantao.Migrations
{
    [Migration(20251229110300)]
    public class AlterSchemaInMedicalSpecialtyTable : Migration
    {
        public override void Down()
        {
            Alter.Table("MedicalSpecialty")
                .InSchema("MedicalSpecialties")
                .ToSchema("Institutions");

            Delete.Schema("MedicalSpecialties");
        }

        public override void Up()
        {
            Create.Schema("MedicalSpecialties");

            Alter.Table("MedicalSpecialty")
                .InSchema("Institutions")
                .ToSchema("MedicalSpecialties");
        }
    }
}
