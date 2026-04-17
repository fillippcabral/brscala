namespace Branef.BRPlantao.Domain.Localities.Services;

public interface ISearchLocalityService
{
    Task<int?> GetStateIdByAcronymAsync(string stateAcronym);
    Task<int?> GetStateIdByCityNameAsync(string cityName);
    Task<int?> GetCityIdByNameAsync(int stateId, string cityName);
}

public class SearchLocalityService(ILocalityRepository localityRepository) : ISearchLocalityService
{
    public Task<int?> GetStateIdByAcronymAsync(string stateAcronym)
        => localityRepository.GetStateIdByAcronymAsync(stateAcronym);

    public Task<int?> GetStateIdByCityNameAsync(string cityName)
        => localityRepository.GetStateIdByCityNameAsync(cityName);

    public Task<int?> GetCityIdByNameAsync(int stateId, string cityName)
        => localityRepository.GetCityIdByNameAsync(stateId, cityName);
}
