using Branef.BRPlantao.Domain.Logs;
using Branef.BRPlantao.Infrastructure.EventsBus;
using Conecti.Data;
using Microsoft.Extensions.Configuration;
using NHibernate;

namespace Branef.BRPlantao.Infrastructure.Database.Repositories;

public class AuditLogNHRepository : EventBusRepository<AuditLog>, IAuditLogRepository
{
    public AuditLogNHRepository(IConfiguration configuration,
        IUnitOfWorkFactory<ISession> sessionManager, IServiceProvider serviceProvider) :
        base(configuration, sessionManager, serviceProvider) { }

    public async Task AddAsync(AuditLogInternal auditLogInternal)
    {
        using (var unitOfWork = UnitOfWorkFactory.Get(false))
        {
            await base.AddAsync(auditLogInternal);
        }
    }

    public async Task AddAsync(AuditDataAccess auditDataAccess)
    {
        using (var unitOfWork = UnitOfWorkFactory.Get(false))
        {
            await base.AddAsync(auditDataAccess);
        }
    }
}