using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Infrastructure.EventsBus;
using Conecti.Data;
using Microsoft.Extensions.Configuration;
using NHibernate;
using NHibernate.Linq;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Infrastructure.Database.Repositories;

public class InstitutionNHRepository(
    IConfiguration configuration,
    IUnitOfWorkFactory<ISession> sessionManager,
    IServiceProvider serviceProvider) : EventBusRepository<Institution>(configuration, sessionManager, serviceProvider), IInstitutionRepository
{
    public async Task<Institution> GetByAsync(Expression<Func<Institution, bool>> predicate, List<Expression<Func<Institution, object>>> includes = null)
    {
        using var unitOfWork = UnitOfWorkFactory.Get(false);
        var context = unitOfWork.Context;
        var query = context.Query<Institution>().Where(predicate);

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

    public async Task<IEnumerable<Member>> GetMembersByIdAsync(Guid id)
    {
        using var unitOfWork = UnitOfWorkFactory.Get(false);
        var context = unitOfWork.Context;
        return await context.Query<Member>()
            .Where(b => b.DeletedOn == null && b.InstitutionId == id && b.Active).ToListAsync();
    }

    public async Task<IEnumerable<Member>> GetMembersByParentInstitutionIdAsync(Guid parentInstitutionId, string userInstitutionId)
    {
        using var unitOfWork = UnitOfWorkFactory.Get(false);
        var context = unitOfWork.Context;
        return await context.Query<Member>()
            .Where(m => m.DeletedOn == null && m.ParentInstitutionId == parentInstitutionId && m.UserInstitutionId == userInstitutionId)
            .ToListAsync();
    }

    public async Task UpdateMemberAsync(Member member)
    {
        await UpdateAsync(member);
    }

    public async Task<IEnumerable<UnitInstitution>> GetUnitsByParentInstitutionIdAsync(Guid parentInstitutionId)
    {
        using var unitOfWork = UnitOfWorkFactory.Get(false);
        var context = unitOfWork.Context;
        return await context.Query<UnitInstitution>()
            .Where(b => b.DeletedOn == null && b.ParentInstitutionId == parentInstitutionId).ToListAsync();
    }

    public async Task<HeadInstitution> GetHeadInstitutionByAsync(Expression<Func<HeadInstitution, bool>> predicate, List<Expression<Func<HeadInstitution, object>>> includes = null)
    {
        using var unitOfWork = UnitOfWorkFactory.Get(false);
        var context = unitOfWork.Context;
        var query = context.Query<HeadInstitution>().Where(predicate);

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

    public async Task<PrivateInstitution> GetPrivateInstitutionByAsync(Expression<Func<PrivateInstitution, bool>> predicate, List<Expression<Func<PrivateInstitution, object>>> includes = null)
    {
        using var unitOfWork = UnitOfWorkFactory.Get(false);
        var context = unitOfWork.Context;
        var query = context.Query<PrivateInstitution>().Where(predicate);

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

    public async Task<UnitInstitution> GetUnitInstitutionByAsync(Expression<Func<UnitInstitution, bool>> predicate, List<Expression<Func<UnitInstitution, object>>> includes = null)
    {
        using var unitOfWork = UnitOfWorkFactory.Get(false);
        var context = unitOfWork.Context;
        var query = context.Query<UnitInstitution>().Where(predicate);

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

    public async Task<T> GetEntityAsync<T>(Expression<Func<T, bool>> predicate) where T : class
    {
        var unitOfWork = UnitOfWorkFactory.Get(false);
        return await unitOfWork.Context.Query<T>()
                                        .Where(predicate)
                                        .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Institution>> GetInstitutionsByMemberIdAsync(string memberId)
    {
        using var unitOfWork = UnitOfWorkFactory.Get(false);
        var context = unitOfWork.Context;

        return await context.Query<Institution>()
            .Where(b => b.DeletedOn == null && b.Members.Any(m => m.UserInstitutionId == memberId))
            .FetchMany(b => b.Members)
            .ToListAsync();
    }
}