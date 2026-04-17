using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.MedicalSpecialty;

public class MedicalSpecialty : IEntity<int>
{
    public MedicalSpecialty() { }

    public int Id { get; set; }
    public string Name { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime UpdatedOn { get; set; }
    public DateTime? DeletedOn { get; set; }

}