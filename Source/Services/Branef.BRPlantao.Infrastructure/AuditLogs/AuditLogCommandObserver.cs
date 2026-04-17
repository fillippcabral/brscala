#nullable disable
using Branef.BRPlantao.Domain.Logs;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Cqrs.Commands;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Reflection;

namespace Branef.BRPlantao.Infrastructure.AuditLogs;

/// <summary>
/// Observer para registro de auditoria.
/// Este observer envolve os command handlers e registra os logs de auditoria após a execução.
/// </summary>
public class AuditLogCommandObserver<TCommand> : ICommandHandler<TCommand>
    where TCommand : class, ICommand
{
    private readonly ICommandHandler<TCommand> _inner;
    private readonly IAuditLogRepository _auditLogRepository;
    private readonly IUserRepository _userRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<AuditLogCommandObserver<TCommand>> _logger;

    public AuditLogCommandObserver(
        ICommandHandler<TCommand> inner,
        IAuditLogRepository auditLogRepository,
        IUserRepository userRepository,
        IHttpContextAccessor httpContextAccessor,
        ILogger<AuditLogCommandObserver<TCommand>> logger)
    {
        _inner = inner;
        _auditLogRepository = auditLogRepository;
        _httpContextAccessor = httpContextAccessor;
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task HandleAsync(TCommand command)
    {
        await _inner.HandleAsync(command);

        var auditLogAttribute = GetAuditLogAttribute(command);
        if (auditLogAttribute is null)
            return;

        try
        {
            await LogAuditAsync(command, auditLogAttribute);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error writing audit log for command {CommandType}", typeof(TCommand).Name);
            var auditLog = new AuditLog($"Erro ao salvar log de auditoria para o comando {typeof(TCommand).Name}");
            await _auditLogRepository.AddAsync(auditLog);
        }
    }

    private static AuditLogAttribute GetAuditLogAttribute(TCommand command)
        => command.GetType().GetTypeInfo().GetCustomAttribute<AuditLogAttribute>();

    private async Task LogAuditAsync(TCommand command, AuditLogAttribute attribute)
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
        var auditData = ExtractAuditData(command, attribute, context, userId, applicationType);

        await AuditLogHelper.SaveAuditLogsAsync(auditData, _auditLogRepository);
    }

    private static AuditLogDTO ExtractAuditData(
        TCommand command,
        AuditLogAttribute attribute,
        HttpContext context,
        string userId,
        ApplicationTypeEnum applicationType)
    {
        var commandType = command.GetType();
        var oldValue = GetOldValue(command, attribute);

        return new AuditLogDTO
        {
            UserId = userId,
            ApplicationType = applicationType,
            IpAddress = context.Connection?.RemoteIpAddress?.ToString() ?? string.Empty,
            EntityId = AuditLogHelper.GetPropertyValue(commandType, command, "Id"),
            ParentEntityId = AuditLogHelper.GetPropertyValue(commandType, command, "ParentId"),
            EntityName = attribute.EntityName?.Trim() ?? string.Empty,
            EventName = attribute.EventName?.Trim() ?? string.Empty,
            Description = attribute.Description ?? string.Empty,
            Message = attribute.Message?.Trim() ?? string.Empty,
            Key = attribute.Key?.Trim() ?? string.Empty,
            OldValue = oldValue,
            CurrentValue = AuditLogHelper.Serialize(command),
            Method = context.Request.Method,
            Route = context.Request.Path.ToString(),
            StatusCode = context.Response.StatusCode
        };
    }

    private static string GetOldValue(TCommand command, AuditLogAttribute attribute)
    {
        if (attribute.EventName?.Trim() == EventNameConst.UPDATE &&
            command is IAuditableCommand auditableCommand &&
            !string.IsNullOrWhiteSpace(auditableCommand.OldEntityJson))
        {
            return auditableCommand.OldEntityJson;
        }

        return string.Empty;
    }

}