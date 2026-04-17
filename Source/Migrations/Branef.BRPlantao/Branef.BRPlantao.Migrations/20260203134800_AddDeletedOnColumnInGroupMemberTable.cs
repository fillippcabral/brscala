using FluentMigrator;

namespace Branef.BRPlantao.Migrations
{
    [Migration(20260203134800)]
    public class AddDeletedOnColumnInGroupMemberTable : Migration
    {
        public override void Down()
        {
            Delete.Column("DeletedOn")
                .FromTable("GroupMember").InSchema("Institutions");
        }

        public override void Up()
        {
            Alter.Table("GroupMember").InSchema("Institutions")
                .AddColumn("DeletedOn")
                .AsDateTime()
                .Nullable();

            Execute.Sql(@"
                        UPDATE gm
                        SET gm.DeletedOn = GETDATE()
                        FROM Institutions.GroupMember gm
                        INNER JOIN Institutions.[Group] g ON g.Id = gm.GroupId
                        WHERE g.DeletedOn IS NOT NULL;"
                        );
        }
    }
}
