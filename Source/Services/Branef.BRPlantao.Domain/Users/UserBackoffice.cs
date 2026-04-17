using Branef.BRPlantao.Domain.Users.Enums;

namespace Branef.BRPlantao.Domain.Users;

public class UserBackoffice : User
{
    public UserBackoffice()
    {
        
    }

    public UserBackoffice(
    bool isAdmin,
    string name,
    string email,
    UserTypeEnum type,
    string? phone,
    string autenticatorId) : base(name, email, autenticatorId, type, phone, null)
    {
        IsAdmin = isAdmin;
    }

    public bool IsAdmin { get; protected set; }

    public void Update(bool isAdmin, string name, bool active, string? phone = null)
    {
        IsAdmin = isAdmin;
        base.Update(name,active, phone);
    }
}