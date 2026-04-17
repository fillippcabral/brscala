using Conecti.Cqrs.Events;

namespace Branef.BRPlantao.Domain.Reports.Events;

public record ExportRequestCreatedEvent(Guid ExportRequestId) : IDomainEvent;
