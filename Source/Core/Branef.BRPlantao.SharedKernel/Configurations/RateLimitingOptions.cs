namespace Branef.BRPlantao.SharedKernel.Configurations;

public record RateLimitingOptions
{
    public int GlobalPermitLimit { get; set; } = 100;
    public int WindowSeconds { get; set; } = 60;
    public int QueueLimit { get; set; } = 10;
    public int AuthPermitLimit { get; set; } = 10;
    public int AuthWindowSeconds { get; set; } = 60;
    public int AuthQueueLimit { get; set; } = 5;
    public int ApiPermitLimit { get; set; } = 50;
}