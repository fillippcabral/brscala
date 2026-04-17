using Newtonsoft.Json;

namespace Branef.BRPlantao.Integration.BrasilApi.Dtos;

public class AddressByZipcodeDTO
{
    [JsonProperty("cep")]
    public string Zipcode { get; set; } = string.Empty;

    [JsonProperty("state")]
    public string State { get; set; } = string.Empty;

    [JsonProperty("city")]
    public string City { get; set; } = string.Empty;

    [JsonProperty("neighborhood")]
    public string Neighborhood { get; set; } = string.Empty;

    [JsonProperty("street")]
    public string Street { get; set; } = string.Empty;
}