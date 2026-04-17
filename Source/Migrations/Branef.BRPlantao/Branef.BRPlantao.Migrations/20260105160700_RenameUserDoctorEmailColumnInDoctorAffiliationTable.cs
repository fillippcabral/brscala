using FluentMigrator;

namespace Branef.BRPlantao.Migrations
{
    [Migration(20260105160700)]
    public class RenameUserDoctorEmailColumnInDoctorAffiliationTable : Migration
    {
        public override void Down()
        {
            Rename.Column("InviteEmail")
                .OnTable("DoctorAffiliation")
                .InSchema("Institutions")
                .To("UserDoctorEmail");
        }

        public override void Up()
        {
            Rename.Column("UserDoctorEmail")
                .OnTable("DoctorAffiliation")
                .InSchema("Institutions")
                .To("InviteEmail");
        }
    }
}
