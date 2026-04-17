using FluentMigrator;

namespace Branef.BRPlantao.Migrations
{
    [Migration(20260113124400)]
    public class UpdateDoctorProfessionalRecordFK : Migration
    {
        public override void Down()
        {
            Delete.ForeignKey("FK_DoctorProfessionalRecord_UserDoctor")
                .OnTable("DoctorProfessionalRecord")
                .InSchema("Users");

            Create.ForeignKey("FK_DoctorProfessionalRecord_UserDoctor")
                .FromTable("DoctorProfessionalRecord").InSchema("Users").ForeignColumn("Id")
                .ToTable("UserDoctor").InSchema("Users").PrimaryColumn("Id");
        }

        public override void Up()
        {
            Delete.ForeignKey("FK_DoctorProfessionalRecord_UserDoctor")
                .OnTable("DoctorProfessionalRecord")
                .InSchema("Users");

            Create.ForeignKey("FK_DoctorProfessionalRecord_UserDoctor")
                .FromTable("DoctorProfessionalRecord").InSchema("Users").ForeignColumn("UserDoctorId")
                .ToTable("UserDoctor").InSchema("Users").PrimaryColumn("Id");
        }
    }
}
