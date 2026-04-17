using FluentMigrator;

namespace Branef.BRPlantao.Migrations
{
    [Migration(20260112094400)]
    public class CreateDutyContextTables : Migration
    {
        public override void Down()
        {
            Delete.Table("Duty").InSchema("Duties");
            Delete.Table("DutyRecurrence").InSchema("Duties");
            Delete.Table("DutySchedule").InSchema("Duties");
        }

        public override void Up()
        {
            Create.Table("DutySchedule").InSchema("Duties")
                .WithColumn("Id").AsGuid().PrimaryKey()
                .WithColumn("InstitutionId").AsGuid().NotNullable()
                .WithColumn("SectorId").AsGuid().NotNullable()
                .WithColumn("Month").AsInt32().NotNullable()
                .WithColumn("Year").AsInt32().NotNullable()
                .WithColumn("CreatedOn").AsDateTime().NotNullable()
                .WithColumn("UpdatedOn").AsDateTime().Nullable();

            Create.Table("DutyRecurrence").InSchema("Duties")
                .WithColumn("Id").AsGuid().PrimaryKey()
                .WithColumn("UserDoctorId").AsString(50).NotNullable()
                .WithColumn("DutyDefinitionId").AsGuid().NotNullable()
                .WithColumn("SectorId").AsGuid().NotNullable()
                .WithColumn("StartDate").AsDateTime().NotNullable()
                .WithColumn("EndDate").AsDateTime().NotNullable()
                .WithColumn("RecurrenceType").AsInt32().NotNullable()
                .WithColumn("Canceled").AsBoolean().NotNullable()
                .WithColumn("CreatedOn").AsDateTime().NotNullable()
                .WithColumn("UpdatedOn").AsDateTime().Nullable();

            Create.Table("Duty").InSchema("Duties")
                .WithColumn("Id").AsGuid().PrimaryKey()
                .WithColumn("DutyDefinitionId").AsGuid().NotNullable()
                .WithColumn("DutyScheduleId").AsGuid().NotNullable()
                .WithColumn("ExecutionDate").AsDateTime().NotNullable()
                .WithColumn("Status").AsInt32().NotNullable()
                .WithColumn("Blocked").AsBoolean().NotNullable()
                .WithColumn("DoctorAssignmentType").AsInt32().Nullable()
                .WithColumn("UserDoctorId").AsString(50).Nullable()
                .WithColumn("DutyRecurrenceId").AsGuid().Nullable()
                .WithColumn("CreatedOn").AsDateTime().NotNullable()
                .WithColumn("UpdatedOn").AsDateTime().Nullable();

            Create.ForeignKey("FK_DutySchedule_Institution")
                .FromTable("DutySchedule").InSchema("Duties").ForeignColumn("InstitutionId")
                .ToTable("Institution").InSchema("Institutions").PrimaryColumn("Id");

            Create.ForeignKey("FK_DutySchedule_Sector")
                .FromTable("DutySchedule").InSchema("Duties").ForeignColumn("SectorId")
                .ToTable("Sector").InSchema("Institutions").PrimaryColumn("Id");

            Create.Index("IX_DutySchedule_InstitutionId")
                .OnTable("DutySchedule").InSchema("Duties").OnColumn("InstitutionId");

            Create.Index("IX_DutySchedule_SectorId")
                .OnTable("DutySchedule").InSchema("Duties").OnColumn("SectorId");

            Create.ForeignKey("FK_DutyRecurrence_DutyDefinition")
                .FromTable("DutyRecurrence").InSchema("Duties").ForeignColumn("DutyDefinitionId")
                .ToTable("DutyDefinition").InSchema("Duties").PrimaryColumn("Id");

            Create.ForeignKey("FK_DutyRecurrence_Sector")
                .FromTable("DutyRecurrence").InSchema("Duties").ForeignColumn("SectorId")
                .ToTable("Sector").InSchema("Institutions").PrimaryColumn("Id");

            Create.ForeignKey("FK_DutyRecurrence_UserDoctor")
                .FromTable("DutyRecurrence").InSchema("Duties").ForeignColumn("UserDoctorId")
                .ToTable("UserDoctor").InSchema("Users").PrimaryColumn("Id");

            Create.Index("IX_DutyRecurrence_DutyDefinitionId")
                .OnTable("DutyRecurrence").InSchema("Duties").OnColumn("DutyDefinitionId");

            Create.Index("IX_DutyRecurrence_SectorId")
                .OnTable("DutyRecurrence").InSchema("Duties").OnColumn("SectorId");

            Create.ForeignKey("FK_Duty_DutyDefinition")
                .FromTable("Duty").InSchema("Duties").ForeignColumn("DutyDefinitionId")
                .ToTable("DutyDefinition").InSchema("Duties").PrimaryColumn("Id");

            Create.ForeignKey("FK_Duty_DutySchedule")
                .FromTable("Duty").InSchema("Duties").ForeignColumn("DutyScheduleId")
                .ToTable("DutySchedule").InSchema("Duties").PrimaryColumn("Id");

            Create.ForeignKey("FK_Duty_DutyRecurrence")
                .FromTable("Duty").InSchema("Duties").ForeignColumn("DutyRecurrenceId")
                .ToTable("DutyRecurrence").InSchema("Duties").PrimaryColumn("Id");

            Create.ForeignKey("FK_Duty_UserDoctor")
                .FromTable("Duty").InSchema("Duties").ForeignColumn("UserDoctorId")
                .ToTable("UserDoctor").InSchema("Users").PrimaryColumn("Id");

            Create.Index("IX_Duty_DutyDefinitionId")
                .OnTable("Duty").InSchema("Duties").OnColumn("DutyDefinitionId");

            Create.Index("IX_Duty_DutyScheduleId")
                .OnTable("Duty").InSchema("Duties").OnColumn("DutyScheduleId");

            Create.Index("IX_Duty_DutyRecurrenceId")
                .OnTable("Duty").InSchema("Duties").OnColumn("DutyRecurrenceId");

            Create.Index("IX_Duty_UserDoctor_Date_Status")
                .OnTable("Duty").InSchema("Duties")
                .OnColumn("UserDoctorId").Ascending()
                .OnColumn("ExecutionDate").Ascending()
                .OnColumn("Status").Ascending();
        }
    }
}
