#nullable disable
using Branef.BRPlantao.Domain.Logs;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Cqrs.Requests;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Reflection;

namespace Branef.BRPlantao.Infrastructure.AuditLogs;

/// <summary>
/// Observer para registro de acesso a dados sensíveis (leitura).
/// Envolve query handlers marcados com [AuditDataAccess] e registra o acesso
/// na tabela AuditLogs.AuditDataAccess após a execução da query.
/// </summary>
public class AuditDataAccessObserver<TQuery, TResult> : IRequestHandler<TQuery, TResult>
    where TQuery : class, IRequest<TResult>
    where TResult : IRequestResult
{
    private readonly IRequestHandler<TQuery, TResult> _inner;
    private readonly IAuditLogRepository _auditLogRepository;
    private readonly IUserRepository _userRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<AuditDataAccessObserver<TQuery, TResult>> _logger;

    public AuditDataAccessObserver(
        IRequestHandler<TQuery, TResult> inner,
        IAuditLogRepository auditLogRepository,
        IUserRepository userRepository,
        IHttpContextAccessor httpContextAccessor,
        ILogger<AuditDataAccessObserver<TQuery, TResult>> logger)
    {
        _inner = inner;
        _auditLogRepository = auditLogRepository;
        _httpContextAccessor = httpContextAccessor;
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<TResult> HandleAsync(TQuery query)
    {
        var result = await _inner.HandleAsync(query);

        var attribute = GetAuditDataAccessAttribute();
        if (attribute is null)
            return result;

        try
        {
            await LogAccessAsync(query, attribute);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao registrar AuditDataAccess para a query {QueryType}", typeof(TQuery).Name);
        }

        return result;
    }

    private AuditDataAccessAttribute GetAuditDataAccessAttribute()
        => _inner.GetType().GetTypeInfo().GetCustomAttribute<AuditDataAccessAttribute>();

    private async Task LogAccessAsync(TQuery query, AuditDataAccessAttribute attribute)
    {
        var context = _httpContextAccessor.HttpContext;
        if (context is null)
            return;

        var token = KeycloakDecoder.DecodeJwtPayload(_httpContextAccessor);
        var userId = token?.UserId;
        if (userId is null)
            return;

        var user = await _userRepository.GetUserByAutenticatorId(userId);
        if (user is null)
            return;

        var applicationType = AuditLogHelper.ToApplicationType(user.UserType);

        var entityId = ExtractEntityId(query, attribute.EntityIdProperty);

        var origin = context.Request.Headers["X-Origin"].FirstOrDefault()
                     ?? context.Request.Path.ToString();

        var auditDataAccess = new AuditDataAccess(
            userId,
            applicationType,
            attribute.EntityName,
            entityId,
            origin);

        await _auditLogRepository.AddAsync(auditDataAccess);
    }

    private static string ExtractEntityId(TQuery query, string entityIdProperty)
    {
        if (string.IsNullOrWhiteSpace(entityIdProperty)) return null;
        return Convert.ToString(
            typeof(TQuery).GetProperty(entityIdProperty)?.GetValue(query),
            CultureInfo.InvariantCulture);
    }
}
