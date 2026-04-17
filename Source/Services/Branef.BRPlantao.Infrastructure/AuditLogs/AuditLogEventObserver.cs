#nullable disable
using Branef.BRPlantao.Domain.Logs;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Events;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Reflection;

namespace Branef.BRPlantao.Infrastructure.AuditLogs;

/// <summary>
/// Observer para registro de auditoria de eventos.
/// Este observer envolve os event handlers e registra os logs de auditoria após a execução.
/// </summary>
public class AuditLogEventObserver<TEvent> : IEventHandler<TEvent>
    where TEvent : class, IDomainEvent
{
    private readonly IEventHandler<TEvent> _inner;
    private readonly IAuditLogRepository _auditLogRepository;
    private readonly IUserRepository _userRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<AuditLogEventObserver<TEvent>> _logger;

    public AuditLogEventObserver(
        IEventHandler<TEvent> inner,
        IAuditLogRepository auditLogRepository,
        IUserRepository userRepository,
        IHttpContextAccessor httpContextAccessor,
        ILogger<AuditLogEventObserver<TEvent>> logger)
    {
        _inner = inner;
        _auditLogRepository = auditLogRepository;
        _httpContextAccessor = httpContextAccessor;
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task HandleAsync(TEvent @event)
    {
        await _inner.HandleAsync(@event);

        var auditLogAttribute = GetAuditLogAttribute();

        if (auditLogAttribute is null)
            return;

        try
        {
            await LogAuditAsync(@event, auditLogAttribute);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error writing audit log for event {EventType}", typeof(TEvent).Name);
            var auditLog = new AuditLog($"Erro ao salvar log de auditoria para o evento {typeof(TEvent).Name}");
            await _auditLogRepository.AddAsync(auditLog);
        }
    }

    private AuditLogAttribute GetAuditLogAttribute()
        => _inner.GetType().GetTypeInfo().GetCustomAttribute<AuditLogAttribute>();

    private async Task LogAuditAsync(TEvent @event, AuditLogAttribute attribute)
    {
        var context = _httpContextAccessor.HttpContext;
        if (context is null)
            return;

        var token = KeycloakDecoder.DecodeJwtPayload(_httpContextAccessor);
        var userId = token?.UserId;

        if (userId is null)
            return;

        var user = await _userRepository.GetUserByAutenticatorId(userId);

        if (user == null)
            return;

        var applicationType = AuditLogHelper.ToApplicationType(user.UserType);
        var auditData = ExtractAuditData(@event, attribute, context, userId, applicationType);

        await AuditLogHelper.SaveAuditLogsAsync(auditData, _auditLogRepository);
    }

    private static AuditLogDTO ExtractAuditData(
        TEvent @event,
        AuditLogAttribute attribute,
        HttpContext context,
        string userId,
        ApplicationTypeEnum applicationType)
    {
        var eventType = @event.GetType();
        string description = Convert.ToString(eventType.GetProperty(attribute.Description)?.GetValue(@event), CultureInfo.InvariantCulture);

        return new AuditLogDTO
        {
            UserId = userId,
            ApplicationType = applicationType,
            IpAddress = context.Connection?.RemoteIpAddress?.ToString() ?? string.Empty,
            EntityId = AuditLogHelper.GetPropertyValue(eventType, @event, "Id"),
            ParentEntityId = AuditLogHelper.GetPropertyValue(eventType, @event, "ParentId"),
            EntityName = attribute.EntityName?.Trim() ?? string.Empty,
            EventName = attribute.EventName?.Trim() ?? string.Empty,
            Description = description ?? string.Empty,
            Message = attribute.Message?.Trim() ?? string.Empty,
            Key = attribute.Key?.Trim() ?? string.Empty,
            OldValue = string.Empty,
            CurrentValue = AuditLogHelper.Serialize(@event),
            Method = context.Request.Method,
            Route = context.Request.Path.ToString(),
            StatusCode = context.Response.StatusCode
        };
    }
}