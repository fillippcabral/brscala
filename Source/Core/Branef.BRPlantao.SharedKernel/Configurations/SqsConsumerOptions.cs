namespace Branef.BRPlantao.SharedKernel.Configurations;

public class SqsConsumerOptions
{
    public int InitialBackoffSeconds { get; set; } = 5;  
    public int MaxBackoffSeconds { get; set; } = 900;     
    public int MaxTransientAttempts { get; set; } = 5;    
    public bool ImmediateDlqOnPermanentErrors { get; set; } = true;
}
