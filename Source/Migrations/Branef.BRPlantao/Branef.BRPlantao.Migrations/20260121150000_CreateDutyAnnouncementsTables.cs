using FluentMigrator;

namespace Branef.BRPlantao.Migrations;

[Migration(20260121150000)]
public class CreateDutyAnnouncementsTables : Migration
{
    public override void Up()
    {
        Create.Table("DutyAnnouncement").InSchema("Duties")
            .WithColumn("Id").AsGuid().PrimaryKey()
            .WithColumn("InstitutionId").AsGuid().NotNullable()
            .WithColumn("SectorId").AsGuid().NotNullable()
            .WithColumn("DutyId").AsGuid().NotNullable()
            .WithColumn("Status").AsString(100).NotNullable()
            .WithColumn("AnnouncementTargetType").AsString(100).NotNullable()
            .WithColumn("IsExchange").AsBoolean().NotNullable()
            .WithColumn("DutyExecutionDate").AsDateTime2().NotNullable()
            .WithColumn("ClosesOn").AsDateTime2().NotNullable()
            .WithColumn("IsPaused").AsBoolean().NotNullable()
            .WithColumn("Description").AsString(1000).Nullable()
            .WithColumn("AnnouncerUserDoctorId").AsString(50).Nullable()
            .WithColumn("TargetUserDoctorId").AsString(50).Nullable()
            .WithColumn("TargetDoctorStatus").AsString(100).Nullable()
            .WithColumn("CreatedOn").AsDateTime2().NotNullable()
            .WithColumn("UpdatedOn").AsDateTime2().Nullable()
            .WithColumn("DeletedOn").AsDateTime2().Nullable();

        Create.Table("DutyApplication").InSchema("Duties")
            .WithColumn("Id").AsGuid().PrimaryKey()
            .WithColumn("DutyAnnouncementId").AsGuid().NotNullable()
            .WithColumn("Status").AsString(100).NotNullable()
            .WithColumn("InterestedUserDoctorId").AsString(50).NotNullable()
            .WithColumn("Justification").AsString(1000).Nullable()
            .WithColumn("AppliedOn").AsDateTime2().NotNullable()
            .WithColumn("CreatedOn").AsDateTime2().NotNullable()
            .WithColumn("UpdatedOn").AsDateTime2().Nullable();

        Create.Table("DutyTargetGroup").InSchema("Duties")
            .WithColumn("Id").AsGuid().PrimaryKey()
            .WithColumn("DutyAnnouncementId").AsGuid().NotNullable()
            .WithColumn("GroupId").AsGuid().NotNullable()
            .WithColumn("CreatedOn").AsDateTime2().NotNullable()
            .WithColumn("UpdatedOn").AsDateTime2().Nullable()
            .WithColumn("DeletedOn").AsDateTime2().Nullable();

        // Foreign Keys - DutyAnnouncement
        Create.ForeignKey("FK_DutyAnnouncement_Institution")
            .FromTable("DutyAnnouncement").InSchema("Duties").ForeignColumn("InstitutionId")
            .ToTable("Institution").InSchema("Institutions").PrimaryColumn("Id");

        Create.ForeignKey("FK_DutyAnnouncement_Sector")
            .FromTable("DutyAnnouncement").InSchema("Duties").ForeignColumn("SectorId")
            .ToTable("Sector").InSchema("Institutions").PrimaryColumn("Id");

        Create.ForeignKey("FK_DutyAnnouncement_Duty")
            .FromTable("DutyAnnouncement").InSchema("Duties").ForeignColumn("DutyId")
            .ToTable("Duty").InSchema("Duties").PrimaryColumn("Id");

        Create.ForeignKey("FK_DutyAnnouncement_AnnouncerUserDoctor")
            .FromTable("DutyAnnouncement").InSchema("Duties").ForeignColumn("AnnouncerUserDoctorId")
            .ToTable("UserDoctor").InSchema("Users").PrimaryColumn("Id");

        Create.ForeignKey("FK_DutyAnnouncement_TargetUserDoctor")
            .FromTable("DutyAnnouncement").InSchema("Duties").ForeignColumn("TargetUserDoctorId")
            .ToTable("UserDoctor").InSchema("Users").PrimaryColumn("Id");

        // Foreign Keys - DutyApplication
        Create.ForeignKey("FK_DutyApplication_DutyAnnouncement")
            .FromTable("DutyApplication").InSchema("Duties").ForeignColumn("DutyAnnouncementId")
            .ToTable("DutyAnnouncement").InSchema("Duties").PrimaryColumn("Id");

        Create.ForeignKey("FK_DutyApplication_InterestedUserDoctor")
            .FromTable("DutyApplication").InSchema("Duties").ForeignColumn("InterestedUserDoctorId")
            .ToTable("UserDoctor").InSchema("Users").PrimaryColumn("Id");

        // Foreign Keys - DutyTargetGroup
        Create.ForeignKey("FK_DutyTargetGroup_DutyAnnouncement")
            .FromTable("DutyTargetGroup").InSchema("Duties").ForeignColumn("DutyAnnouncementId")
            .ToTable("DutyAnnouncement").InSchema("Duties").PrimaryColumn("Id");

        Create.ForeignKey("FK_DutyTargetGroup_Group")
            .FromTable("DutyTargetGroup").InSchema("Duties").ForeignColumn("GroupId")
            .ToTable("Group").InSchema("Institutions").PrimaryColumn("Id");

        // Indexes - DutyAnnouncement
        Create.Index("IX_DutyAnnouncement_InstitutionId")
            .OnTable("DutyAnnouncement").InSchema("Duties")
            .OnColumn("InstitutionId").Ascending();

        Create.Index("IX_DutyAnnouncement_SectorId")
            .OnTable("DutyAnnouncement").InSchema("Duties")
            .OnColumn("SectorId").Ascending();

        Create.Index("IX_DutyAnnouncement_DutyId")
            .OnTable("DutyAnnouncement").InSchema("Duties")
            .OnColumn("DutyId").Ascending();

        Create.Index("IX_DutyAnnouncement_Status")
            .OnTable("DutyAnnouncement").InSchema("Duties")
            .OnColumn("Status").Ascending();

        Create.Index("IX_DutyAnnouncement_AnnouncerUserDoctorId")
            .OnTable("DutyAnnouncement").InSchema("Duties")
            .OnColumn("AnnouncerUserDoctorId").Ascending();

        Create.Index("IX_DutyAnnouncement_TargetUserDoctorId")
            .OnTable("DutyAnnouncement").InSchema("Duties")
            .OnColumn("TargetUserDoctorId").Ascending();

        // Indexes - DutyApplication
        Create.Index("IX_DutyApplication_DutyAnnouncementId")
            .OnTable("DutyApplication").InSchema("Duties")
            .OnColumn("DutyAnnouncementId").Ascending();

        Create.Index("IX_DutyApplication_InterestedUserDoctorId")
            .OnTable("DutyApplication").InSchema("Duties")
            .OnColumn("InterestedUserDoctorId").Ascending();

        Create.Index("IX_DutyApplication_Status")
            .OnTable("DutyApplication").InSchema("Duties")
            .OnColumn("Status").Ascending();

        // Indexes - DutyTargetGroup
        Create.Index("IX_DutyTargetGroup_DutyAnnouncementId")
            .OnTable("DutyTargetGroup").InSchema("Duties")
            .OnColumn("DutyAnnouncementId").Ascending();

        Create.Index("IX_DutyTargetGroup_GroupId")
            .OnTable("DutyTargetGroup").InSchema("Duties")
            .OnColumn("GroupId").Ascending();
    }

    public override void Down()
    {
        Delete.Table("DutyTargetGroup").InSchema("Duties");
        Delete.Table("DutyApplication").InSchema("Duties");
        Delete.Table("DutyAnnouncement").InSchema("Duties");
    }
}