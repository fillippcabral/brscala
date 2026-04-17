#nullable disable
using Branef;
using Branef.BRPlantao.SharedKernel.Enums;

namespace Branef.BRPlantao.Infrastructure.AuditLogs;

public record AuditLogDTO
{
    public string UserId { get; init; } = string.Empty;
    public ApplicationTypeEnum ApplicationType { get; init; }
    public string IpAddress { get; init; } = string.Empty;
    public string EntityId { get; init; }
    public string ParentEntityId { get; init; }
    public string EntityName { get; init; } = string.Empty;
    public string EventName { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public string Key { get; init; } = string.Empty;
    public string OldValue { get; init; } = string.Empty;
    public string CurrentValue { get; init; } = string.Empty;
    public string Method { get; init; } = string.Empty;
    public string Route { get; init; } = string.Empty;
    public int StatusCode { get; init; }
}
