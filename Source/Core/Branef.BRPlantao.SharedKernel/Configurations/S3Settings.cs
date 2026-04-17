namespace Branef.BRPlantao.SharedKernel.Configurations;

public record S3Settings
{
    public string AccessKey { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string RootBucket { get; set; } = string.Empty;
    public string Domain { get; set; } = string.Empty;
    public string ACL { get; set; } = string.Empty;
}
