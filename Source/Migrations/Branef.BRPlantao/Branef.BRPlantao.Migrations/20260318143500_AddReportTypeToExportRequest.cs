using FluentMigrator;

namespace Branef.BRPlantao.Migrations
{
    [Migration(20260318143500)]
    public class AddReportTypeToExportRequest : Migration
    {
        public override void Up()
        {
            Alter.Table("ExportRequest").InSchema("Reports")
                .AddColumn("ReportType").AsString(50).Nullable();

            Execute.Sql(@"
                UPDATE Reports.ExportRequest
                SET ReportType = CASE QueryTypeName
                    WHEN 'ExportDutyHistoryQuery' THEN 'DutyHistory'
                    WHEN 'ExportDutyAnnouncementHistoryQuery' THEN 'AnnouncementHistory'
                    WHEN 'ExportDutyExchangeHistoryQuery' THEN 'ExchangeHistory'
                    WHEN 'ExportAuditLogsQuery' THEN 'AuditLogs'
                    ELSE 'DutyHistory'
                END
            ");

            Alter.Column("ReportType").OnTable("ExportRequest").InSchema("Reports")
                .AsString(50).NotNullable();

            Create.Index("IX_ExportRequest_ReportType")
                .OnTable("ExportRequest").InSchema("Reports")
                .OnColumn("ReportType");

            Create.Index("IX_ExportRequest_RequesterUserId")
                .OnTable("ExportRequest").InSchema("Reports")
                .OnColumn("RequesterUserId");
        }

        public override void Down()
        {
            Delete.Index("IX_ExportRequest_RequesterUserId").OnTable("ExportRequest").InSchema("Reports");
            Delete.Index("IX_ExportRequest_ReportType").OnTable("ExportRequest").InSchema("Reports");
            Delete.Column("ReportType").FromTable("ExportRequest").InSchema("Reports");
        }
    }
}
