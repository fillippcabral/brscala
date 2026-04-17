using Branef.BRPlantao.Integration.Abstractions;
using Branef.BRPlantao.Integration.Emec.Dtos;
using Branef.BRPlantao.Integration.Extensions;
using Branef.BRPlantao.SharedKernel.Configurations;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Branef.BRPlantao.Integration.Emec.Services;

public interface IGetHigherEducationDataService
{
    Task<IEnumerable<HigherEducationInstitutionDto>> GetActiveHigherEducationInstitutionsAsync();
}

public class GetHigherEducationDataService(
    IOptions<EmecSettings> options) : AbstractVirtualClient(options.Value.Url),
    IGetHigherEducationDataService
{
    private record ODataWrapper<T>
    {
        [JsonProperty("value")]
        public IEnumerable<T> Value { get; set; } = [];
    }

    public async Task<IEnumerable<HigherEducationInstitutionDto>> GetActiveHigherEducationInstitutionsAsync()
    {
        try
        {
            var query = new Dictionary<string, string>
            {
                { "$format", "json" },
                { "$filter", "SITUACAO_IES eq 'Ativa' and NOME_DA_IES ne null" },
                { "$select", "NOME_DA_IES" }
            };

            var result = await GetAsync<ODataWrapper<HigherEducationInstitutionDto>>
                ("PDA_Lista_Instituicoes_Ensino_Superior_do_Brasil_EMEC", query);

            return result.Value;
        }

        catch (Exception ex)
        {
            var exception = FlurlHttpExceptionExtension.MapException(ex, "GetActiveHigherEducationInstitutionNames");
            throw exception;
        }
    }
}
