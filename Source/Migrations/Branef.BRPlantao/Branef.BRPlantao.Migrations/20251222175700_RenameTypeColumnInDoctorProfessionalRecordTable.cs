using FluentMigrator;

namespace Branef.BRPlantao.Migrations
{
    [Migration(20251222175700)]
    public class RenameTypeColumnInDoctorProfessionalRecordTable : Migration
    {
        public override void Down()
        {
            Rename.Column("Type")
                  .OnTable("DoctorProfessionalRecord")
                  .InSchema("Users")
                  .To("UserType");
        }

        public override void Up()
        {
            Rename.Column("UserType")
                .OnTable("DoctorProfessionalRecord")
                .InSchema("Users")
                .To("Type");
        }
    }
}
