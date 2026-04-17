using Branef.BRPlantao.Integration.Abstractions;
using Branef.BRPlantao.Integration.Extensions;
using Branef.BRPlantao.Integration.Juceb.Dtos;
using Branef.BRPlantao.SharedKernel.Configurations;
using Flurl.Http;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Branef.BRPlantao.Integration.Juceb.Services;

public interface IGetEmpresaByCnpjJucebService
{
    Task<EmpresaJucebDTO?> GetEmpresaByCnpj(string cnpj);
}

public class GetEmpresaByCnpjJucebService(IOptions<JucebSettings> options) : AbstractVirtualClient(options.Value.Url), IGetEmpresaByCnpjJucebService
{
    private readonly JucebSettings _settings = options.Value;

    private string _accessToken = string.Empty;
    private DateTime? _accessTokenExpiration;

    private async Task Authenticate()
    {
        var tokenExpirado = _accessTokenExpiration.HasValue && _accessTokenExpiration.Value <= DateTime.Now;

        if (string.IsNullOrEmpty(_accessToken) || tokenExpirado)
        {
            try
            {
                var result = await PostAsync<AuthJucebResponse>("api/v1/autenticacoes/autenticar", _settings.SecretKey);
                _accessToken = result.AccessToken;
                _accessTokenExpiration = DateTime.Now.AddSeconds(result.ExpiresIn - 30);
            }
            catch (Exception ex)
            {
                var exception = FlurlHttpExceptionExtension.MapException(ex, "Authenticate");
                throw exception;
            }
        }

        _client.WithOAuthBearerToken(_accessToken);
    }

    public async Task<EmpresaJucebDTO?> GetEmpresaByCnpj(string cnpj)
    {
        try
        {
            await Authenticate();
            var result = await GetAsync<EmpresaJucebDTO>($"api/v1/empresas-serpro/cnpj/{cnpj}");
            return result;
        }
        catch (Exception ex)
        {
            var exception = FlurlHttpExceptionExtension.MapException(ex, "GetEmpresaByCnpj");
            throw exception;
        }
    }
}

public record AuthJucebResponse
{
    [JsonProperty("accessToken")]
    public string AccessToken { get; set; } = string.Empty;

    [JsonProperty("expiresIn")]
    public int ExpiresIn { get; set; }

    [JsonProperty("tokenType")]
    public string TokenType { get; set; } = string.Empty;
}