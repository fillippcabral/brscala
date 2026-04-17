using FluentMigrator;

namespace Branef.BRPlantao.Migrations;

[Migration(20251128150000)]
public class CreateInstitutionsGroupTable : Migration
{
    public override void Up()
    {

        Create.Table("Group").InSchema("Institutions")
            .WithColumn("Id").AsGuid().PrimaryKey()
            .WithColumn("InstitutionId").AsGuid().NotNullable()
            .WithColumn("Name").AsString(200).NotNullable()
            .WithColumn("Description").AsString(200).Nullable()
            .WithColumn("Type").AsString(50).NotNullable()
            .WithColumn("SpecialtyId").AsInt32().Nullable()
            .WithColumn("SectorId").AsGuid().Nullable()
            .WithColumn("CreatedOn").AsDateTime2().NotNullable()
            .WithColumn("UpdatedOn").AsDateTime2().NotNullable()
            .WithColumn("DeletedOn").AsDateTime2().Nullable();

        Create.ForeignKey("FK_Group_Institution")
            .FromTable("Group").InSchema("Institutions").ForeignColumn("InstitutionId")
            .ToTable("Institution").InSchema("Institutions").PrimaryColumn("Id");

        Create.ForeignKey("FK_Group_Specialty")
            .FromTable("Group").InSchema("Institutions").ForeignColumn("SpecialtyId")
            .ToTable("MedicalSpecialty").InSchema("Institutions").PrimaryColumn("Id");

        Create.ForeignKey("FK_Group_Sector")
            .FromTable("Group").InSchema("Institutions").ForeignColumn("SectorId")
            .ToTable("Sector").InSchema("Institutions").PrimaryColumn("Id");

        Create.Index("IX_Group_InstitutionId")
            .OnTable("Group").InSchema("Institutions")
            .OnColumn("InstitutionId");

        Create.Index("IX_Group_SpecialtyId")
            .OnTable("Group").InSchema("Institutions")
            .OnColumn("SpecialtyId");

        Create.Index("IX_Group_SectorId")
            .OnTable("Group").InSchema("Institutions")
            .OnColumn("SectorId");

        Create.Table("GroupMember").InSchema("Institutions")
            .WithColumn("Id").AsGuid().PrimaryKey()
            .WithColumn("GroupId").AsGuid().NotNullable()
            .WithColumn("DoctorId").AsGuid().NotNullable()
            .WithColumn("BindingDate").AsDateTime2().NotNullable();

        Create.ForeignKey("FK_GroupMember_Group")
            .FromTable("GroupMember").InSchema("Institutions").ForeignColumn("GroupId")
            .ToTable("Group").InSchema("Institutions").PrimaryColumn("Id");


        Create.Index("IX_GroupMember_GroupId")
            .OnTable("GroupMember").InSchema("Institutions")
            .OnColumn("GroupId");

        Create.Index("IX_GroupMember_DoctorId")
            .OnTable("GroupMember").InSchema("Institutions")
            .OnColumn("DoctorId");
    }

    public override void Down()
    {
        Delete.Index("IX_GroupMember_DoctorId")
            .OnTable("GroupMember").InSchema("Institutions");

        Delete.Index("IX_GroupMember_GroupId")
            .OnTable("GroupMember").InSchema("Institutions");

        Delete.ForeignKey("FK_GroupMember_Group")
            .OnTable("GroupMember").InSchema("Institutions");

        Delete.Table("GroupMember").InSchema("Institutions");


        Delete.Index("IX_Group_SpecialtyId")
            .OnTable("Group").InSchema("Institutions");

        Delete.Index("IX_Group_UnitId")
            .OnTable("Group").InSchema("Institutions");

        Delete.Index("IX_Group_SectorId")
            .OnTable("Group").InSchema("Institutions");

        Delete.Index("IX_Group_InstitutionId")
            .OnTable("Group").InSchema("Institutions");

        Delete.ForeignKey("FK_Group_Specialty")
            .OnTable("Group").InSchema("Institutions");

        Delete.ForeignKey("FK_Group_Sector")
            .OnTable("Group").InSchema("Institutions");

        Delete.ForeignKey("FK_Group_UnitInstitution")
            .OnTable("Group").InSchema("Institutions");

        Delete.ForeignKey("FK_Group_Institution")
            .OnTable("Group").InSchema("Institutions");

        Delete.Table("Group").InSchema("Institutions");
    }
}