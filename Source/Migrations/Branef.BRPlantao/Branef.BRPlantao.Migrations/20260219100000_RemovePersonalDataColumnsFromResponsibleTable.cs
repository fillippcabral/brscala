using FluentMigrator;

namespace Branef.BRPlantao.Migrations;

[Migration(20260219100000)]
public class RemovePersonalDataColumnsFromResponsibleTable : Migration
{
    public override void Up()
    {
        Execute.Sql(@"
            UPDATE u
            SET u.CPF = r.CPF
            FROM Users.[User] u
            JOIN Users.UserInstitution ui ON ui.Id = u.Id
            JOIN Institutions.Responsible r ON r.UserInstitutionId = ui.Id
            WHERE u.UserType = 'Institution'
              AND ui.IsResponsible = 1
              AND r.CPF IS NOT NULL
              AND u.CPF IS NULL
        ");

        Execute.Sql(@"
            UPDATE u
            SET u.Phone = r.Phone
            FROM Users.[User] u
            JOIN Users.UserInstitution ui ON ui.Id = u.Id
            JOIN Institutions.Responsible r ON r.UserInstitutionId = ui.Id
            WHERE u.UserType = 'Institution'
              AND ui.IsResponsible = 1
              AND r.Phone IS NOT NULL
              AND u.Phone IS NULL
        ");

        Delete.Column("Name").FromTable("Responsible").InSchema("Institutions");
        Delete.Column("Email").FromTable("Responsible").InSchema("Institutions");
        Delete.Column("Phone").FromTable("Responsible").InSchema("Institutions");
        Delete.Column("CPF").FromTable("Responsible").InSchema("Institutions");
    }

    public override void Down()
    {
        Alter.Table("Responsible").InSchema("Institutions")
            .AddColumn("Name").AsString(200).Nullable();

        Alter.Table("Responsible").InSchema("Institutions")
            .AddColumn("Email").AsString(300).Nullable();

        Alter.Table("Responsible").InSchema("Institutions")
            .AddColumn("Phone").AsString(300).Nullable();

        Alter.Table("Responsible").InSchema("Institutions")
            .AddColumn("CPF").AsString(20).Nullable();
    }
}