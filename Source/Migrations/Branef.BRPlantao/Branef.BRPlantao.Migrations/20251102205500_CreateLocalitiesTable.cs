using FluentMigrator;

namespace Branef.BRPlantao.Migrations;

[Migration(20251102205500)]
public class CreateLocalitiesTable : Migration
{
    public override void Up()
    {
        Create.Schema("Localities");
        Create.Table("State").InSchema("Localities")
            .WithColumn("Id").AsInt32().NotNullable().PrimaryKey()
            .WithColumn("Name").AsString(255).NotNullable()
            .WithColumn("Acronym").AsString(10).Nullable()
            .WithColumn("Active").AsBoolean().NotNullable()
            .WithColumn("CreatedOn").AsDateTime().NotNullable()
            .WithColumn("UpdatedOn").AsDateTime().NotNullable()
            .WithColumn("DeletedOn").AsDateTime().Nullable();

        Create.Table("City").InSchema("Localities")
            .WithColumn("Id").AsInt32().NotNullable().PrimaryKey()
            .WithColumn("StateId").AsInt32().NotNullable()
            .WithColumn("Name").AsString(255).NotNullable()
            .WithColumn("Active").AsBoolean().NotNullable()
            .WithColumn("CreatedOn").AsDateTime().NotNullable()
            .WithColumn("UpdatedOn").AsDateTime().NotNullable()
            .WithColumn("DeletedOn").AsDateTime().Nullable();

        Create.ForeignKey("FK_City_State_StateId")
            .FromTable("City").InSchema("Localities").ForeignColumn("StateId")
            .ToTable("State").InSchema("Localities").PrimaryColumn("Id");

        var basePath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Seeds"));
        SeedStates(Path.Combine(basePath, "states.csv"));
        SeedCities(Path.Combine(basePath, "cities.csv"));  
    }
    public override void Down()
    {
        Delete.Table("City").InSchema("Localities");
        Delete.Table("State").InSchema("Localities");
        Delete.Schema("Localities");
    }

    private void SeedStates(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Arquivo não encontrado: {filePath}");

        var lines = File.ReadAllLines(filePath).Skip(1);

        foreach (var line in lines)
        {
            var parts = line.Split(';');

            if (parts.Length < 5)
                continue;

            var id = int.Parse(parts[0]);
            var name = parts[3];
            var acronym = parts[4];
            var active = bool.Parse(parts[5]);

            Insert.IntoTable("State").InSchema("Localities").Row(new
            {
                Id = id,
                Name = name,
                Acronym = acronym,
                Active = true,
                CreatedOn = DateTime.Now,
                UpdatedOn = DateTime.Now,
            });
        }
    }

    private void SeedCities(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Arquivo não encontrado: {filePath}");

        var lines = File.ReadAllLines(filePath).Skip(1);

        foreach (var line in lines)
        {
            var parts = line.Split(';');

            if (parts.Length < 4)
                continue;

            var id = int.Parse(parts[0]);
            var stateId = int.Parse(parts[1]);
            var name = parts[3];

            Insert.IntoTable("City").InSchema("Localities").Row(new
            {
                Id = id,
                StateId = stateId,
                Name = name,
                Active = true,
                CreatedOn = DateTime.UtcNow,
                UpdatedOn = DateTime.UtcNow,
            });
        }
    }
}
