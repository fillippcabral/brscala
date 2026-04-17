using Branef.BRPlantao.Domain.Institutions.Enums;
using Conecti.Common.Exceptions;

namespace Branef.BRPlantao.Domain.Institutions.Services;

public interface ICreateInstitutionStrategy
{
    Task<Institution> Create(CreateInstitutionDTO createInstitutionDTO);
}

public interface ICreateInstitutionFactory
{
    Task<Institution> Create(CreateInstitutionDTO createInstitutionDTO);
}

public class CreateInstitutionFactory(
    ICreatePrivateInstitutionStrategy createPrivateInstitutionStrategy,
    ICreatePublicInstitutionStrategy createPublicInstitutionStrategy,
    ICreateHeadInstitutionStrategy createHeadInstitutionStrategy,
    ICreateUnitInstitutionStrategy createUnitInstitutionStrategy) : ICreateInstitutionFactory
{
    private readonly ICreatePrivateInstitutionStrategy _createPrivateInstitutionStrategy = createPrivateInstitutionStrategy;
    private readonly ICreatePublicInstitutionStrategy _createPublicInstitutionStrategy = createPublicInstitutionStrategy;
    private readonly ICreateHeadInstitutionStrategy _createHeadInstitutionStrategy = createHeadInstitutionStrategy;
    private readonly ICreateUnitInstitutionStrategy _createUnitInstitutionStrategy = createUnitInstitutionStrategy;

    public async Task<Institution> Create(CreateInstitutionDTO createInstitutionDTO)
    {
        var institutionStrategy = GetStrategy(createInstitutionDTO.ManagementType);
        var institution = await institutionStrategy.Create(createInstitutionDTO);

        return institution;
    }

    private ICreateInstitutionStrategy GetStrategy(ManagementTypeEnum managementType)
    {
        return managementType switch
        {
            ManagementTypeEnum.Private => _createPrivateInstitutionStrategy,
            ManagementTypeEnum.Public => _createPublicInstitutionStrategy,
            ManagementTypeEnum.Head => _createHeadInstitutionStrategy,
            ManagementTypeEnum.Unit => _createUnitInstitutionStrategy,
            _ => throw new BusinessException("Create", "Tipo de gestão de instituição inválido."),
        };
    }
}

public class CreateInstitutionDTO 
{
    public string Name { get; set; } = string.Empty;
    public string? CNPJ { get; set; } = string.Empty;
    public Guid? ParentInstitutionId { get; set; }
    public ManagementTypeEnum ManagementType { get; set; }
    public PublicBondEnum? PublicBond { get; set; }
    public CreateInstitutionAddressDTO? Address { get; set; }
}

public class CreateInstitutionAddressDTO
{
    public int? StateId { get; set; }
    public int? CityId { get; set; }
    public string Zipcode { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string Neighborhood { get; set; } = string.Empty;
    public string? Complement { get; set; } = string.Empty;
    public int Number { get; set; }
}