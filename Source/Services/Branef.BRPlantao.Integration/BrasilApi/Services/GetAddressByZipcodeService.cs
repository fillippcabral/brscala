using Branef.BRPlantao.Integration.Abstractions;
using Branef.BRPlantao.Integration.BrasilApi.Dtos;
using Branef.BRPlantao.Integration.Extensions;
using Branef.BRPlantao.SharedKernel.Configurations;
using Microsoft.Extensions.Options;

namespace Branef.BRPlantao.Integration.BrasilApi.Services;

public interface IGetAddressByZipcodeService
{
    Task<AddressByZipcodeDTO?> GetAddress(string zipcode);
}

public class GetAddressByZipcodeService(IOptions<BrasilApiSettings> options) : AbstractVirtualClient(options.Value.Url), IGetAddressByZipcodeService
{
    private readonly BrasilApiSettings _brasilApiSettings = options.Value;

    public async Task<AddressByZipcodeDTO?> GetAddress(string zipcode)
    {
        try
        {
            var result = await GetAsync<AddressByZipcodeDTO>($"cep/v1/{zipcode}");
            return result;
        }
        catch (Exception ex)
        {
            var exception = FlurlHttpExceptionExtension.MapException(ex, "Authenticate");
            throw exception;
        }
    }
}