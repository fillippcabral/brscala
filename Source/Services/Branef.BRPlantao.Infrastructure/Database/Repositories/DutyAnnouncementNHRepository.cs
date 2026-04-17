using Branef.BRPlantao.Domain.DutyAnnouncements;
using Branef.BRPlantao.Infrastructure.EventsBus;
using Conecti.Data;
using Microsoft.Extensions.Configuration;
using NHibernate;
using NHibernate.Linq;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Infrastructure.Database.Repositories;

public class DutyAnnouncementNHRepository(IConfiguration configuration,
                                          IUnitOfWorkFactory<ISession> sessionManager,
                                          IServiceProvider serviceProvider) : EventBusRepository<DutyAnnouncement>(configuration, sessionManager, serviceProvider),
                                          IDutyAnnouncementRepository
{
    public async Task<DutyAnnouncement> GetByAsync(Expression<Func<DutyAnnouncement, bool>> predicate, List<Expression<Func<DutyAnnouncement, object>>> includes = null)
    {
        using var unitOfWork = UnitOfWorkFactory.Get(false);
        var query = unitOfWork.Context.Query<DutyAnnouncement>().Where(predicate);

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

    public async Task<IList<DutyAnnouncement>> FindAsyncBy(Expression<Func<DutyAnnouncement, bool>> predicate)
    {
        using var unitOfWork = UnitOfWorkFactory.Get(false);
        return await unitOfWork.Context.Query<DutyAnnouncement>().Where(predicate).ToListAsync();
    }
}