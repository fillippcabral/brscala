using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.SharedKernel.Attributes;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Domains;

namespace Branef.BRPlantao.Domain.Users;

[SensitiveData]
public class DoctorProfessionalRecord : IEntity<Guid>
{
    public DoctorProfessionalRecord()
    {
        CreatedOn = UpdatedOn = DateTime.UtcNow;
    }

    public DoctorProfessionalRecord(
        string userDoctorId,
        ProfessionalRecordTypeEnum type,
        string course,
        string educationalInstitution,
        string? rqe,
        bool isCompleted,
        string? professionalRecordName,
        int? specialtyId,
        long? yearCompleted,
        ResidencyPeriodEnum? residencyPeriod) : this()
    {
        Id = Guid.NewGuid();
        UserDoctorId = userDoctorId;
        Type = type;
        Course = course;
        EducationalInstitution = educationalInstitution;
        RQE = rqe;
        IsCompleted = isCompleted;
        ProfessionalRecordName = professionalRecordName;
        SpecialtyId = specialtyId;
        YearCompleted = yearCompleted;
        ResidencyPeriod = residencyPeriod;

        EnsureInvariants();
    }

    private void EnsureInvariants()
    {
        ValidateRqeNullability();
    }

    public Guid Id { get; protected set; }
    public string UserDoctorId { get; protected set; }
    public ProfessionalRecordTypeEnum Type { get; protected set; }
    [SensitiveData]
    public string Course { get; protected set; }
    [SensitiveData]
    public string EducationalInstitution { get; protected set; }
    [SensitiveData]
    public string? RQE { get; protected set; }
    public bool IsCompleted { get; protected set; }
    [SensitiveData]
    public string? ProfessionalRecordName { get; protected set; }
    public int? SpecialtyId { get; protected set; }
    public long? YearCompleted { get; protected set; }
    public ResidencyPeriodEnum? ResidencyPeriod { get; protected set; }
    public DateTime CreatedOn { get; protected set; }
    public DateTime UpdatedOn { get; protected set; }
    public DateTime? DeletedOn { get; protected set; }
    public bool RqeIsRequired => Type == ProfessionalRecordTypeEnum.Specialization && IsCompleted;

    public void Update(
        string course,
        string educationalInstitution,
        string? rqe,
        bool isCompleted,
        string? professionalRecordName,
        int? specialtyId,
        long? yearCompleted,
        ResidencyPeriodEnum? residencyPeriod)
    {
        Course = course;
        EducationalInstitution = educationalInstitution;
        RQE = rqe;
        IsCompleted = isCompleted;
        ProfessionalRecordName = professionalRecordName;
        SpecialtyId = specialtyId;
        YearCompleted = yearCompleted;
        ResidencyPeriod = residencyPeriod;

        EnsureInvariants();
    }

    private void ValidateRqeNullability()
    {
        if (RqeIsRequired && string.IsNullOrWhiteSpace(RQE))
            throw new BusinessException("DoctorProfessionalRecord.RqeNullOrWhitespace", "RQE é obrigatório para especializações concluídas.");
    }
}