using Branef.BRPlantao.Domain.Institutions.Enums;

namespace Branef.BRPlantao.Domain.Institutions;

public class PrivateInstitution : Institution
{
    public PrivateInstitution() : base()
    {

    }

    public PrivateInstitution(string name, string cnpj) : base(ManagementTypeEnum.Private, name)
    {
        CNPJ = cnpj;
        Active = true;
        CreateDefaultShifts();
    }

    public string CNPJ { get; protected set; }
}