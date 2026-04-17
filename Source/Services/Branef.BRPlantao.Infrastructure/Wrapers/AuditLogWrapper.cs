using Branef.BRPlantao.Domain.Logs;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Infrastructure.AuditLogs;
using Branef.BRPlantao.SharedKernel.Attributes;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Events;
using Conecti.Cqrs.Requests;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Branef.BRPlantao.Infrastructure.Wrapers;

public static class AuditLogWrapper
{
    /// <summary>
    /// Envolve um handler com o AuditLogObserver se o comando tiver o atributo AuditLog
    /// </summary>
    public static ICommandHandler<TCommand> WrapWithAuditLog<TCommand>(
        ICommandHandler<TCommand> handler,
        IServiceProvider serviceProvider)
        where TCommand : class, ICommand
    {
        var commandType = typeof(TCommand);
        var hasAuditAttribute = commandType.GetCustomAttribute<AuditLogAttribute>() != null;

        if (!hasAuditAttribute)
            return handler;

        var userRepository = serviceProvider.GetRequiredService<IUserRepository>();
        var auditLogRepository = serviceProvider.GetRequiredService<IAuditLogRepository>();
        var httpContextAccessor = serviceProvider.GetRequiredService<IHttpContextAccessor>();
        var logger = serviceProvider.GetRequiredService<ILogger<AuditLogCommandObserver<TCommand>>>();

        return new AuditLogCommandObserver<TCommand>(handler, auditLogRepository, userRepository, httpContextAccessor, logger);
    }

    /// <summary>
    /// Envolve um event handler com o AuditLogEventObserver se o handler tiver o atributo AuditLog
    /// </summary>
    public static IEventHandler<TEvent> WrapEventWithAuditLog<TEvent>(
        IEventHandler<TEvent> handler,
        IServiceProvider serviceProvider)
        where TEvent : class, IDomainEvent
    {
        var handlerType = handler.GetType();
        var hasAuditAttribute = handlerType.GetCustomAttribute<AuditLogAttribute>() != null;

        if (!hasAuditAttribute)
            return handler;

        var userRepository = serviceProvider.GetRequiredService<IUserRepository>();
        var auditLogRepository = serviceProvider.GetRequiredService<IAuditLogRepository>();
        var httpContextAccessor = serviceProvider.GetRequiredService<IHttpContextAccessor>();
        var logger = serviceProvider.GetRequiredService<ILogger<AuditLogEventObserver<TEvent>>>();

        return new AuditLogEventObserver<TEvent>(handler, auditLogRepository, userRepository, httpContextAccessor, logger);
    }

    /// <summary>
    /// Envolve um query handler com o AuditDataAccessObserver se o handler tiver o atributo [AuditDataAccess]
    /// </summary>
    public static IRequestHandler<TQuery, TResult> WrapWithAuditDataAccess<TQuery, TResult>(
        IRequestHandler<TQuery, TResult> handler,
        IServiceProvider serviceProvider)
        where TQuery : class, IRequest<TResult>
        where TResult : IRequestResult
    {
        var handlerType = handler.GetType();
        var hasAuditAttribute = handlerType.GetCustomAttribute<AuditDataAccessAttribute>() != null;

        if (!hasAuditAttribute)
            return handler;

        var userRepository = serviceProvider.GetRequiredService<IUserRepository>();
        var auditLogRepository = serviceProvider.GetRequiredService<IAuditLogRepository>();
        var httpContextAccessor = serviceProvider.GetRequiredService<IHttpContextAccessor>();
        var logger = serviceProvider.GetRequiredService<ILogger<AuditDataAccessObserver<TQuery, TResult>>>();

        return new AuditDataAccessObserver<TQuery, TResult>(handler, auditLogRepository, userRepository, httpContextAccessor, logger);
    }
}
