using Branef.BRPlantao.Domain.Institutions.Enums;

namespace Branef.BRPlantao.Domain.Institutions;

public class PublicInstitution : Institution
{
    public PublicInstitution() : base()
    {

    }

    public PublicInstitution(string name, PublicBondEnum? publicBond) : base(ManagementTypeEnum.Public, name)
    {
        PublicBond = publicBond;
        Active = true;
        CreateDefaultShifts();
    }

    public PublicBondEnum? PublicBond { get; protected set; }
}