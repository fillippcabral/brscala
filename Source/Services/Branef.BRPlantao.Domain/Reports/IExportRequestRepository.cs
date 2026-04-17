using Conecti.Data;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Domain.Reports;

public interface IExportRequestRepository : IRepository<ExportRequest>
{
    Task<ExportRequest> GetByAsync(Expression<Func<ExportRequest, bool>> predicate);
    Task<IList<ExportRequest>> ListByAsync(Expression<Func<ExportRequest, bool>> predicate);
}
