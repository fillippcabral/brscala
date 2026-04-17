using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Institutions.Events;
using Conecti.Cqrs.Events;

namespace Branef.BRPlantao.Application.Institutions.EventHandlers;

public class InstitutionActivatedDomainEventHandler(IInstitutionRepository institutionRepository) : IEventHandler<InstitutionActivatedDomainEvent>
{
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;

    public async Task HandleAsync(InstitutionActivatedDomainEvent @event)
    {
        @event.Institution.Activate();
        await _institutionRepository.UpdateAsync(@event.Institution);
    }
}