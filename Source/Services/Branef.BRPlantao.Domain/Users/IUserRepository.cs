using Branef.BRPlantao.Domain.Users.Enums;
using Conecti.Data;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Domain.Users;

public interface IUserRepository : IRepository<User>
{
    Task<T> GetAsyncBy<T>(Expression<Func<T, bool>> predicate, List<Expression<Func<T, object>>> includes = null);
    Task<UserInstitution> GetUserInstitutionById(string id);
    Task<UserBackoffice> GetUserBackofficeById(string id);
    Task<UserDoctor> GetUserDoctorById(string id);
    Task<User> GetUserByEmail(string email);
    Task<User> GetUserByCPFAsync(string cpf);
    Task<User> GetUserByAutenticatorId(string autenticatorId);
}