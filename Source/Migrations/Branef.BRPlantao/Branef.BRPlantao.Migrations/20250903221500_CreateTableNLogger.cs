using FluentMigrator;

namespace Branef.BRPlantao.Migrations
{
    [Migration(20250903221500)]
    public class CreateTableNLogger : Migration
    {
        public override void Up()
        {
			Create.Schema("Logs");

            Execute.Sql(@"
                CREATE TABLE [Logs].[NLogger](
                    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                    [EventDate] DATETIME NULL,
                    [MethodName] NVARCHAR(255) NULL,
                    [Action] NVARCHAR(500) NULL,
                    [LogLevel] NVARCHAR(50) NULL,
                    [Message] NVARCHAR(MAX) NULL,
                    [Exception] NVARCHAR(MAX) NULL,
                    [StackTrace] NVARCHAR(MAX) NULL,
                    [Application] NVARCHAR(200) NULL,
                    [Host] NVARCHAR(40) NULL,
                    [Machine] NVARCHAR(255) NULL,
                    [Parameters] NVARCHAR(MAX) NULL,
                    [OnCreated] DATETIME NOT NULL
                );");
        }

        public override void Down()
        {
            Delete.Table("NLogger");
        }
    }
}