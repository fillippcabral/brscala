using FluentMigrator;

namespace Branef.BRPlantao.Migrations;

[Migration(20251117175600)]
public class CreateInstitutionsSpecialtyTable : Migration
{
    public override void Up()
    {

        Create.Table("SectorCategory").InSchema("Institutions")
            .WithColumn("Id").AsInt32().NotNullable().PrimaryKey()
            .WithColumn("Name").AsString(255).NotNullable()
            .WithColumn("MedicalComplexity").AsString(50).Nullable()
            .WithColumn("CreatedOn").AsDateTime().NotNullable()
            .WithColumn("UpdatedOn").AsDateTime().NotNullable()
            .WithColumn("DeletedOn").AsDateTime().Nullable();

        var basePath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Seeds"));
        SeedSpecialties(Path.Combine(basePath, "sector_categories.csv"));
    }
    public override void Down()
    {
        Delete.Table("SectorCategory").InSchema("Institutions");

    }

    private void SeedSpecialties(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Arquivo não encontrado: {filePath}");

        var lines = File.ReadAllLines(filePath).Skip(1);

        foreach (var line in lines)
        {
            var parts = line.Split(',');

            if (parts.Length < 3)
                continue;

            var id = int.Parse(parts[0]);
            var name = parts[1];
            var medicalComplexity = parts[2];

            Insert.IntoTable("SectorCategory").InSchema("Institutions").Row(new
            {
                Id = id,
                Name = name,
                MedicalComplexity = medicalComplexity,
                CreatedOn = DateTime.UtcNow,
                UpdatedOn = DateTime.UtcNow,
            });
        }
    }
   
}
