using Conecti.Data;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Domain.DutyAnnouncements;

public interface IDutyAnnouncementRepository : IRepository<DutyAnnouncement>
{
    Task<DutyAnnouncement> GetByAsync(Expression<Func<DutyAnnouncement, bool>> predicate, List<Expression<Func<DutyAnnouncement, object>>> includes = null);
    Task<IList<DutyAnnouncement>> FindAsyncBy(Expression<Func<DutyAnnouncement, bool>> predicate);
}