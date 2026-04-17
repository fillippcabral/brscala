using Branef.BRPlantao.Domain.Users.Enums;

namespace Branef.BRPlantao.Domain.Users;

public class UserInstitution : User
{
    public UserInstitution()
    {
        
    }

    public UserInstitution(
        string name,
        string email,
        UserTypeEnum type,
        string? phone,
        string? cpf,
        string autenticatorId) : base(name, email, autenticatorId, type, phone, cpf)
    {
     
    }
}