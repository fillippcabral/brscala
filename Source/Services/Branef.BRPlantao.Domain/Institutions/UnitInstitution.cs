using Branef.BRPlantao.Domain.Institutions.Enums;

namespace Branef.BRPlantao.Domain.Institutions;

public class UnitInstitution : Institution
{
    public UnitInstitution() : base()
    {

    }

    public UnitInstitution(string name, string cnpj, Guid parentInstitutionId) : base(ManagementTypeEnum.Unit, name)
    {
        CNPJ = cnpj;
        ParentInstitutionId = parentInstitutionId;
        Active = true;
        CreateDefaultShifts();
    }

    public Guid ParentInstitutionId { get; protected set; }
    public string CNPJ { get; protected set; }
}