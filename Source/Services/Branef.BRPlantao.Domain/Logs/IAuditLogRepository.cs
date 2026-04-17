using Conecti.Data;

namespace Branef.BRPlantao.Domain.Logs;

public interface IAuditLogRepository : IRepository<AuditLog>
{
    Task AddAsync(AuditLogInternal auditLogInternal);
    Task AddAsync(AuditDataAccess auditDataAccess);
}
