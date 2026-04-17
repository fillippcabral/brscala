#nullable disable
using Branef.BRPlantao.Domain.Logs;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Utils;
using Branef.BRPlantao.SharedKernel.Utils.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NHibernate.Event;
using System.Reflection;

namespace Branef.BRPlantao.Infrastructure.AuditLogs;

/// <summary>
/// Listener de eventos do NHibernate que captura automaticamente INSERT, UPDATE e DELETE
/// em entidades marcadas com [SensitiveData], registrando na tabela AuditLogs.AuditLog.
/// O IServiceScopeFactory é inicializado via Initialize() após a construção do container DI.
/// </summary>
public class NHibernateAuditInterceptor :
    IPostInsertEventListener,
    IPostUpdateEventListener,
    IPostDeleteEventListener
{
    private static IServiceScopeFactory _scopeFactory;
    private static IHttpContextAccessor _httpContextAccessor;

    public static void Initialize(IServiceScopeFactory scopeFactory, IHttpContextAccessor httpContextAccessor)
    {
        _scopeFactory = scopeFactory;
        _httpContextAccessor = httpContextAccessor;
    }

    public void OnPostInsert(PostInsertEvent @event)
    {
        if (!IsSensitiveEntity(@event.Entity)) return;
        var entityType = @event.Entity.GetType();
        FireAndForget(() => LogChangeAsync(
            entityType,
            @event.Id?.ToString(),
            EventNameConst.CREATE,
            oldValue: null,
            currentState: @event.State,
            propertyNames: @event.Persister.PropertyNames));
    }

    public void OnPostUpdate(PostUpdateEvent @event)
    {
        if (!IsSensitiveEntity(@event.Entity)) return;
        var entityType = @event.Entity.GetType();
        FireAndForget(() => LogChangeAsync(
            entityType,
            @event.Id?.ToString(),
            EventNameConst.UPDATE,
            oldValue: BuildStateJson(entityType, @event.Persister.PropertyNames, @event.OldState),
            currentState: @event.State,
            propertyNames: @event.Persister.PropertyNames));
    }

    public void OnPostDelete(PostDeleteEvent @event)
    {
        if (!IsSensitiveEntity(@event.Entity)) return;
        var entityType = @event.Entity.GetType();
        FireAndForget(() => LogChangeAsync(
            entityType,
            @event.Id?.ToString(),
            EventNameConst.DELETE,
            oldValue: BuildStateJson(entityType, @event.Persister.PropertyNames, @event.DeletedState),
            currentState: null,
            propertyNames: @event.Persister.PropertyNames));
    }

    private static bool IsSensitiveEntity(object entity)
        => entity?.GetType().IsDefined(typeof(SensitiveDataAttribute), inherit: true) == true;

    private static async Task LogChangeAsync(
        Type entityType,
        string entityId,
        string eventName,
        string oldValue,
        object[] currentState,
        string[] propertyNames)
    {
        if (_scopeFactory is null) return;

        try
        {
            var userId = ResolveUserId();
            if (userId is null) return;

            var entityName = entityType.Name;
            var currentValue = BuildStateJson(entityType, propertyNames, currentState);

            using var scope = _scopeFactory.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IAuditLogRepository>();

            var applicationType = ResolveApplicationType();

            var auditLog = new AuditLog(
                userId,
                applicationType,
                ipAddress: null,
                entityId: entityId,
                parentEntityId: null,
                entityName: entityName,
                eventName: eventName,
                key: entityName,
                oldValue: oldValue ?? string.Empty,
                currentValue: currentValue ?? string.Empty,
                description: $"Alteração automática detectada via interceptor NHibernate em {entityName}.",
                message: string.Empty);

            await repository.AddAsync(auditLog);
        }
        catch (Exception ex)
        {
            using var scope = _scopeFactory?.CreateScope();
            var logger = scope?.ServiceProvider.GetService<ILogger<NHibernateAuditInterceptor>>();
            logger?.LogError(ex, "Erro ao registrar auditoria NHibernate para entidade {Entity}", entityType.Name);
        }
    }

    private static string ResolveUserId()
    {
        try
        {
            if (_httpContextAccessor?.HttpContext is null) return null;
            var token = KeycloakDecoder.DecodeJwtPayload(_httpContextAccessor);
            return token?.UserId;
        }
        catch
        {
            return null;
        }
    }

    private static ApplicationTypeEnum ResolveApplicationType()
    {
        try
        {
            if (_httpContextAccessor?.HttpContext is null) return ApplicationTypeEnum.BackOffice;
            var token = KeycloakDecoder.DecodeJwtPayload(_httpContextAccessor);
            if (Enum.TryParse<ApplicationTypeEnum>(token?.UserApplicationType, ignoreCase: true, out var result))
                return result;
        }
        catch { /* fallback abaixo */ }

        return ApplicationTypeEnum.BackOffice;
    }

    private static string BuildStateJson(Type entityType, string[] propertyNames, object[] state)
    {
        if (propertyNames is null || state is null) return null;

        var dict = new Dictionary<string, object>(propertyNames.Length);
        for (var i = 0; i < propertyNames.Length && i < state.Length; i++)
        {
            var prop = entityType.GetProperty(propertyNames[i], BindingFlags.Public | BindingFlags.Instance);
            var isSensitive = prop?.GetCustomAttribute<SensitiveDataAttribute>() is not null;
            dict[propertyNames[i]] = isSensitive ? MaskedFieldExtensions.MaskedValue : state[i];
        }

        return AuditLogHelper.Serialize(dict);
    }

    private static void FireAndForget(Func<Task> action)
        => Task.Run(action).ContinueWith(
            t => { /* erros já capturados dentro de LogChangeAsync */ },
            TaskContinuationOptions.OnlyOnFaulted);
}
