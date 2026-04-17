using Conecti.Data;

namespace Branef.BRPlantao.Domain.DutyRecurrences
{
    public interface IDutyRecurrenceRepository : IRepository<DutyRecurrence>
    {
        Task<ICollection<DutyRecurrence>> GetAsyncBySectorId(Guid sectorId);
    }
}