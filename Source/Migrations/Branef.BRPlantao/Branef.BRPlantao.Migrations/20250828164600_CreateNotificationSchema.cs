using System.Data;
using FluentMigrator;

namespace Branef.BRPlantao.Migrations
{
    [Migration(20250828164600)]
    public class CreateNotificationchema : Migration
    {
        public override void Up()
        {
            // Schema principal
            //Create.Schema("Notifications");

            // NotificationTemplate
            Create.Table("NotificationTemplate")
                .WithColumn("Id").AsInt32().PrimaryKey().Identity() // Id identity igual ao mapping
                .WithColumn("IsHtml").AsBoolean().NotNullable()
                .WithColumn("Language").AsString(50).NotNullable()
                .WithColumn("Parameters").AsString(int.MaxValue).Nullable()
                .WithColumn("Name").AsString(200).NotNullable()
                .WithColumn("Server").AsString(200).Nullable()
                .WithColumn("FromName").AsString(200).NotNullable()
                .WithColumn("FromAddress").AsString(300).NotNullable()
                .WithColumn("ReplyToAddress").AsString(300).Nullable()
                .WithColumn("BounceAddress").AsString(300).Nullable()
                .WithColumn("Subject").AsString(500).NotNullable()
                .WithColumn("Body").AsString(int.MaxValue).NotNullable()
                .WithColumn("ClassBuilder").AsString(500).Nullable();

            // Notification
            Create.Table("Notification")
                .WithColumn("Id").AsInt32().PrimaryKey().Identity()
                .WithColumn("RecipientId").AsGuid().NotNullable()
                .WithColumn("TemplateId").AsInt32().Nullable() 
                .WithColumn("Title").AsString(256).NotNullable()
                .WithColumn("Message").AsString(int.MaxValue).NotNullable()
                .WithColumn("CreatedOn").AsDateTime().NotNullable()
                .WithColumn("UpdatedOn").AsDateTime().NotNullable()
                .WithColumn("DeletedOn").AsDateTime().Nullable();

            // Foreign Key
            Create.ForeignKey("FK_Notification_Template")
                .FromTable("Notification").ForeignColumn("TemplateId")
                .ToTable("NotificationTemplate").PrimaryColumn("Id")
                .OnDelete(Rule.None);
        }

        public override void Down()
        {
            // Notification
            Delete.Index("IX_Notification_Tenant_Recipient_Created").OnTable("Notification");
            Delete.ForeignKey("FK_Notification_Template").OnTable("Notification");
            Delete.Table("Notification");

            // NotificationTemplate
            Delete.Index("IX_NotificationTemplate_Query").OnTable("NotificationTemplate");
            Delete.UniqueConstraint("UK_NotificationTemplate_Tenant_Action_Version").FromTable("NotificationTemplate");
            Delete.Table("NotificationTemplate");
            Delete.Schema("Notifications");
        }
    }
}