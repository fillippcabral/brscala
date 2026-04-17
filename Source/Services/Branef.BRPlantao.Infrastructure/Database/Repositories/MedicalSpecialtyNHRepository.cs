using Branef.BRPlantao.Domain.MedicalSpecialty;
using Branef.BRPlantao.Infrastructure.EventsBus;
using Conecti.Data;
using Microsoft.Extensions.Configuration;
using NHibernate;
using NHibernate.Linq;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Infrastructure.Database.Repositories
{
    public class MedicalSpecialtyNHRepository(IConfiguration configuration,
                                                IUnitOfWorkFactory<ISession> sessionManager,
                                                IServiceProvider serviceProvider) : EventBusRepository<MedicalSpecialty>(configuration,
                                                                                                                        sessionManager,
                                                                                                                        serviceProvider),
                                                IMedicalSpecialtyRepository
    {
        public async Task<MedicalSpecialty> GetAsyncBy(Expression<Func<MedicalSpecialty, bool>> predicate)
        {
            using var unitOfWork = UnitOfWorkFactory.Get(false);
            return await unitOfWork.Context.Query<MedicalSpecialty>()
                                          .Where(predicate)
                                          .FirstOrDefaultAsync();
        }
    }
}
