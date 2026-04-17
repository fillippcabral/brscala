using Conecti.Common.Exceptions;

namespace Branef.BRPlantao.Domain.Institutions.Services;

public interface ICreateHeadInstitutionStrategy : ICreateInstitutionStrategy;

public class CreateHeadInstitutionStrategy(IEnrichInstitutionAddressFromCnpjService enrichInstitutionAddressFromCnpjService) : ICreateHeadInstitutionStrategy
{
    public async Task<Institution> Create(CreateInstitutionDTO createInstitutionDTO)
    {
        if (string.IsNullOrEmpty(createInstitutionDTO.CNPJ))
            throw new BusinessException("CreateHeadInstitutionStrategy", "CNPJ é obrigatório para instituições de gestão matriz.");

        var institution = new HeadInstitution(createInstitutionDTO.Name, createInstitutionDTO.CNPJ);

        await enrichInstitutionAddressFromCnpjService.EnrichAsync(institution, createInstitutionDTO.CNPJ);

        return institution;
    }
}