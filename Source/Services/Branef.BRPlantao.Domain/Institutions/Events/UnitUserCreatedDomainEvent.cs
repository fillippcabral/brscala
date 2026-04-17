using Conecti.Cqrs.Events;

namespace Branef.BRPlantao.Domain.Institutions.Events;

public record UnitUserCreatedDomainEvent(string UserId, Guid InstitutionId, IEnumerable<Guid>? UnitIds) : IDomainEvent;