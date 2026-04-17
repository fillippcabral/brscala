using Branef.BRPlantao.SharedKernel.Enums;
using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.Logs;

public class AuditDataAccess : IEntity<Guid>
{
    public AuditDataAccess()
    {
        Id = Guid.NewGuid();
        AccessedOn = DateTime.Now;
    }

    public AuditDataAccess(
        string userAutenticatorId,
        ApplicationTypeEnum applicationType,
        string entityName,
        string? entityId,
        string origin) : this()
    {
        UserAutenticatorId = userAutenticatorId;
        ApplicationType = applicationType;
        EntityName = entityName;
        EntityId = entityId;
        Origin = origin;
    }

    public Guid Id { get; set; }
    public string UserAutenticatorId { get; private set; }
    public ApplicationTypeEnum ApplicationType { get; private set; }
    public string EntityName { get; private set; }
    public string? EntityId { get; private set; }
    public string Origin { get; private set; }
    public DateTime AccessedOn { get; private set; }
}
