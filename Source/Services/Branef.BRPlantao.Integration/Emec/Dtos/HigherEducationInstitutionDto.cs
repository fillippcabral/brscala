using Newtonsoft.Json;

namespace Branef.BRPlantao.Integration.Emec.Dtos;

public record HigherEducationInstitutionDto
{
    [JsonProperty("NOME_DA_IES")]
    public string Name { get; set; } = string.Empty;
}
