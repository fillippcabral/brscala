using Branef.BRPlantao.Domain.Users.Enums;

namespace Branef.BRPlantao.Domain.Users.DTOs;

public record DoctorProfessionalRecordDto
{
    public string Id { get; init; }
    public string EducationalInstitution { get; init; }
    public bool IsCompleted { get; init; }
    public ProfessionalRecordTypeEnum Type { get; init; }
    public string? Course { get; init; }
    public string? RQE { get; init; }
    public string? ProfessionalRecordName { get; init; }
    public string? SpecialtyName { get; init; }
    public string? YearCompleted { get; init; }
}
