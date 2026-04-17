using Branef.BRPlantao.SharedKernel.Enums;
using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.Logs;

public class AuditLog : IEntity<Guid>
{
    public AuditLog()
    {
        Id = Guid.NewGuid();
        CreatedOn = DateTime.Now;
    }

    public AuditLog(string description) : this()
    {
        Description = description;
    }

    public AuditLog(
        string userId,
        ApplicationTypeEnum applicationType,
        string? clientIpAddress, 
        string? entityId, 
        string? parentEntityId, 
        string entityName, 
        string eventName, 
        string key, 
        string oldValue, 
        string currentValue,
        string description,
        string message) : this()
    {
        UserAutenticatorId = userId;
        ApplicationType = applicationType;
        ClientIpAddress = clientIpAddress;
        EntityId = entityId;
        ParentEntityId = parentEntityId;
        EntityName = entityName;
        EventName = eventName;
        KeyName = key;
        OldValue = oldValue;
        CurrentValue = currentValue;
        Description = description;
        Message = message;
    }

    public Guid Id { get; set; }
    public ApplicationTypeEnum ApplicationType { get; private set; }
    public string? EntityId { get; private set; }
    public string? ParentEntityId { get; private set; }
    public string UserAutenticatorId { get; set; }
    public string EntityName { get; private set; }
    public string EventName { get; private set; }
    public string? ClientIpAddress { get; private set; }
    public string KeyName { get; private set; }
    public string Description { get; private set; }
    public string? Message { get; private set; }
    public string? OldValue { get; private set; }
    public string? CurrentValue { get; private set; } 
    public DateTime? CreatedOn { get; protected set; }
}