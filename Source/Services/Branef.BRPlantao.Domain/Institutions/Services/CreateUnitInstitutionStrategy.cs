using Branef.BRPlantao.Domain.Institutions.Events;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Events;

namespace Branef.BRPlantao.Domain.Institutions.Services;

public interface ICreateUnitInstitutionStrategy : ICreateInstitutionStrategy;

public class CreateUnitInstitutionStrategy(IInstitutionRepository institutionRepository, IEventBus eventBus) : ICreateUnitInstitutionStrategy
{
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;
    private readonly IEventBus _eventBus = eventBus;

    public async Task<Institution> Create(CreateInstitutionDTO createInstitutionDTO)
    {
        Validate(createInstitutionDTO.ParentInstitutionId, createInstitutionDTO.CNPJ);

        var parentInstitution = await _institutionRepository.GetHeadInstitutionByAsync(h => h.Id == createInstitutionDTO.ParentInstitutionId)
            ?? throw new NotFoundException("CreateUnitInstitutionStrategy", "Instituição gestora não encontrada.");

        if (createInstitutionDTO.CNPJ == parentInstitution.CNPJ)
        {
            throw new BusinessException("CreateUnitInstitutionStrategy", "CNPJ da unidade não pode ser igual ao da insituição gestora.");
        }

        var existingUnits = await _institutionRepository.GetUnitsByParentInstitutionIdAsync(createInstitutionDTO.ParentInstitutionId!.Value);

        if (!existingUnits.Any() && !parentInstitution.Active)
        {          
            await _eventBus.PublishAsync(new InstitutionActivatedDomainEvent(parentInstitution));
        }

        return new UnitInstitution(createInstitutionDTO.Name, createInstitutionDTO.CNPJ!, createInstitutionDTO.ParentInstitutionId!.Value);
    }

    private static void Validate(Guid? parentInstitutionId, string? cnpj)
    {
        if (parentInstitutionId is null)
        {
            throw new BusinessException("CreateUnitInstitutionStrategy", "ParentInstitutionId é obrigatório para instituições de gestão unidade.");
        }

        if (string.IsNullOrEmpty(cnpj))
        {
            throw new BusinessException("CreateUnitInstitutionStrategy", "CNPJ é obrigatório para instituições de gestão unidade.");
        }

    }
}
