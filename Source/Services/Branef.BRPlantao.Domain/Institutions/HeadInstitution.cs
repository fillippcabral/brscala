using Branef.BRPlantao.Domain.Institutions.Enums;

namespace Branef.BRPlantao.Domain.Institutions;

public class HeadInstitution : Institution
{
    public HeadInstitution() : base()
    {
        
    }

    public HeadInstitution(string name, string cnpj) : base(ManagementTypeEnum.Head, name)
    {
        CNPJ = cnpj;
        Active = false;
    }

    public string CNPJ { get; protected set; }
    public ICollection<UnitInstitution>? Unities { get; protected set; } = [];
}