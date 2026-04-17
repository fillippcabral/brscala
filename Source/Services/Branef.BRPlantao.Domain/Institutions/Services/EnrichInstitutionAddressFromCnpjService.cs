using Branef.BRPlantao.Domain.Localities.Services;

namespace Branef.BRPlantao.Domain.Institutions.Services;

public interface IEnrichInstitutionAddressFromCnpjService
{
    Task EnrichAsync(Institution institution, string cnpj);
}

public class EnrichInstitutionAddressFromCnpjService(
    ICompanyDataProvider companyDataProvider,
    ISearchLocalityService searchLocalityService) : IEnrichInstitutionAddressFromCnpjService
{
    public async Task EnrichAsync(Institution institution, string cnpj)
    {
        try
        {
            var address = await companyDataProvider.GetAddressDataAsync(cnpj);
            if (address is null)
                return;

            int? stateId = null;
            if (!string.IsNullOrWhiteSpace(address.StateAcronym))
            {
                stateId = await searchLocalityService.GetStateIdByAcronymAsync(address.StateAcronym);
            }
            else if (!string.IsNullOrWhiteSpace(address.City))
            {
                stateId = await searchLocalityService.GetStateIdByCityNameAsync(address.City);
            }

            int? cityId = null;
            if (stateId.HasValue && !string.IsNullOrWhiteSpace(address.City))
            {
                cityId = await searchLocalityService.GetCityIdByNameAsync(stateId.Value, address.City);
            }

            _ = int.TryParse(address.Number, out var number);

            institution.UpdateAddress(
                stateId,
                cityId,
                address.ZipCode,
                address.Street,
                neighborhood: null,
                number > 0 ? number : null,
                address.Complement);
        }
        catch
        {
            // Integração falhou — segue sem dados de endereço
        }
    }
}