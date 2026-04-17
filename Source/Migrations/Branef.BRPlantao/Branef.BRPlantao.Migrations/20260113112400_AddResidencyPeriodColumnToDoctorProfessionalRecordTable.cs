using FluentMigrator;

namespace Branef.BRPlantao.Migrations
{
    [Migration(20260113112400)]
    public class AddResidencyPeriodColumnToDoctorProfessionalRecordTable : Migration
    {
        public override void Down()
        {
            Delete.Column("ResidencyPeriod")
                .FromTable("DoctorProfessionalRecord")
                .InSchema("Users");
        }

        public override void Up()
        {
            Alter.Table("DoctorProfessionalRecord").InSchema("Users")
                .AddColumn("ResidencyPeriod")
                .AsString(50)
                .Nullable();
        }
    }
}
