using Branef.BRPlantao.Domain.DoctorAffiliations;
using Branef.BRPlantao.Domain.DoctorAffiliations.Events;
using Branef.BRPlantao.Domain.DoctorAffiliations.Repositories;
using Conecti.Cqrs.Events;
using Conecti.Data;

namespace Branef.BRPlantao.Application.DoctorAffiliations.EventHandlers;

public class DoctorAffiliationCreatedEventHandler(
    IDoctorAffiliationRepository doctorAffiliationRepository,
    IUnitOfWorkFactory unitOfWorkFactory) : IEventHandler<DoctorAffiliationCreatedEvent>
{
    private readonly IDoctorAffiliationRepository _doctorAffiliationRepository = doctorAffiliationRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(DoctorAffiliationCreatedEvent @event)
    {
        var affiliation = new DoctorAffiliation(@event.InstitutionId, @event.UserDoctorId, @event.InviteId);

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _doctorAffiliationRepository.AddAsync(affiliation);
        unitOfWork.Complete();
        @event.Id = affiliation.Id;
    }
}