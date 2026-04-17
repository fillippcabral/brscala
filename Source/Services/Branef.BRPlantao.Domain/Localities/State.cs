using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.Localities;

public class State : IEntity<int>
{
    public State()
    {
        
    }

    public int Id { get; set; }
    public string Name { get; set; }
    public string Acronym { get; set; }
    public bool Active { get; set; }
    public DateTime? CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public DateTime? DeletedOn { get; set; }
}