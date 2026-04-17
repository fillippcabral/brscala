using Conecti.Data;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Domain.DoctorAffiliations.Repositories;

public interface IDoctorAffiliationRepository : IRepository<DoctorAffiliation>
{
    Task<DoctorAffiliation> GetByAsync(Expression<Func<DoctorAffiliation, bool>> predicate, List<Expression<Func<DoctorAffiliation, object>>> includes = null);
    Task<DoctorAffiliation?> GetByInstitutionAndDoctorIdAsync(Guid institutionId, string userDoctorId);
}
