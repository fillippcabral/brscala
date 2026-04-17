using Branef.BRPlantao.Domain.DutyDefinitions;
using Branef.BRPlantao.Infrastructure.EventsBus;
using Conecti.Data;
using Microsoft.Extensions.Configuration;
using NHibernate;
using NHibernate.Linq;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Infrastructure.Database.Repositories
{
    public class DutyDefinitionNHRepository(IConfiguration configuration,
                                    IUnitOfWorkFactory<ISession> sessionManager,
                                    IServiceProvider serviceProvider) : EventBusRepository<DutyDefinition>(configuration, sessionManager, serviceProvider),
                                    IDutyDefinitionRepository
    {
        public async Task<DutyDefinition> GetAsyncBy(Expression<Func<DutyDefinition, bool>> predicate)
        {
            using var unitOfWork = UnitOfWorkFactory.Get(false);
            return await unitOfWork.Context.Query<DutyDefinition>()
                                          .Where(predicate)
                                          .FirstOrDefaultAsync();
        }

        public async Task<ICollection<DutyDefinition>> GetActiveDefinitionsAsyncBySectorId(Guid sectorId)
        {
            var unitOfWork = UnitOfWorkFactory.Get(false);
            return await unitOfWork.Context.Query<DutyDefinition>()
                                            .Where(dd => dd.SectorId == sectorId && dd.Active)
                                            .ToListAsync();
        }
    }
}
