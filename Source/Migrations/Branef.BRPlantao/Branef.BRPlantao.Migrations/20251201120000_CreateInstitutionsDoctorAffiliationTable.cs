using FluentMigrator;

namespace Branef.BRPlantao.Migrations;

[Migration(20251201120000)]
public class CreateInstitutionsDoctorAffiliationTable : Migration
{
    public override void Up()
    {
        Create.Table("DoctorAffiliation").InSchema("Institutions")
            .WithColumn("Id").AsGuid().PrimaryKey()
            .WithColumn("InstitutionId").AsGuid().NotNullable()
            .WithColumn("UserDoctorId").AsString(50).Nullable()
            .WithColumn("UserDoctorEmail").AsString(200).NotNullable()
            .WithColumn("Active").AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn("Status").AsString(50).NotNullable()
            .WithColumn("CreatedOn").AsDateTime2().NotNullable()
            .WithColumn("UpdatedOn").AsDateTime2().NotNullable()
            .WithColumn("DeletedOn").AsDateTime2().Nullable();

        Create.ForeignKey("FK_DoctorAffiliation_Institution")
            .FromTable("DoctorAffiliation").InSchema("Institutions").ForeignColumn("InstitutionId")
            .ToTable("Institution").InSchema("Institutions").PrimaryColumn("Id");

        Create.ForeignKey("FK_DoctorAffiliation_UserDoctor")
            .FromTable("DoctorAffiliation").InSchema("Institutions").ForeignColumn("UserDoctorId")
            .ToTable("UserDoctor").InSchema("Users").PrimaryColumn("Id");

        Create.Index("IX_DoctorAffiliation_InstitutionId")
            .OnTable("DoctorAffiliation").InSchema("Institutions")
            .OnColumn("InstitutionId").Ascending();

        Create.Index("IX_DoctorAffiliation_UserDoctorId")
            .OnTable("DoctorAffiliation").InSchema("Institutions")
            .OnColumn("UserDoctorId").Ascending();

        Create.Index("IX_DoctorAffiliation_Active")
            .OnTable("DoctorAffiliation").InSchema("Institutions")
            .OnColumn("Active").Ascending();
    }

    public override void Down()
    {
        Delete.Index("IX_DoctorAffiliation_Active")
            .OnTable("DoctorAffiliation").InSchema("Institutions");

        Delete.Index("IX_DoctorAffiliation_UserDoctorId")
            .OnTable("DoctorAffiliation").InSchema("Institutions");

        Delete.Index("IX_DoctorAffiliation_InstitutionId")
            .OnTable("DoctorAffiliation").InSchema("Institutions");

        Delete.ForeignKey("FK_DoctorAffiliation_UserDoctor")
            .OnTable("DoctorAffiliation").InSchema("Institutions");

        Delete.ForeignKey("FK_DoctorAffiliation_UnitInstitution")
            .OnTable("DoctorAffiliation").InSchema("Institutions");

        Delete.ForeignKey("FK_DoctorAffiliation_Institution")
            .OnTable("DoctorAffiliation").InSchema("Institutions");

        Delete.Table("DoctorAffiliation").InSchema("Institutions");
    }
}

