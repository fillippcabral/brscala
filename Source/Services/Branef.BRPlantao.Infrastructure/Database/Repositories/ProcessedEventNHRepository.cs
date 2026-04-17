using Branef.BRPlantao.Domain.ProcessedEvents;
using Branef.BRPlantao.Infrastructure.EventsBus;
using Conecti.Data;
using Microsoft.Extensions.Configuration;
using NHibernate;
using NHibernate.Exceptions;
using NHibernate.Linq;
using System.Data.Common;

namespace Branef.BRPlantao.Infrastructure.Database.Repositories;

public class ProcessedEventNHRepository : EventBusRepository<ProcessedEvent>, IProcessedEventRepository
{
    public ProcessedEventNHRepository(IConfiguration configuration, IUnitOfWorkFactory<ISession> sessionManager, IServiceProvider serviceProvider) : base(configuration, sessionManager, serviceProvider)
    {
    }

    public async Task<bool> TryBeginAsync(string messageId, string source, DateTime nowUtc, TimeSpan? ttl = null)
    {
        using var uow = UnitOfWorkFactory.Get(true);
        var s = uow.Context;

        var entity = new ProcessedEvent(
            messageId, source, nowUtc,
            ttl.HasValue ? nowUtc.Add(ttl.Value) : (DateTime?)null);

        try
        {
            await s.SaveAsync(entity);
            await s.FlushAsync();
            uow.Complete();
            return true;
        }
        catch (GenericADOException ex) when (IsUniqueViolation(ex.InnerException ?? ex))
        {
            return false;
        }
        catch (DbException ex) when (IsUniqueViolation(ex))
        {
            return false;
        }
    }

    public async Task CompleteAsync(string messageId, string source, DateTime processedOn, bool success, string? error = null)
    {
        using var uow = UnitOfWorkFactory.Get(true);
        var s = uow.Context;

        var ev = await s.Query<ProcessedEvent>()
                        .Where(x => x.MessageId == messageId && x.Source == source)
                        .OrderByDescending(x => x.StartedOn)
                        .Take(1)
                        .FirstOrDefaultAsync();

        if (ev == null) return;

        ev.ProcessedOn = processedOn;
        ev.Status = success ? "Succeeded" : "Failed";
        ev.Error = success ? null : error;

        await s.UpdateAsync(ev);
        await s.FlushAsync();
        uow.Complete();
    }



    private static bool IsUniqueViolation(Exception ex)
    {
        var msg = ex.Message?.ToLowerInvariant() ?? string.Empty;
        if (msg.Contains("unique") || msg.Contains("duplicate key"))
            return true;

        var numberProp = ex.GetType().GetProperty("Number");
        if (numberProp?.GetValue(ex) is int n && (n == 2601 || n == 2627))
            return true;

        return false;
    }
}
