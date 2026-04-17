using Conecti.Cqrs.Events;

namespace Branef.BRPlantao.Domain.DutyDefinitions.Events;

public record DutyDefinitionCreatedEvent(Guid Id, Guid SectorId) : IDomainEvent;
