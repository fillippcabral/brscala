using Branef.BRPlantao.Domain.Localities;
using Branef.BRPlantao.Domain.Localities.Services;
using Conecti.Data;
using Microsoft.Extensions.Configuration;
using NHibernate;
using NHibernate.Linq;

namespace Branef.BRPlantao.Infrastructure.Database.Repositories;

public class LocalityNHRepository(IConfiguration configuration,
                                   IUnitOfWorkFactory<ISession> sessionManager,
                                   IServiceProvider serviceProvider) : EventsBus.EventBusRepository<City>(configuration, sessionManager, serviceProvider), ILocalityRepository
{
    public async Task<int?> GetStateIdByAcronymAsync(string stateAcronym)
    {
        if (string.IsNullOrWhiteSpace(stateAcronym))
            return null;

        using var unitOfWork = UnitOfWorkFactory.Get(false);
        var state = await unitOfWork.Context.Query<State>()
                                            .Where(s => s.Acronym == stateAcronym && s.DeletedOn == null)
                                            .Select(s => (int?)s.Id)
                                            .FirstOrDefaultAsync();
        return state;
    }

    public async Task<int?> GetStateIdByCityNameAsync(string cityName)
    {
        if (string.IsNullOrWhiteSpace(cityName))
            return null;

        using var unitOfWork = UnitOfWorkFactory.Get(false);
        var stateId = await unitOfWork.Context.Query<City>()
                                              .Where(c => c.Name == cityName && c.DeletedOn == null)
                                              .Select(c => (int?)c.StateId)
                                              .FirstOrDefaultAsync();
        return stateId;
    }

    public async Task<int?> GetCityIdByNameAsync(int stateId, string cityName)
    {
        if (string.IsNullOrWhiteSpace(cityName))
            return null;

        using var unitOfWork = UnitOfWorkFactory.Get(false);
        var city = await unitOfWork.Context.Query<City>()
                                           .Where(c => c.StateId == stateId && c.Name == cityName && c.DeletedOn == null)
                                           .Select(c => (int?)c.Id)
                                           .FirstOrDefaultAsync();
        return city;
    }
}
