using Branef.BRPlantao.Domain.Institutions.Services;
using Branef.BRPlantao.Integration.Juceb.Services;

namespace Branef.BRPlantao.Application.Institutions.Services;

public class JucebCompanyDataProvider(IGetEmpresaByCnpjJucebService getEmpresaByCnpjJucebService) : ICompanyDataProvider
{
    public async Task<CompanyAddressData?> GetAddressDataAsync(string cnpj)
    {
        var empresa = await getEmpresaByCnpjJucebService.GetEmpresaByCnpj(cnpj);
        var addressInfo = empresa?.AddressInfo;
        if (addressInfo is null)
            return null;

        return new CompanyAddressData
        {
            ZipCode = addressInfo.ZipCode,
            Street = addressInfo.Address,
            Number = addressInfo.Number,
            Complement = addressInfo.Complement,
            City = addressInfo.City,
            StateAcronym = addressInfo.Uf,
        };
    }
}
