using FluentMigrator;
using System;

namespace Branef.BRPlantao.Migrations
{
    [Migration(2025051700001)]
    public class CreateWorkerInfoAndSeedFileTransferWorker : Migration
    {
        public override void Up()
        {
            Create.Schema("Workers");

            Create.Table("WorkerInfo").InSchema("Workers")
               .WithColumn("Id").AsInt32().PrimaryKey().Identity()
               .WithColumn("ServiceKey").AsString(255).NotNullable()
               .WithColumn("ClassName").AsString(255).NotNullable()
               .WithColumn("IntervalInSeconds").AsInt32().Nullable()
               .WithColumn("LastRunTime").AsDateTime2().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
               .WithColumn("StartDate").AsDateTime2().NotNullable()
               .WithColumn("ExpireDate").AsDateTime2().NotNullable()
               .WithColumn("IsEnabled").AsBoolean().NotNullable()
               .WithColumn("Parameters").AsString(int.MaxValue).Nullable().WithDefaultValue("") // <- permitir vazio
               .WithColumn("IsFixedInterval").AsBoolean().NotNullable();

        }

        public override void Down()
        {
            Delete.Table("WorkerInfo");
            Delete.Schema("Workers");
        }
    }
}
