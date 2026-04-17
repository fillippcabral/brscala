namespace Branef.BRPlantao.Domain.Localities.Services;

public interface ILocalityRepository
{
    Task<int?> GetStateIdByAcronymAsync(string stateAcronym);
    Task<int?> GetStateIdByCityNameAsync(string cityName);
    Task<int?> GetCityIdByNameAsync(int stateId, string cityName);
}
