using Newtonsoft.Json;

namespace Branef.BRPlantao.Integration.Juceb.Dtos;

public class EmpresaJucebDTO
{
    [JsonProperty("cnpj")]
    public string Cnpj { get; set; } = string.Empty;

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("isMEI")]
    public bool IsMEI { get; set; }

    [JsonProperty("meiStartDate")]
    public DateTime? MeiStartDate { get; set; }

    [JsonProperty("meiEndDate")]
    public DateTime? MeiEndDate { get; set; }

    [JsonProperty("fantasyName")]
    public string FantasyName { get; set; } = string.Empty;

    [JsonProperty("email")]
    public string Email { get; set; } = string.Empty;

    [JsonProperty("phone")]
    public string Phone { get; set; } = string.Empty;

    [JsonProperty("legalNatureCode")]
    public string LegalNatureCode { get; set; } = string.Empty;

    [JsonProperty("legalNatureDescription")]
    public string LegalNatureDescription { get; set; } = string.Empty;

    [JsonProperty("origin")]
    public string Origin { get; set; } = string.Empty;

    [JsonProperty("addressInfo")]
    public AddressInfoJucebDTO? AddressInfo { get; set; }

    [JsonProperty("cnaes")]
    public List<CnaeJucebDTO> Cnaes { get; set; } = [];

    [JsonProperty("socios")]
    public List<SocioJucebDTO> Socios { get; set; } = [];
}

public class AddressInfoJucebDTO
{
    [JsonProperty("zipCode")]
    public string ZipCode { get; set; } = string.Empty;

    [JsonProperty("address")]
    public string Address { get; set; } = string.Empty;

    [JsonProperty("number")]
    public string Number { get; set; } = string.Empty;

    [JsonProperty("complement")]
    public string Complement { get; set; } = string.Empty;

    [JsonProperty("referencePoint")]
    public string ReferencePoint { get; set; } = string.Empty;

    [JsonProperty("city")]
    public string City { get; set; } = string.Empty;

    [JsonProperty("uf")]
    public string Uf { get; set; } = string.Empty;
}

public class CnaeJucebDTO
{
    [JsonProperty("code")]
    public string Code { get; set; } = string.Empty;

    [JsonProperty("description")]
    public string Description { get; set; } = string.Empty;

    [JsonProperty("startDate")]
    public DateTime? StartDate { get; set; }
}

public class SocioJucebDTO
{
    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("cpf")]
    public string Cpf { get; set; } = string.Empty;

    [JsonProperty("email")]
    public string Email { get; set; } = string.Empty;

    [JsonProperty("rg")]
    public string Rg { get; set; } = string.Empty;

    [JsonProperty("phone")]
    public string Phone { get; set; } = string.Empty;

    [JsonProperty("qualificacao")]
    public string Qualificacao { get; set; } = string.Empty;
}