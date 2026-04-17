using Branef.BRPlantao.Domain.DoctorAffiliations;
using Branef.BRPlantao.Domain.DoctorAffiliations.Repositories;
using Branef.BRPlantao.Infrastructure.EventsBus;
using Conecti.Data;
using Microsoft.Extensions.Configuration;
using NHibernate;
using NHibernate.Linq;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Infrastructure.Database.Repositories;

public class DoctorAffiliationNHRepository : EventBusRepository<DoctorAffiliation>, IDoctorAffiliationRepository
{
    public DoctorAffiliationNHRepository(IConfiguration configuration, IUnitOfWorkFactory<ISession> sessionManager, IServiceProvider serviceProvider) : base(configuration, sessionManager, serviceProvider)
    {
    }

    public async Task<DoctorAffiliation> GetByAsync(Expression<Func<DoctorAffiliation, bool>> predicate, List<Expression<Func<DoctorAffiliation, object>>> includes = null)
    {
        using var unitOfWork = UnitOfWorkFactory.Get(false);
        var context = unitOfWork.Context;
        var query = context.Query<DoctorAffiliation>().Where(predicate);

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

    public async Task<DoctorAffiliation?> GetByInstitutionAndDoctorIdAsync(Guid institutionId, string doctorId)
    {
        var unitOfWork = UnitOfWorkFactory.Get(false);
        return await unitOfWork.Context.Query<DoctorAffiliation>()
                                        .Where(da => da.InstitutionId == institutionId && da.UserDoctorId == doctorId)
                                        .FirstOrDefaultAsync();
    }
}