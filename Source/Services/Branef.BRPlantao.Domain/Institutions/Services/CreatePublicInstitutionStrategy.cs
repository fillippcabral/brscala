using Conecti.Common.Exceptions;

namespace Branef.BRPlantao.Domain.Institutions.Services;

public interface ICreatePublicInstitutionStrategy : ICreateInstitutionStrategy;

public class CreatePublicInstitutionStrategy() : ICreatePublicInstitutionStrategy
{
    public async Task<Institution> Create(CreateInstitutionDTO createInstitutionDTO)
    {
        return new PublicInstitution(createInstitutionDTO.Name, createInstitutionDTO.PublicBond);
    }
}