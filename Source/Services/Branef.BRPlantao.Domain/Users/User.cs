using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.SharedKernel.Attributes;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.Users;

[SensitiveData]
public class User : AggregateRoot<string>
{
    public User()
    {
        CreatedOn = UpdatedOn = DateTime.Now;
    }

    public User(string id) 
    {
        Id = id;
    }

    public User(string name, string email, string autenticatorId, UserTypeEnum type, string? phone, string? cpf) : this()
    {
        Id = Guid.NewGuid().ToString();
        Name = name;
        Email = email;
        Phone = phone;
        AutenticatorId = autenticatorId;
        UserType = type;
        CPF = cpf;
        Active = true;
        EmailVerified = false;
        IsFirstAccess = true;
    }

    public string? AutenticatorId { get; protected set; }
    public string Name { get; protected set; }
    [SensitiveData]
    public string Email { get; protected set; }
    public UserTypeEnum UserType { get; protected set; }
    public bool Active { get; protected set; }
    [SensitiveData]
    public string? Phone { get; protected set; }
    [SensitiveData]
    public string? CPF { get; protected set; }
    public bool EmailVerified { get; protected set; }
    public bool IsFirstAccess { get; protected set; }
    public string? ProfilePictureUrl { get; protected set; }
    public DateTime? LastLoginOn { get; protected set; }
    public DateTime? CreatedOn { get; protected set; }
    public DateTime? UpdatedOn { get; protected set; }
    public DateTime? DeletedOn { get; protected set; }

    public void SetLastLogin() => LastLoginOn = DateTime.Now;
    public void SetIsFirstAccess() => IsFirstAccess = false;
    public void SetIsEmailVerified() => EmailVerified = true;
    public void SetProfilePictureUrl(string url) => ProfilePictureUrl = url;

    public void Update(string name, bool? active, string? phone = null)
    {
        if (string.IsNullOrEmpty(name)) throw new BusinessException("User.InvalidName", "Nome inválido.");

        Name = name;
        Phone = phone ?? Phone;
        Active = active ?? Active;
        UpdatedOn = DateTime.Now;
    }

    public void UpdateProfile(string name, string? phone = null)
    {
        if (string.IsNullOrEmpty(name)) throw new BusinessException("User.InvalidName", "Nome inválido.");

        var normalizedName = NormalizeName(name);
        if (string.IsNullOrEmpty(normalizedName)) throw new BusinessException("User.InvalidName", "Nome inválido.");

        Name = normalizedName;
        Phone = phone;
        UpdatedOn = DateTime.Now;
    }

    private static string NormalizeName(string name)
        => string.Join(' ', name.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries));

    public void Activate()
    {
        Active = true;
        UpdatedOn = DateTime.Now;
    }

    public void Deactivate()
    {
        Active = false;
        UpdatedOn = DateTime.Now;
    }

    public void Delete()
    {
        if (DeletedOn != null) throw new BusinessException("User.HasBeenDeleted", "Usuário já removido.");
        DeletedOn = DateTime.Now;
    }
}