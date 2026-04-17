namespace Branef.BRPlantao.Domain.Institutions.Services;

public interface ICompanyDataProvider
{
    Task<CompanyAddressData?> GetAddressDataAsync(string cnpj);
}

public class CompanyAddressData
{
    public string? ZipCode { get; set; }
    public string? Street { get; set; }
    public string? Number { get; set; }
    public string? Complement { get; set; }
    public string? City { get; set; }
    public string? StateAcronym { get; set; }
}