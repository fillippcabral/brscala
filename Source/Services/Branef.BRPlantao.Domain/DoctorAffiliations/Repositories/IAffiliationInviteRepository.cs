using Conecti.Data;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Domain.DoctorAffiliations.Repositories;

public interface IAffiliationInviteRepository : IRepository<AffiliationInvite>
{
    Task<AffiliationInvite> GetByAsync(Expression<Func<AffiliationInvite, bool>> predicate, List<Expression<Func<AffiliationInvite, object>>> includes = null);
}