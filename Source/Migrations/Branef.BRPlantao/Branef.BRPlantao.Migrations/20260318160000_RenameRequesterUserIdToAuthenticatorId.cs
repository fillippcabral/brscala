using FluentMigrator;

namespace Branef.BRPlantao.Migrations
{
    [Migration(20260318160000)]
    public class RenameRequesterUserIdToAuthenticatorId : Migration
    {
        public override void Up()
        {
            Delete.ForeignKey("FK_ExportRequest_User")
                .OnTable("ExportRequest").InSchema("Reports");

            Rename.Column("RequesterUserId")
                .OnTable("ExportRequest").InSchema("Reports")
                .To("RequestUserAuthenticatorId");

            Execute.Sql(@"
                UPDATE er
                SET er.RequestUserAuthenticatorId = u.AutenticatorId
                FROM Reports.ExportRequest er
                INNER JOIN Users.[User] u ON u.Id = er.RequestUserAuthenticatorId
            ");
        }

        public override void Down()
        {
            Execute.Sql(@"
                UPDATE er
                SET er.RequestUserAuthenticatorId = u.Id
                FROM Reports.ExportRequest er
                INNER JOIN Users.[User] u ON u.AutenticatorId = er.RequestUserAuthenticatorId
            ");

            Rename.Column("RequestUserAuthenticatorId")
                .OnTable("ExportRequest").InSchema("Reports")
                .To("RequesterUserId");

            Create.ForeignKey("FK_ExportRequest_User")
                .FromTable("ExportRequest").InSchema("Reports").ForeignColumn("RequesterUserId")
                .ToTable("User").InSchema("Users").PrimaryColumn("Id");
        }
    }
}
