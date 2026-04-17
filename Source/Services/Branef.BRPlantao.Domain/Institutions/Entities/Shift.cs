using Branef.BRPlantao.Domain.Institutions.ValueObjects;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.Institutions.Entities;

public class Shift : IEntity<Guid>
{
    protected Shift()
    {
        CreatedOn = UpdatedOn = DateTime.UtcNow;
        Id = Guid.NewGuid();
    }

    public Shift(Guid institutionId, string name, TimeSpan start,TimeSpan end, string colorHex) : this()
    {
        if (!ColorHexValidator.IsValid(colorHex))
            throw new BusinessException("Shift", "Cor hexadecimal inválida.");
        
        InstitutionId = institutionId;
        Name = name;
        Hours = HourRange.Create(start, end);         
        ColorHex = colorHex;
    }

    public Guid Id { get; protected set; }
    public Guid InstitutionId { get; protected set; }
    public string Name { get; protected set; }
    public string ColorHex { get; protected set; }
    public HourRange Hours { get; protected set; }
    public DateTime CreatedOn { get; protected set; }
    public DateTime UpdatedOn { get; protected set; }
    public DateTime? DeletedOn { get; protected set; }

    public void Update(string name, TimeSpan startTime, TimeSpan endTime, string colorHex = null)
    {

        Name = name.Trim();
        Hours = HourRange.Create(startTime, endTime);
        
        if (colorHex is not null)
            ColorHex = colorHex;
        
        UpdatedOn = DateTime.UtcNow;
    }

    public void Remove()
        => DeletedOn = DateTime.UtcNow;
}
