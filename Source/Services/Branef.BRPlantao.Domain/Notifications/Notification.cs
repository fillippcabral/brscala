using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.Notifications;

public class Notification : AggregateRoot<Guid>
{
    public Notification()
    {
        CreatedOn = UpdatedOn = DateTime.UtcNow;
    }

    public Notification(Guid recipientId, int templateId, string title, string message) : this()
    {
        Id = Guid.NewGuid();
        TemplateId = templateId;
        RecipientId = recipientId;
    }

    public Guid RecipientId { get; protected set; }
    public int TemplateId { get; protected set; }
    public string Title { get; protected set; } = string.Empty;
    public string Message { get; protected set; } = string.Empty;
    public DateTime CreatedOn { get; protected set; }
    public DateTime UpdatedOn { get; protected set; }
    public DateTime? DeletedOn { get; protected set; }
}