using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.ProcessedEvents;

public class ProcessedEvent : AggregateRoot<Guid>
{
    public ProcessedEvent() { }
    public ProcessedEvent(string messageId, string source, DateTime startedOn, DateTime? expiresOn = null)
    {
        Id = Guid.NewGuid();
        MessageId = messageId;
        Source = source;
        StartedOn = startedOn;
        ExpiresOn = expiresOn;
    }
    public virtual Guid Id { get; protected set; }
    public virtual string MessageId { get; protected set; } = string.Empty;   
    public virtual string Source { get; protected set; } = string.Empty;    
    public virtual DateTime StartedOn { get; set; }
    public virtual DateTime? ProcessedOn { get; set; }
    public virtual string Status { get; set; } = "Started";             
    public virtual string? Error { get; set; }
    public virtual DateTime? ExpiresOn { get; set; }
}
