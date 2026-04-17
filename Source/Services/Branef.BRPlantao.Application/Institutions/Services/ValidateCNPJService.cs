using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Exceptions;

namespace Branef.BRPlantao.Application.Institutions.Services;

public interface IValidateCNPJService
{
    Task ValidateCNPJNotExistsAsync(string? cnpj, Guid? excludeInstitutionId = null);
}

public class ValidateCNPJService(IInstitutionRepository institutionRepository) : IValidateCNPJService
{
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;

    public async Task ValidateCNPJNotExistsAsync(string? cnpj, Guid? excludeInstitutionId = null)
    {
        if (string.IsNullOrWhiteSpace(cnpj))
            return;

        cnpj = cnpj.ReturnOnlyNumbers();

        if (!CnpjUtils.IsValid(cnpj))
            throw new BusinessException("Institution", "CNPJ inválido.");

        var privateInstitution = await _institutionRepository.GetPrivateInstitutionByAsync(i => i.CNPJ == cnpj);
        if (privateInstitution != null && privateInstitution.Id != excludeInstitutionId)
            throw new BusinessException("Institution", "CNPJ já cadastrado no sistema.");

        var headInstitution = await _institutionRepository.GetHeadInstitutionByAsync(i => i.CNPJ == cnpj);
        if (headInstitution != null && headInstitution.Id != excludeInstitutionId)
            throw new BusinessException("Institution", "CNPJ já cadastrado no sistema.");

        var unitInstitution = await _institutionRepository.GetUnitInstitutionByAsync(i => i.CNPJ == cnpj);
        if (unitInstitution != null && unitInstitution.Id != excludeInstitutionId)
            throw new BusinessException("Institution", "CNPJ já cadastrado no sistema.");
    }
}