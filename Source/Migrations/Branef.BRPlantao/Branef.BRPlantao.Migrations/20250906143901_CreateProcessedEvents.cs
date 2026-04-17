using FluentMigrator;

namespace Branef.BRPlantao.Migrations
{
    [Migration(20250906143901)]
    public class CreateProcessedEvents : Migration
    {
        public override void Up()
        {
            Create.Schema("ProcessedEvents");
            Create.Table("ProcessedEvent").InSchema("ProcessedEvents")
                .WithColumn("Id").AsGuid().NotNullable().PrimaryKey()
                .WithColumn("MessageId").AsString(128).NotNullable()
                .WithColumn("Source").AsString(500).NotNullable()
                .WithColumn("StartedOn").AsDateTime().NotNullable()
                .WithColumn("ProcessedOn").AsDateTime().Nullable()
                .WithColumn("ExpiresOn").AsDateTime().Nullable()
                .WithColumn("Status").AsString(16).NotNullable().WithDefaultValue("Started")
                .WithColumn("Error").AsString(int.MaxValue).Nullable();

            Create.Index("IX_ProcessedEvent_Status_StartedOn")
                   .OnTable("ProcessedEvent").InSchema("ProcessedEvents")
                   .OnColumn("Status").Ascending()
                   .OnColumn("StartedOn").Descending();
        }
        public override void Down()
        {
            Delete.Table("ProcessedEvent");
            Delete.Schema("ProcessedEvents");
        }
    }
}