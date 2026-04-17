namespace Branef.BRPlantao.SharedKernel.Configurations;

public  record SESSettings
{
    public string AccessKey { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;

}
