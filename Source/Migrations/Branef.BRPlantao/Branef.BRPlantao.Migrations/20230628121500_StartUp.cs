using FluentMigrator;

namespace Branef.BRPlantao.Migrations
{
    [Migration(20230628121500)]
    public class StartUp : Migration
    {
        public override void Up()
        {
            Create.Schema("Users");

            Create.Table("User")
                 .InSchema("Users")
                 .WithColumn("Id").AsString(50).PrimaryKey()
                 .WithColumn("AutenticatorId").AsString(250).Nullable()
                 .WithColumn("Name").AsString(250).NotNullable()
                 .WithColumn("Email").AsString(250).NotNullable()
                 .WithColumn("UserType").AsString(50).NotNullable()
                 .WithColumn("Active").AsBoolean().NotNullable()
                 .WithColumn("CPF").AsString(20).Nullable()
                 .WithColumn("Phone").AsString(250).Nullable()
                 .WithColumn("ProfilePictureUrl").AsString(500).Nullable()
                 .WithColumn("IsFirstAccess").AsBoolean().NotNullable()
                 .WithColumn("EmailVerified").AsBoolean().NotNullable()
                 .WithColumn("LastLoginOn").AsDateTime().Nullable()
                 .WithColumn("CreatedOn").AsDateTime().NotNullable()
                 .WithColumn("UpdatedOn").AsDateTime().NotNullable()
                 .WithColumn("DeletedOn").AsDateTime().Nullable();

            //UserBackoffice
            Create.Table("UserBackoffice").InSchema("Users")
                .WithColumn("Id").AsString(50).PrimaryKey()
                .WithColumn("IsAdmin").AsBoolean().NotNullable().WithDefaultValue(false);

            Create.ForeignKey("FK_UserBackoffice_User")
                .FromTable("UserBackoffice").InSchema("Users").ForeignColumn("Id")
                .ToTable("User").InSchema("Users").PrimaryColumn("Id");

            //UserDoctor
            Create.Table("UserDoctor").InSchema("Users")
                .WithColumn("Id").AsString(50).PrimaryKey()
                .WithColumn("CRM").AsString(250).NotNullable()
                .WithColumn("StateId").AsInt32().NotNullable()
                .WithColumn("CityId").AsInt32().NotNullable();

            Create.ForeignKey("FK_UserDoctor_User")
                .FromTable("UserDoctor").InSchema("Users").ForeignColumn("Id")
                .ToTable("User").InSchema("Users").PrimaryColumn("Id");

            Create.Table("DoctorProfessionalRecord").InSchema("Users")
                .WithColumn("Id").AsString(50).PrimaryKey()
                .WithColumn("UserDoctorId").AsString(50).NotNullable()
                .WithColumn("UserType").AsString(50).NotNullable()
                .WithColumn("Course").AsString(50).Nullable()
                .WithColumn("EducationalInstitution").AsString(500).NotNullable()
                .WithColumn("RQE").AsString(500).Nullable()
                .WithColumn("IsCompleted").AsBoolean().NotNullable()
                .WithColumn("ProfessionalRecordName").AsString(500).Nullable()
                .WithColumn("SpecialtyId").AsInt32().Nullable()
                .WithColumn("YearCompleted").AsInt32().Nullable()
                .WithColumn("CreatedOn").AsDateTime().NotNullable()
                .WithColumn("UpdatedOn").AsDateTime().NotNullable()
                .WithColumn("DeletedOn").AsDateTime().Nullable();

            Create.ForeignKey("FK_DoctorProfessionalRecord_UserDoctor")
                .FromTable("DoctorProfessionalRecord").InSchema("Users").ForeignColumn("Id")
                .ToTable("UserDoctor").InSchema("Users").PrimaryColumn("Id");

            //Institutions
            Create.Schema("Institutions");

            // Tabela base Institution
            Create.Table("Institution").InSchema("Institutions")
                .WithColumn("Id").AsGuid().PrimaryKey()
                .WithColumn("Name").AsString(200).NotNullable()
                .WithColumn("CityId").AsInt64().NotNullable()
                .WithColumn("StateId").AsInt64().NotNullable()
                .WithColumn("Active").AsBoolean().NotNullable().WithDefaultValue(true)
                .WithColumn("ManagementType").AsString(50).NotNullable() 
                .WithColumn("Zipcode").AsString(50).Nullable()      
                .WithColumn("Street").AsString(50).Nullable()      
                .WithColumn("Neighborhood").AsString(300).Nullable()      
                .WithColumn("Complement").AsString(500).Nullable()      
                .WithColumn("Number").AsInt64().Nullable()      
                .WithColumn("CreatedOn").AsDateTime2().NotNullable()
                .WithColumn("UpdatedOn").AsDateTime2().NotNullable()
                .WithColumn("DeletedOn").AsDateTime2().Nullable();

            Create.Index("IX_Institution_ManagementType")
                .OnTable("Institution").InSchema("Institutions")
                .OnColumn("ManagementType").Ascending();

            // Tabelas de subclasses de Institution
            Create.Table("PrivateInstitution").InSchema("Institutions")
                .WithColumn("Id").AsGuid().PrimaryKey()
                .WithColumn("CNPJ").AsString(18).NotNullable();

            Create.ForeignKey("FK_PrivateInstitution_Institution")
                .FromTable("PrivateInstitution").InSchema("Institutions").ForeignColumn("Id")
                .ToTable("Institution").InSchema("Institutions").PrimaryColumn("Id");

            Create.Table("PublicInstitution").InSchema("Institutions")
                .WithColumn("Id").AsGuid().PrimaryKey()
                .WithColumn("PublicBond").AsString(50).NotNullable();

            Create.ForeignKey("FK_PublicInstitution_Institution")
                .FromTable("PublicInstitution").InSchema("Institutions").ForeignColumn("Id")
                .ToTable("Institution").InSchema("Institutions").PrimaryColumn("Id");

            Create.Table("HeadInstitution").InSchema("Institutions")
                .WithColumn("Id").AsGuid().PrimaryKey()
                .WithColumn("CNPJ").AsString(18).NotNullable();

            Create.ForeignKey("FK_HeadInstitution_Institution")
                .FromTable("HeadInstitution").InSchema("Institutions").ForeignColumn("Id")
                .ToTable("Institution").InSchema("Institutions").PrimaryColumn("Id");

            Create.Table("UnitInstitution").InSchema("Institutions")
                .WithColumn("Id").AsGuid().PrimaryKey()
                .WithColumn("ParentInstitutionId").AsGuid().NotNullable()
                .WithColumn("CNPJ").AsString(18).NotNullable();

            Create.ForeignKey("FK_UnitInstitution_Institution")
                .FromTable("UnitInstitution").InSchema("Institutions").ForeignColumn("Id")
                .ToTable("Institution").InSchema("Institutions").PrimaryColumn("Id");

            Create.ForeignKey("FK_UnitInstitution_ParentInstitution")
                .FromTable("UnitInstitution").InSchema("Institutions").ForeignColumn("ParentInstitutionId")
                .ToTable("Institution").InSchema("Institutions").PrimaryColumn("Id");

            Create.Index("IX_UnitInstitution_ParentInstitutionId")
                .OnTable("UnitInstitution").InSchema("Institutions")
                .OnColumn("ParentInstitutionId").Ascending();

            Create.Table("Responsible").InSchema("Institutions")
                .WithColumn("Id").AsGuid().PrimaryKey()
                .WithColumn("InstitutionId").AsGuid().NotNullable()
                .WithColumn("UserInstitutionId").AsString(200).NotNullable()
                .WithColumn("Name").AsString(200).NotNullable()
                .WithColumn("Email").AsString(300).NotNullable()
                .WithColumn("Phone").AsString(300).NotNullable()
                .WithColumn("CPF").AsString(20).Nullable()
                .WithColumn("CreatedOn").AsDateTime2().NotNullable()
                .WithColumn("UpdatedOn").AsDateTime2().NotNullable()
                .WithColumn("DeletedOn").AsDateTime2().Nullable();

            Create.ForeignKey("FK_Responsible_Institution")
                .FromTable("Responsible").InSchema("Institutions").ForeignColumn("InstitutionId")
                .ToTable("Institution").InSchema("Institutions").PrimaryColumn("Id");

            Create.Index("IX_Responsible_InstitutionId")
                .OnTable("Responsible").InSchema("Institutions")
                .OnColumn("InstitutionId").Ascending();

            Create.Table("UnitInstitutionUser").InSchema("Institutions")
                .WithColumn("Id").AsGuid().PrimaryKey()
                .WithColumn("UnitInstitutionId").AsGuid().NotNullable()
                .WithColumn("UserInstitutionId").AsString(50).NotNullable()
                .WithColumn("Active").AsBoolean().NotNullable().WithDefaultValue(true)
                .WithColumn("CreatedOn").AsDateTime2().NotNullable()
                .WithColumn("UpdatedOn").AsDateTime2().NotNullable()
                .WithColumn("DeletedOn").AsDateTime2().Nullable();

            Create.ForeignKey("FK_UnitInstitutionUser_UnitInstitution")
                .FromTable("UnitInstitutionUser").InSchema("Institutions").ForeignColumn("UnitInstitutionId")
                .ToTable("UnitInstitution").InSchema("Institutions").PrimaryColumn("Id");

            Create.ForeignKey("FK_UnitInstitutionUser_User")
                .FromTable("UnitInstitutionUser").InSchema("Institutions").ForeignColumn("UserInstitutionId")
                .ToTable("User").InSchema("Users").PrimaryColumn("Id");

            Create.Index("IX_UnitInstitutionUser_UnitInstitutionId")
                .OnTable("UnitInstitutionUser").InSchema("Institutions")
                .OnColumn("UnitInstitutionId").Ascending();

            Create.Index("IX_UnitInstitutionUser_UserInstitutionId")
                .OnTable("UnitInstitutionUser").InSchema("Institutions")
                .OnColumn("UserInstitutionId").Ascending();

            Create.Index("IX_UnitInstitutionUser_Active")
                .OnTable("UnitInstitutionUser").InSchema("Institutions")
                .OnColumn("Active").Ascending();

            Create.UniqueConstraint("UQ_UnitInstitutionUser_UnitId_UserInstitutionId")
                .OnTable("UnitInstitutionUser").WithSchema("Institutions")
                .Columns("UnitInstitutionId", "UserInstitutionId");

            //UserInstitution
            Create.Table("UserInstitution").InSchema("Users")
                .WithColumn("Id").AsString(50).PrimaryKey()
                .WithColumn("IsResponsible").AsBoolean().NotNullable().WithDefaultValue(false)
                .WithColumn("InstitutionId").AsGuid().NotNullable();

            Create.ForeignKey("FK_UserInstitution_User")
                .FromTable("UserInstitution").InSchema("Users").ForeignColumn("Id")
                .ToTable("User").InSchema("Users").PrimaryColumn("Id");

            Create.ForeignKey("FK_UserInstitution_Institution")
                .FromTable("UserInstitution").InSchema("Users").ForeignColumn("InstitutionId")
                .ToTable("Institution").InSchema("Institutions").PrimaryColumn("Id");

            Create.Index("IX_UserInstitution_InstitutionId")
                .OnTable("UserInstitution").InSchema("Users")
                .OnColumn("InstitutionId").Ascending();

            Create.Index("IX_UserInstitution_IsManagement")
                .OnTable("UserInstitution").InSchema("Users")
                .OnColumn("IsResponsible").Ascending();

            //Inserts
            Insert.IntoTable("User").InSchema("Users").Row(new
            {
                Id = "15702FC6-54D4-4C35-BDCF-4DD548308F62",
                Name = "BR Plantão Admin",
                Email = "admin@brplantao.com.br",
                Phone = "5571999999000",
                Active = true,
                EmailVerified = true,
                IsFirstAccess = true,
                UserType = "BackOffice",
                AutenticatorId = "admin-user-default",
                CreatedOn = DateTime.Now,
                UpdatedOn = DateTime.Now,
            });

            Insert.IntoTable("UserBackoffice").InSchema("Users").Row(new
            {
                Id = "15702FC6-54D4-4C35-BDCF-4DD548308F62",
                IsAdmin = true,
            });
        }

