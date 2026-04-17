using FluentMigrator;

namespace Branef.BRPlantao.Migrations
{
    [Migration(20251231110000)]
    public class RenameRequiresHighComplexityColumnInSectorTable : Migration
    {
        public override void Down()
        {
            Rename.Column("IsCriticalCare")
                .OnTable("Sector")
                .InSchema("Institutions")
                .To("RequiresHighComplexityCare");
        }

        public override void Up()
        {
            Rename.Column("RequiresHighComplexityCare")
                .OnTable("Sector")
                .InSchema("Institutions")
                .To("IsCriticalCare");
        }
    }
}
