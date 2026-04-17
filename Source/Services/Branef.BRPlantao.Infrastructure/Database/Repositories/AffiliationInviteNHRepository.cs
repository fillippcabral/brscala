using Branef.BRPlantao.Domain.DoctorAffiliations;
using Branef.BRPlantao.Domain.DoctorAffiliations.Repositories;
using Branef.BRPlantao.Infrastructure.EventsBus;
using Conecti.Data;
using Microsoft.Extensions.Configuration;
using NHibernate;
using NHibernate.Linq;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Infrastructure.Database.Repositories;

public class AffiliationInviteNHRepository : EventBusRepository<AffiliationInvite>, IAffiliationInviteRepository
{
    public AffiliationInviteNHRepository(IConfiguration configuration, IUnitOfWorkFactory<ISession> sessionManager, IServiceProvider serviceProvider) : base(configuration, sessionManager, serviceProvider)
    {
    }

    public async Task<AffiliationInvite> GetByAsync(Expression<Func<AffiliationInvite, bool>> predicate, List<Expression<Func<AffiliationInvite, object>>> includes = null)
    {
        using var unitOfWork = UnitOfWorkFactory.Get(false);
        var context = unitOfWork.Context;
        var query = context.Query<AffiliationInvite>().Where(predicate);

        if (includes != null)
        {
            foreach (var include in includes)
            {
                query = query.Fetch(include);
            }
        }

        var results = await query.ToListAsync();
        return results.FirstOrDefault();
    }
}