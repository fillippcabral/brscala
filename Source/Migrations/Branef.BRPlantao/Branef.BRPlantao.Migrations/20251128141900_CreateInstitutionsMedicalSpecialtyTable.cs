using FluentMigrator;

namespace Branef.BRPlantao.Migrations;

[Migration(20251128141900)]
public class CreateInstitutionsMedicalSpecialtyTable : Migration
{
    public override void Up()
    {

        Create.Table("MedicalSpecialty").InSchema("Institutions")
            .WithColumn("Id").AsInt32().NotNullable().PrimaryKey()
            .WithColumn("Name").AsString(255).NotNullable()
            .WithColumn("CreatedOn").AsDateTime().NotNullable()
            .WithColumn("UpdatedOn").AsDateTime().NotNullable()
            .WithColumn("DeletedOn").AsDateTime().Nullable();

        var basePath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Seeds"));
        SeedSpecialties(Path.Combine(basePath, "medical_specialties.csv"));
    }
    public override void Down()
    {
        Delete.Table("MedicalSpecialty").InSchema("Institutions");

    }

    private void SeedSpecialties(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Arquivo não encontrado: {filePath}");

        var lines = File.ReadAllLines(filePath).Skip(1);

        foreach (var line in lines)
        {
            var parts = line.Split(',');

            if (parts.Length < 2)
                continue;

            var id = int.Parse(parts[0]);
            var name = parts[1];

            Insert.IntoTable("MedicalSpecialty").InSchema("Institutions").Row(new
            {
                Id = id,
                Name = name,
                CreatedOn = DateTime.UtcNow,
                UpdatedOn = DateTime.UtcNow,
            });
        }
    }
   
}
