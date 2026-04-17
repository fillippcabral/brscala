namespace Branef.BRPlantao.SharedKernel.Configurations;

public record EmailSettings
{
    public string CompanyName { get; set; } = string.Empty;
    public string CompanyAddress { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
    public string From { get; set; } = string.Empty;
    public string SupportEmail { get; set; } = string.Empty;
}