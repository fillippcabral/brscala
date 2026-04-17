using FluentMigrator;

namespace Branef.BRPlantao.Migrations
{
    [Migration(20260109103600)]
    public class RecreateDutyTableAsDutyDefinition : Migration
    {
        public override void Down()
        {
            Delete.Table("DutyDefinition").InSchema("Duties");

            Create.Table("Duty").InSchema("Duties")
                .WithColumn("Id").AsGuid().PrimaryKey()
                .WithColumn("Name").AsString(255).NotNullable()
                .WithColumn("Value").AsDecimal(10, 2).NotNullable()
                .WithColumn("IsCriticalCare").AsBoolean().NotNullable()
                .WithColumn("Type").AsInt32().NotNullable()
                .WithColumn("ScheduledDate").AsDateTime().Nullable()
                .WithColumn("Description").AsString(4000).Nullable()
                .WithColumn("InstitutionId").AsGuid().NotNullable()
                .WithColumn("SpecialtyId").AsInt32().NotNullable()
                .WithColumn("ShiftId").AsGuid().NotNullable()
                .WithColumn("SectorId").AsGuid().NotNullable()
                .WithColumn("CreatedOn").AsDateTime().NotNullable()
                .WithColumn("UpdatedOn").AsDateTime().Nullable()
                .WithColumn("DeletedOn").AsDateTime().Nullable();

            Create.Table("DutyDayOfWeek").InSchema("Duties")
                .WithColumn("DutyId").AsGuid().NotNullable()
                .WithColumn("Day").AsInt32().NotNullable();

            Create.PrimaryKey("PK_DutyDayOfWeek")
                .OnTable("DutyDayOfWeek").WithSchema("Duties")
                .Columns("DutyId", "Day");

            Create.ForeignKey("FK_Duty_Institution")
                .FromTable("Duty").InSchema("Duties").ForeignColumn("InstitutionId")
                .ToTable("Institution").InSchema("Institutions").PrimaryColumn("Id");

            Create.ForeignKey("FK_Duty_Sector")
                .FromTable("Duty").InSchema("Duties").ForeignColumn("SectorId")
                .ToTable("Sector").InSchema("Institutions").PrimaryColumn("Id");

            Create.ForeignKey("FK_Duty_MedicalSpecialty")
                .FromTable("Duty").InSchema("Duties").ForeignColumn("SpecialtyId")
                .ToTable("MedicalSpecialty").InSchema("MedicalSpecialties").PrimaryColumn("Id");

            Create.ForeignKey("FK_Duty_Shift")
                .FromTable("Duty").InSchema("Duties").ForeignColumn("ShiftId")
                .ToTable("Shift").InSchema("Institutions").PrimaryColumn("Id");

            Create.ForeignKey("FK_DutyDayOfWeek_Duty")
                .FromTable("DutyDayOfWeek").InSchema("Duties").ForeignColumn("DutyId")
                .ToTable("Duty").InSchema("Duties").PrimaryColumn("Id");

            Create.Index("IX_Duty_InstitutionId")
                .OnTable("Duty").InSchema("Duties")
                .OnColumn("InstitutionId");

            Create.Index("IX_Duty_SectorId")
                .OnTable("Duty").InSchema("Duties")
                .OnColumn("SectorId");

            Create.Index("IX_Duty_SpecialtyId")
                .OnTable("Duty").InSchema("Duties")
                .OnColumn("SpecialtyId");

            Create.Index("IX_Duty_ShiftId")
                .OnTable("Duty").InSchema("Duties")
                .OnColumn("ShiftId");
        }

        public override void Up()
        {
            if (Schema.Schema("Duties").Table("DutyDayOfWeek").Exists())
                Delete.Table("DutyDayOfWeek").InSchema("Duties");

            if (Schema.Schema("Duties").Table("Duty").Exists())
                Delete.Table("Duty").InSchema("Duties");

            Create.Table("DutyDefinition").InSchema("Duties")
                .WithColumn("Id").AsGuid().PrimaryKey()
                .WithColumn("Name").AsString(255).NotNullable()
                .WithColumn("Value").AsDecimal(10, 2).NotNullable()
                .WithColumn("IsCriticalCare").AsBoolean().NotNullable()
                .WithColumn("Type").AsInt32().NotNullable()
                .WithColumn("Active").AsBoolean().NotNullable()
                .WithColumn("Day").AsInt32().Nullable()
                .WithColumn("ScheduledDate").AsDateTime().Nullable()
                .WithColumn("Description").AsString(4000).Nullable()
                .WithColumn("InstitutionId").AsGuid().NotNullable()
                .WithColumn("SpecialtyId").AsInt32().NotNullable()
                .WithColumn("ShiftId").AsGuid().NotNullable()
                .WithColumn("SectorId").AsGuid().NotNullable()
                .WithColumn("CreatedOn").AsDateTime().NotNullable()
                .WithColumn("UpdatedOn").AsDateTime().Nullable();

            Create.ForeignKey("FK_DutyDefinition_Institution")
                .FromTable("DutyDefinition").InSchema("Duties").ForeignColumn("InstitutionId")
                .ToTable("Institution").InSchema("Institutions").PrimaryColumn("Id");

            Create.ForeignKey("FK_DutyDefinition_Sector")
                .FromTable("DutyDefinition").InSchema("Duties").ForeignColumn("SectorId")
                .ToTable("Sector").InSchema("Institutions").PrimaryColumn("Id");

            Create.ForeignKey("FK_DutyDefinition_MedicalSpecialty")
                .FromTable("DutyDefinition").InSchema("Duties").ForeignColumn("SpecialtyId")
                .ToTable("MedicalSpecialty").InSchema("MedicalSpecialties").PrimaryColumn("Id");

            Create.ForeignKey("FK_DutyDefinition_Shift")
                .FromTable("DutyDefinition").InSchema("Duties").ForeignColumn("ShiftId")
                .ToTable("Shift").InSchema("Institutions").PrimaryColumn("Id");

            Create.Index("IX_DutyDefinition_InstitutionId")
                .OnTable("DutyDefinition").InSchema("Duties")
                .OnColumn("InstitutionId");

            Create.Index("IX_DutyDefinition_SectorId")
                .OnTable("DutyDefinition").InSchema("Duties")
                .OnColumn("SectorId");

            Create.Index("IX_DutyDefinition_SpecialtyId")
                .OnTable("DutyDefinition").InSchema("Duties")
                .OnColumn("SpecialtyId");

            Create.Index("IX_DutyDefinition_ShiftId")
                .OnTable("DutyDefinition").InSchema("Duties")
                .OnColumn("ShiftId");
        }
    }
}
