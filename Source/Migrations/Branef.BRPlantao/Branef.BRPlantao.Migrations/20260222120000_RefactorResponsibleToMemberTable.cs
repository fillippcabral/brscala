using FluentMigrator;

namespace Branef.BRPlantao.Migrations;

[Migration(20260222120000)]
public class RefactorResponsibleToMemberTable : Migration
{
    public override void Up()
    {
        // 1. Renomear tabela Responsible para Member
        Rename.Table("Responsible").InSchema("Institutions").To("Member");

        // 2. Adicionar novas colunas à tabela Member
        Alter.Table("Member").InSchema("Institutions")
            .AddColumn("IsResponsible").AsBoolean().NotNullable().WithDefaultValue(false);

        Alter.Table("Member").InSchema("Institutions")
            .AddColumn("Active").AsBoolean().NotNullable().WithDefaultValue(true);

        Alter.Table("Member").InSchema("Institutions")
            .AddColumn("ParentInstitutionId").AsGuid().Nullable();

        // 3. Migrar dados: UserInstitution → Member
        //    Atualiza registros existentes (antigos Responsible) marcando IsResponsible = 1
        Execute.Sql(@"
            UPDATE m
            SET m.IsResponsible = 1,
                m.Active = CASE WHEN m.DeletedOn IS NULL THEN 1 ELSE 0 END
            FROM Institutions.Member m
        ");

        //    Insere em Member todos os UserInstitution que ainda não possuem registro
        Execute.Sql(@"
            INSERT INTO Institutions.Member (Id, InstitutionId, ParentInstitutionId, UserInstitutionId, IsResponsible, Active, CreatedOn, UpdatedOn, DeletedOn)
            SELECT
                NEWID(),
                ui.InstitutionId,
                NULL,
                ui.Id,
                ui.IsResponsible,
                u.Active,
                u.CreatedOn,
                u.UpdatedOn,
                u.DeletedOn
            FROM Users.UserInstitution ui
            JOIN Users.[User] u ON u.Id = ui.Id
            WHERE NOT EXISTS (
                SELECT 1
                FROM Institutions.Member m
                WHERE m.UserInstitutionId = ui.Id
                  AND m.InstitutionId = ui.InstitutionId
            )
        ");

        //    Insere em Member os usuários de UnitInstitution (UnitInstitutionUser)
        Execute.Sql(@"
            INSERT INTO Institutions.Member (Id, InstitutionId, ParentInstitutionId, UserInstitutionId, IsResponsible, Active, CreatedOn, UpdatedOn, DeletedOn)
            SELECT
                NEWID(),
                uiu.UnitInstitutionId,
                unit.ParentInstitutionId,
                uiu.UserInstitutionId,
                0,
                uiu.Active,
                uiu.CreatedOn,
                uiu.UpdatedOn,
                uiu.DeletedOn
            FROM Institutions.UnitInstitutionUser uiu
            JOIN Institutions.UnitInstitution unit ON unit.Id = uiu.UnitInstitutionId
            WHERE NOT EXISTS (
                SELECT 1
                FROM Institutions.Member m
                WHERE m.UserInstitutionId = uiu.UserInstitutionId
                  AND m.InstitutionId = uiu.UnitInstitutionId
            )
        ");

        // 4. Remover tabela UnitInstitutionUser
        Delete.UniqueConstraint("UQ_UnitInstitutionUser_UnitId_UserInstitutionId")
            .FromTable("UnitInstitutionUser").InSchema("Institutions");

        Delete.Index("IX_UnitInstitutionUser_Active")
            .OnTable("UnitInstitutionUser").InSchema("Institutions");

        Delete.Index("IX_UnitInstitutionUser_UserInstitutionId")
            .OnTable("UnitInstitutionUser").InSchema("Institutions");

        Delete.Index("IX_UnitInstitutionUser_UnitInstitutionId")
            .OnTable("UnitInstitutionUser").InSchema("Institutions");

        Delete.ForeignKey("FK_UnitInstitutionUser_User")
            .OnTable("UnitInstitutionUser").InSchema("Institutions");

        Delete.ForeignKey("FK_UnitInstitutionUser_UnitInstitution")
            .OnTable("UnitInstitutionUser").InSchema("Institutions");

        Delete.Table("UnitInstitutionUser").InSchema("Institutions");

        // 5. Remover colunas IsResponsible e InstitutionId de Users.UserInstitution
        Delete.Index("IX_UserInstitution_IsManagement")
            .OnTable("UserInstitution").InSchema("Users");

        Delete.Index("IX_UserInstitution_InstitutionId")
            .OnTable("UserInstitution").InSchema("Users");

        Delete.ForeignKey("FK_UserInstitution_Institution")
            .OnTable("UserInstitution").InSchema("Users");

        Delete.Column("IsResponsible").FromTable("UserInstitution").InSchema("Users");
        Delete.Column("InstitutionId").FromTable("UserInstitution").InSchema("Users");
    }

    public override void Down()
    {
        // 1. Restaurar colunas em Users.UserInstitution
        Alter.Table("UserInstitution").InSchema("Users")
            .AddColumn("InstitutionId").AsGuid().NotNullable().WithDefaultValue("00000000-0000-0000-0000-000000000000");

        Alter.Table("UserInstitution").InSchema("Users")
            .AddColumn("IsResponsible").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.ForeignKey("FK_UserInstitution_Institution")
            .FromTable("UserInstitution").InSchema("Users").ForeignColumn("InstitutionId")
            .ToTable("Institution").InSchema("Institutions").PrimaryColumn("Id");

        Create.Index("IX_UserInstitution_InstitutionId")
            .OnTable("UserInstitution").InSchema("Users")
            .OnColumn("InstitutionId").Ascending();

        Create.Index("IX_UserInstitution_IsManagement")
            .OnTable("UserInstitution").InSchema("Users")
            .OnColumn("IsResponsible").Ascending();

        // 2. Restaurar dados de InstitutionId e IsResponsible em UserInstitution a partir de Member
        Execute.Sql(@"
            UPDATE ui
            SET ui.InstitutionId = m.InstitutionId,
                ui.IsResponsible = m.IsResponsible
            FROM Users.UserInstitution ui
            JOIN Institutions.Member m ON m.UserInstitutionId = ui.Id
                AND m.ParentInstitutionId IS NULL
        ");

        // 3. Recriar tabela UnitInstitutionUser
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

        // 4. Restaurar dados em UnitInstitutionUser a partir de Member
        Execute.Sql(@"
            INSERT INTO Institutions.UnitInstitutionUser (Id, UnitInstitutionId, UserInstitutionId, Active, CreatedOn, UpdatedOn, DeletedOn)
            SELECT
                NEWID(),
                m.InstitutionId,
                m.UserInstitutionId,
                m.Active,
                m.CreatedOn,
                m.UpdatedOn,
                m.DeletedOn
            FROM Institutions.Member m
            WHERE m.ParentInstitutionId IS NOT NULL
        ");

        // 5. Remover colunas adicionadas e renomear Member de volta para Responsible
        Delete.Column("IsResponsible").FromTable("Member").InSchema("Institutions");
        Delete.Column("Active").FromTable("Member").InSchema("Institutions");
        Delete.Column("ParentInstitutionId").FromTable("Member").InSchema("Institutions");

        Rename.Table("Member").InSchema("Institutions").To("Responsible");
    }
}
