namespace Branef.BRPlantao.SharedKernel.Configurations;

public record AppSettings
{
    public string ApiUrl { get; set; }
    public AppSettingsApplications AppSettingsApplications { get; set; }
}

public record AppSettingsApplications
{
    public string BackofficeUrl { get; set; }
    public string InstitutionUrl { get; set; }
    public string DoctorUrl { get; set; }
}