        public override void Down()
        {
            // Deletar tabelas de subclasses
            Delete.Index("IX_UnitInstitution_ParentInstitutionId").OnTable("UnitInstitution").InSchema("Institutions");
            Delete.ForeignKey("FK_UnitInstitution_ParentInstitution").OnTable("UnitInstitution").InSchema("Institutions");
            Delete.ForeignKey("FK_UnitInstitution_Institution").OnTable("UnitInstitution").InSchema("Institutions");
            Delete.Table("UnitInstitution").InSchema("Institutions");

            Delete.ForeignKey("FK_HeadInstitution_Institution").OnTable("HeadInstitution").InSchema("Institutions");
            Delete.Table("HeadInstitution").InSchema("Institutions");

            Delete.ForeignKey("FK_PublicInstitution_Institution").OnTable("PublicInstitution").InSchema("Institutions");
            Delete.Table("PublicInstitution").InSchema("Institutions");

            Delete.ForeignKey("FK_PrivateInstitution_Institution").OnTable("PrivateInstitution").InSchema("Institutions");
            Delete.Table("PrivateInstitution").InSchema("Institutions");

            // Deletar UnitInstitutionUser
            Delete.UniqueConstraint("UQ_UnitInstitutionUser_UnitId_UserInstitutionId").FromTable("UnitInstitutionUser").InSchema("Institutions");
            Delete.Index("IX_UnitInstitutionUser_Active").OnTable("UnitInstitutionUser").InSchema("Institutions");
            Delete.Index("IX_UnitInstitutionUser_UserInstitutionId").OnTable("UnitInstitutionUser").InSchema("Institutions");
            Delete.Index("IX_UnitInstitutionUser_UnitId").OnTable("UnitInstitutionUser").InSchema("Institutions");
            Delete.ForeignKey("FK_UnitInstitutionUser_User").OnTable("UnitInstitutionUser").InSchema("Institutions");
            Delete.ForeignKey("FK_UnitInstitutionUser_UnitInstitution").OnTable("UnitInstitutionUser").InSchema("Institutions");
            Delete.Table("UnitInstitutionUser").InSchema("Institutions");

            // Deletar Responsible
            Delete.Index("IX_Responsible_InstitutionId").OnTable("Responsible").InSchema("Institutions");
            Delete.ForeignKey("FK_Responsible_Institution").OnTable("Responsible").InSchema("Institutions");
            Delete.Table("Responsible").InSchema("Institutions");

            // Deletar Institution base
            Delete.Index("IX_Institution_ManagementType").OnTable("Institution").InSchema("Institutions");
            Delete.Table("Institution").InSchema("Institutions");

            // Deletar UserInstitution
            Delete.Index("IX_UserInstitution_IsManagement").OnTable("UserInstitution").InSchema("Users");
            Delete.Index("IX_UserInstitution_InstitutionId").OnTable("UserInstitution").InSchema("Users");
            Delete.ForeignKey("FK_UserInstitution_Institution").OnTable("UserInstitution").InSchema("Users");
            Delete.ForeignKey("FK_UserInstitution_User").OnTable("UserInstitution").InSchema("Users");
            Delete.Table("UserInstitution").InSchema("Users");

            // Deletar Users
            Delete.ForeignKey("FK_DoctorProfessionalRecord_UserDoctor").OnTable("DoctorProfessionalRecord").InSchema("Users");
            Delete.Table("DoctorProfessionalRecord").InSchema("Users");
            Delete.ForeignKey("FK_UserDoctor_User").OnTable("UserDoctor").InSchema("Users");
            Delete.Table("UserDoctor").InSchema("Users");
            Delete.ForeignKey("FK_UserBackoffice_User").OnTable("UserBackoffice").InSchema("Users");
            Delete.Table("UserBackoffice").InSchema("Users");
            Delete.Table("User").InSchema("Users");
            Delete.Schema("Users");
            Delete.Schema("Institutions");
        }
    }
}