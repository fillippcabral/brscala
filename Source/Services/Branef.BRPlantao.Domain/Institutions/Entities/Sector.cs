using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.Institutions.Entities;

public class Sector : IEntity<Guid>
{
    protected Sector()
    {
        CreatedOn = UpdatedOn = DateTime.UtcNow;
    }

    public Sector(
        Guid institutionId,
        string name,
        int categoryId,
        bool isCriticalCare) : this()
    {
        Id = Guid.NewGuid();
        InstitutionId = institutionId;
        Name = name;
        CategoryId = categoryId;
        IsCriticalCare = isCriticalCare;

    }

    public Guid Id { get; protected set; }
    public Guid InstitutionId { get; protected set; }
    public string Name { get; protected set; }      
    public int CategoryId { get; protected set; }
    public bool IsCriticalCare { get; protected set; }
    public DateTime CreatedOn { get; protected set; }
    public DateTime UpdatedOn { get; protected set; }
    public DateTime? DeletedOn { get; protected set; }

    public void Update(string name, bool isCriticalCare, int categoryId)
    {
        Name = name;
        CategoryId = categoryId;
        IsCriticalCare = isCriticalCare;
        UpdatedOn = DateTime.UtcNow;
    }

    public void Remove() => DeletedOn = DateTime.UtcNow;
}
