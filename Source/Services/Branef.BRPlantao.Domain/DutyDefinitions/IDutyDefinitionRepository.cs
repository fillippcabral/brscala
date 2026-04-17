using Conecti.Data;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Domain.DutyDefinitions
{
    public interface IDutyDefinitionRepository : IRepository<DutyDefinition>
    {
        Task<DutyDefinition> GetAsyncBy(Expression<Func<DutyDefinition, bool>> predicate);
        Task<ICollection<DutyDefinition>> GetActiveDefinitionsAsyncBySectorId(Guid sectorId);
    }
}