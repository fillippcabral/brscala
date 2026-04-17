using Branef.BRPlantao.Domain.Reports;
using Branef.BRPlantao.Infrastructure.EventsBus;
using Conecti.Data;
using Microsoft.Extensions.Configuration;
using NHibernate;
using NHibernate.Linq;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Infrastructure.Database.Repositories;

public class ExportRequestNHRepository(
    IConfiguration configuration,
    IUnitOfWorkFactory<ISession> sessionManager,
    IServiceProvider serviceProvider)
    : EventBusRepository<ExportRequest>(configuration, sessionManager, serviceProvider),
      IExportRequestRepository
{
    public async Task<ExportRequest> GetByAsync(Expression<Func<ExportRequest, bool>> predicate)
    {
        using var unitOfWork = UnitOfWorkFactory.Get(false);
        var context = unitOfWork.Context;
        var results = await context.Query<ExportRequest>().Where(predicate).ToListAsync();
        return results.FirstOrDefault();
    }

    public async Task<IList<ExportRequest>> ListByAsync(Expression<Func<ExportRequest, bool>> predicate)
    {
        using var unitOfWork = UnitOfWorkFactory.Get(false);
        var context = unitOfWork.Context;
        return await context.Query<ExportRequest>().Where(predicate).ToListAsync();
    }
}
