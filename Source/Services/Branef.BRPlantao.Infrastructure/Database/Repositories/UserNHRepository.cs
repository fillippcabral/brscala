using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.Infrastructure.EventsBus;
using Branef.BRPlantao.SharedKernel.Enums;
using Conecti.Data;
using Microsoft.Extensions.Configuration;
using NHibernate;
using NHibernate.Linq;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Infrastructure.Database.Repositories;

public class UserNHRepository(
    IConfiguration configuration,
    IUnitOfWorkFactory<ISession> unitOfWorkFactory, 
    IServiceProvider serviceProvider) : EventBusRepository<User>(configuration, unitOfWorkFactory, serviceProvider), IUserRepository
{
    public async Task<UserInstitution> GetUserInstitutionById(string id)
    {
        using var unitOfWork = UnitOfWorkFactory.Get(false);
        var context = unitOfWork.Context;
        return await context.Query<UserInstitution>()
            .Where(b => b.Id == id)
            .Where(b => b.DeletedOn == null)
            .FirstOrDefaultAsync();
    }

    public async Task<UserBackoffice> GetUserBackofficeById(string id)
    {
        using var unitOfWork = UnitOfWorkFactory.Get(false);
        var context = unitOfWork.Context;
        return await context.Query<UserBackoffice>()
            .Where(b => b.Id == id)
            .Where(b => b.DeletedOn == null).FirstOrDefaultAsync();
    }

    public async Task<UserDoctor> GetUserDoctorById(string id)
    {
        using var unitOfWork = UnitOfWorkFactory.Get(false);
        var context = unitOfWork.Context;
        return await context.Query<UserDoctor>()
            .Where(b => b.Id == id)
            .Where(b => b.DeletedOn == null).FirstOrDefaultAsync();
    }

    public async Task<User> GetUserByEmail(string email)
    {
        using var unitOfWork = UnitOfWorkFactory.Get(false);
        var context = unitOfWork.Context;
        return await context.Query<User>()
            .Where(b => b.Email == email)
            .Where(b => b.DeletedOn == null).FirstOrDefaultAsync();
    }

    public async Task<User> GetUserByCPFAsync(string cpf)
    {
        using var unitOfWork = UnitOfWorkFactory.Get(false);
        var context = unitOfWork.Context;
        return await context.Query<User>()
            .Where(b => b.CPF == cpf)
            .Where(b => b.DeletedOn == null).FirstOrDefaultAsync();
    }

    public async Task<User> GetUserByAutenticatorId(string autenticatorId)
    {
        using var unitOfWork = UnitOfWorkFactory.Get(false);
        var context = unitOfWork.Context;
        return await context.Query<User>()
            .Where(b => b.AutenticatorId == autenticatorId)
            .Where(b => b.DeletedOn == null).FirstOrDefaultAsync();
    }

    public async Task<T> GetAsyncBy<T>(Expression<Func<T, bool>> predicate, List<Expression<Func<T, object>>> includes = null)
    {
        using var unitOfWork = UnitOfWorkFactory.Get(false);
        var context = unitOfWork.Context;
        var query = context.Query<T>().Where(predicate);

        if (includes != null)
        {
            foreach (var include in includes)
            {
                query = query.Fetch(include);
            }
        }

        var results = await query.ToListAsync();
        return results.FirstOrDefault();
    }
}