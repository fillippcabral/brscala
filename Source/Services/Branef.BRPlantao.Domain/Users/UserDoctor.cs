using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.SharedKernel.Attributes;

namespace Branef.BRPlantao.Domain.Users;

public class UserDoctor : User
{
    public UserDoctor()
    {
        ProfessionalRecords = new List<DoctorProfessionalRecord>();
    }

    public UserDoctor(
        string crm,
        int stateId,
        int cityId,
        string name,
        string email,
        string cpf,
        UserTypeEnum type,
        string? phone,
        string autenticatorId) : base(name, email, autenticatorId, type, phone, cpf)
    {
        CRM = crm;
        StateId = stateId;
        CityId = cityId;
    }

    [SensitiveData]
    public string CRM { get; protected set; }
    public int StateId { get; protected set; }
    public int CityId { get; protected set; }
    public ICollection<DoctorProfessionalRecord> ProfessionalRecords { get; protected set; }

    public void AddProfessionalRecord(DoctorProfessionalRecord professionalRecord)
    {
        ProfessionalRecords.Add(professionalRecord);
        UpdatedOn = DateTime.Now;
    }

    public void Update(string name, string? phone, string cpf, string crm, int stateId, int cityId)
    {
        Name = name;
        Phone = phone;
        CPF = cpf;
        CRM = crm;
        StateId = stateId;
        CityId = cityId;
        UpdatedOn = DateTime.Now;
    }
}