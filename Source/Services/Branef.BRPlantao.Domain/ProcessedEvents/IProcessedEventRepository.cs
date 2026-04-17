using Conecti.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Branef.BRPlantao.Domain.ProcessedEvents
{
    public interface IProcessedEventRepository : IRepository<ProcessedEvent>
    {
        Task<bool> TryBeginAsync(string messageId, string source, DateTime nowUtc, TimeSpan? ttl = null);
        Task CompleteAsync(string messageId, string source, DateTime processedOnUtc, bool success, string? error = null);
    }
}
