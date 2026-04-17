using FluentMigrator;

namespace Branef.BRPlantao.Migrations
{
    [Migration(20260305163000)]
    public class CreateExportRequestTable : Migration
    {
        public override void Up()
        {
            Create.Schema("Reports");

            Create.Table("ExportRequest").InSchema("Reports")
                .WithColumn("Id").AsGuid().PrimaryKey()
                .WithColumn("InstitutionId").AsGuid().Nullable()
                .WithColumn("QueryTypeName").AsString(200).NotNullable()
                .WithColumn("QueryParametersJson").AsCustom("nvarchar(max)").NotNullable()
                .WithColumn("Status").AsString(50).NotNullable()
                .WithColumn("FileUrl").AsString(2048).Nullable()
                .WithColumn("FileName").AsString(500).Nullable()
                .WithColumn("ErrorMessage").AsString(2048).Nullable()
                .WithColumn("RequesterUserId").AsString(50).NotNullable()
                .WithColumn("RequestedOn").AsDateTime().NotNullable()
                .WithColumn("ProcessingStartedOn").AsDateTime().Nullable()
                .WithColumn("CompletedOn").AsDateTime().Nullable();

            Create.ForeignKey("FK_ExportRequest_Institution")
                .FromTable("ExportRequest").InSchema("Reports").ForeignColumn("InstitutionId")
                .ToTable("Institution").InSchema("Institutions").PrimaryColumn("Id");

            Create.ForeignKey("FK_ExportRequest_User")
                .FromTable("ExportRequest").InSchema("Reports").ForeignColumn("RequesterUserId")
                .ToTable("User").InSchema("Users").PrimaryColumn("Id");

            Create.Index("IX_ExportRequest_InstitutionId")
                .OnTable("ExportRequest").InSchema("Reports")
                .OnColumn("InstitutionId");

            Create.Index("IX_ExportRequest_Status")
                .OnTable("ExportRequest").InSchema("Reports")
                .OnColumn("Status");
        }

        public override void Down()
        {
            Delete.ForeignKey("FK_ExportRequest_User").OnTable("ExportRequest").InSchema("Reports");
            Delete.ForeignKey("FK_ExportRequest_Institution").OnTable("ExportRequest").InSchema("Reports");
            Delete.Table("ExportRequest").InSchema("Reports");
            Delete.Schema("Reports");
        }
    }
}
