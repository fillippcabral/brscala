using FluentMigrator;

namespace Branef.BRPlantao.Migrations
{
    [Migration(20260209121900)]
    public class RenameDoctorIdColumnInGroupMemberTable : Migration
    {
        public override void Down()
        {
            Rename.Column("DoctorAffiliationId")
                .OnTable("GroupMember")
                .InSchema("Institutions")
                .To("DoctorId");
        }

        public override void Up()
        {
            Rename.Column("DoctorId")
                .OnTable("GroupMember")
                .InSchema("Institutions")
                .To("DoctorAffiliationId");
        }
    }
}
