using Conecti.Common.Exceptions;

namespace Branef.BRPlantao.Domain.Institutions.Services;

public interface ICreatePrivateInstitutionStrategy : ICreateInstitutionStrategy;

public class CreatePrivateInstitutionStrategy(IEnrichInstitutionAddressFromCnpjService enrichInstitutionAddressFromCnpjService) : ICreatePrivateInstitutionStrategy
{
    public async Task<Institution> Create(CreateInstitutionDTO createInstitutionDTO)
    {
        if (string.IsNullOrEmpty(createInstitutionDTO.CNPJ))
            throw new BusinessException("CreatePrivateInstitutionStrategy", "CNPJ é obrigatório para instituições de gestão privada.");

        var institution = new PrivateInstitution(createInstitutionDTO.Name, createInstitutionDTO.CNPJ);

        await enrichInstitutionAddressFromCnpjService.EnrichAsync(institution, createInstitutionDTO.CNPJ);
        return institution;
    }
}