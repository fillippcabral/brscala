using Branef.BRPlantao.Domain.DutyRecurrences;
using Branef.BRPlantao.Infrastructure.EventsBus;
using Conecti.Data;
using Microsoft.Extensions.Configuration;
using NHibernate;
using NHibernate.Linq;

namespace Branef.BRPlantao.Infrastructure.Database.Repositories
{
    public class DutyRecurrenceNHRepository(IConfiguration configuration,
                                            IUnitOfWorkFactory<ISession> sessionManager,
                                            IServiceProvider serviceProvider) : EventBusRepository<DutyRecurrence>
                                            (configuration, sessionManager, serviceProvider),
                                            IDutyRecurrenceRepository
    {
        public async Task<ICollection<DutyRecurrence>> GetAsyncBySectorId(Guid sectorId)
        {
            var unitOfWork = UnitOfWorkFactory.Get(false);
            return await unitOfWork.Context.Query<DutyRecurrence>()
                                            .Where(dr => dr.SectorId == sectorId && !dr.Canceled)
                                            .ToListAsync();
        }
    }
}
