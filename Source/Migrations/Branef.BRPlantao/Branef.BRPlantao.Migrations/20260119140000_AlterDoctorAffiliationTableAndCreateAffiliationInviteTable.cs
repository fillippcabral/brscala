using FluentMigrator;

namespace Branef.BRPlantao.Migrations;

[Migration(20260119140000)]
public class AlterDoctorAffiliationTableAndCreateAffiliationInviteTable : Migration
{
    public override void Up()
    {
        Execute.Sql("IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = 'DoctorAffiliations') EXEC('CREATE SCHEMA DoctorAffiliations')");

        Create.Table("AffiliationInvite").InSchema("DoctorAffiliations")
            .WithColumn("Id").AsGuid().PrimaryKey()
            .WithColumn("InstitutionId").AsGuid().NotNullable()
            .WithColumn("UserDoctorId").AsString(50).Nullable()
            .WithColumn("UserEmail").AsString(200).NotNullable()
            .WithColumn("Status").AsString(50).NotNullable()
            .WithColumn("AcceptedAt").AsDateTime2().Nullable()
            .WithColumn("RejectedAt").AsDateTime2().Nullable()
            .WithColumn("CreatedOn").AsDateTime2().NotNullable()
            .WithColumn("UpdatedOn").AsDateTime2().NotNullable()
            .WithColumn("DeletedOn").AsDateTime2().Nullable();

        Create.ForeignKey("FK_AffiliationInvite_Institution")
            .FromTable("AffiliationInvite").InSchema("DoctorAffiliations").ForeignColumn("InstitutionId")
            .ToTable("Institution").InSchema("Institutions").PrimaryColumn("Id");

        Create.ForeignKey("FK_AffiliationInvite_UserDoctor")
            .FromTable("AffiliationInvite").InSchema("DoctorAffiliations").ForeignColumn("UserDoctorId")
            .ToTable("UserDoctor").InSchema("Users").PrimaryColumn("Id");

        Create.Index("IX_AffiliationInvite_InstitutionId")
            .OnTable("AffiliationInvite").InSchema("DoctorAffiliations")
            .OnColumn("InstitutionId").Ascending();

        Create.Index("IX_AffiliationInvite_UserDoctorId")
            .OnTable("AffiliationInvite").InSchema("DoctorAffiliations")
            .OnColumn("UserDoctorId").Ascending();

        Create.Index("IX_AffiliationInvite_UserEmail")
            .OnTable("AffiliationInvite").InSchema("DoctorAffiliations")
            .OnColumn("UserEmail").Ascending();

        Create.Index("IX_AffiliationInvite_Status")
            .OnTable("AffiliationInvite").InSchema("DoctorAffiliations")
            .OnColumn("Status").Ascending();

        // Deletar todos os registros existentes de DoctorAffiliation antes de alterar a estrutura
        Execute.Sql("DELETE FROM Institutions.DoctorAffiliation");

        Execute.Sql("ALTER SCHEMA DoctorAffiliations TRANSFER Institutions.DoctorAffiliation");

        Delete.Column("InviteEmail").FromTable("DoctorAffiliation").InSchema("DoctorAffiliations");
        Delete.Column("Status").FromTable("DoctorAffiliation").InSchema("DoctorAffiliations");

        Alter.Table("DoctorAffiliation").InSchema("DoctorAffiliations")
            .AddColumn("InviteId").AsGuid().Nullable();

        Create.ForeignKey("FK_DoctorAffiliation_AffiliationInvite")
            .FromTable("DoctorAffiliation").InSchema("DoctorAffiliations").ForeignColumn("InviteId")
            .ToTable("AffiliationInvite").InSchema("DoctorAffiliations").PrimaryColumn("Id");

        Create.Index("IX_DoctorAffiliation_InviteId")
            .OnTable("DoctorAffiliation").InSchema("DoctorAffiliations")
            .OnColumn("InviteId").Ascending();

        // Remover índice antes de alterar a coluna UserDoctorId
        Delete.Index("IX_DoctorAffiliation_UserDoctorId")
            .OnTable("DoctorAffiliation").InSchema("DoctorAffiliations");

        Alter.Column("UserDoctorId")
            .OnTable("DoctorAffiliation").InSchema("DoctorAffiliations")
            .AsString(50).NotNullable();

        // Recriar índice após alterar a coluna
        Create.Index("IX_DoctorAffiliation_UserDoctorId")
            .OnTable("DoctorAffiliation").InSchema("DoctorAffiliations")
            .OnColumn("UserDoctorId").Ascending();
    }

    public override void Down()
    {
        // Remover índice antes de alterar a coluna UserDoctorId
        Delete.Index("IX_DoctorAffiliation_UserDoctorId")
            .OnTable("DoctorAffiliation").InSchema("DoctorAffiliations");

        Alter.Column("UserDoctorId")
            .OnTable("DoctorAffiliation").InSchema("DoctorAffiliations")
            .AsString(50).Nullable();

        // Recriar índice após alterar a coluna
        Create.Index("IX_DoctorAffiliation_UserDoctorId")
            .OnTable("DoctorAffiliation").InSchema("DoctorAffiliations")
            .OnColumn("UserDoctorId").Ascending();

        Delete.Index("IX_DoctorAffiliation_InviteId")
            .OnTable("DoctorAffiliation").InSchema("DoctorAffiliations");

        Delete.ForeignKey("FK_DoctorAffiliation_AffiliationInvite")
            .OnTable("DoctorAffiliation").InSchema("DoctorAffiliations");

        Delete.Column("InviteId").FromTable("DoctorAffiliation").InSchema("DoctorAffiliations");

        Alter.Table("DoctorAffiliation").InSchema("DoctorAffiliations")
            .AddColumn("InviteEmail").AsString(200).NotNullable().WithDefaultValue("")
            .AddColumn("Status").AsString(50).NotNullable().WithDefaultValue("Accepted");

        Execute.Sql("ALTER SCHEMA Institutions TRANSFER DoctorAffiliations.DoctorAffiliation");

        Delete.Index("IX_AffiliationInvite_Status")
            .OnTable("AffiliationInvite").InSchema("DoctorAffiliations");

        Delete.Index("IX_AffiliationInvite_UserEmail")
            .OnTable("AffiliationInvite").InSchema("DoctorAffiliations");

        Delete.Index("IX_AffiliationInvite_UserDoctorId")
            .OnTable("AffiliationInvite").InSchema("DoctorAffiliations");

        Delete.Index("IX_AffiliationInvite_InstitutionId")
            .OnTable("AffiliationInvite").InSchema("DoctorAffiliations");

        Delete.ForeignKey("FK_AffiliationInvite_UserDoctor")
            .OnTable("AffiliationInvite").InSchema("DoctorAffiliations");

        Delete.ForeignKey("FK_AffiliationInvite_Institution")
            .OnTable("AffiliationInvite").InSchema("DoctorAffiliations");

        Delete.Table("AffiliationInvite").InSchema("DoctorAffiliations");

        Execute.Sql("IF NOT EXISTS (SELECT * FROM sys.tables t JOIN sys.schemas s ON t.schema_id = s.schema_id WHERE s.name = 'DoctorAffiliations') DROP SCHEMA DoctorAffiliations");
    }
}
