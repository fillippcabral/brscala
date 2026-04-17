using Conecti.Data;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Domain.Institutions;

public interface IInstitutionRepository : IRepository<Institution>
{
    Task<IEnumerable<Member>> GetMembersByIdAsync(Guid id);
    Task<IEnumerable<Member>> GetMembersByParentInstitutionIdAsync(Guid parentInstitutionId, string userInstitutionId);
    Task UpdateMemberAsync(Member member);
    Task<IEnumerable<UnitInstitution>> GetUnitsByParentInstitutionIdAsync(Guid parentInstitutionId);
    Task<IEnumerable<Institution>> GetInstitutionsByMemberIdAsync(string memberId); 
    Task<Institution> GetByAsync(Expression<Func<Institution, bool>> predicate, List<Expression<Func<Institution, object>>> includes = null);
    Task<HeadInstitution> GetHeadInstitutionByAsync(Expression<Func<HeadInstitution, bool>> predicate, List<Expression<Func<HeadInstitution, object>>> includes = null);
    Task<PrivateInstitution> GetPrivateInstitutionByAsync(Expression<Func<PrivateInstitution, bool>> predicate, List<Expression<Func<PrivateInstitution, object>>> includes = null);
    Task<UnitInstitution> GetUnitInstitutionByAsync(Expression<Func<UnitInstitution, bool>> predicate, List<Expression<Func<UnitInstitution, object>>> includes = null);
    Task<T> GetEntityAsync<T>(Expression<Func<T, bool>> predicate) where T : class;
}