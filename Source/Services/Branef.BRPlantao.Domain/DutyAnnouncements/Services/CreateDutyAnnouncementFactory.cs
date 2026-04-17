using Branef.BRPlantao.Domain.DoctorAffiliations.Repositories;
using Branef.BRPlantao.Domain.DutyAnnouncements.Enums;
using Branef.BRPlantao.Domain.DutySchedules.Entities;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.SharedKernel.Enums;
using Conecti.Common.Exceptions;

namespace Branef.BRPlantao.Domain.DutyAnnouncements.Services;

public interface ICreateDutyAnnouncementFactory
{
    Task<DutyAnnouncement> CreateAsync(CreateDutyAnnouncemenDTO annoucemetDTO, Institution institution, Duty duty);
}

public class CreateDutyAnnouncementFactory(IDoctorAffiliationRepository doctorAffiliationRepository) : ICreateDutyAnnouncementFactory
{
    private readonly IDoctorAffiliationRepository _doctorAffiliationRepository = doctorAffiliationRepository;

    public async Task <DutyAnnouncement> CreateAsync(CreateDutyAnnouncemenDTO annoucemetDTO, Institution institution, Duty duty)
    {
        DutyAnnouncement dutyAnnouncement = annoucemetDTO.TargetType switch
        {
            DutyAnnouncementTargetTypeEnum.Public => DutyAnnouncement.CreatePublic(
                annoucemetDTO.InstitutionId,
                annoucemetDTO.SectorId,
                annoucemetDTO.DutyId,
                duty.ExecutionDate,
                annoucemetDTO.ClosesOn,
                annoucemetDTO.Description,
                annoucemetDTO.IsExchange,
                annoucemetDTO.AnnouncerUserDoctorId),

            DutyAnnouncementTargetTypeEnum.Group => CreateForGroups(annoucemetDTO, institution, duty),

            DutyAnnouncementTargetTypeEnum.SpecificDoctor => await CreateForSpecificDoctorAsync(annoucemetDTO, duty),

            _ => throw new BusinessException("DutyAnnouncement.InvalidTargetType", "Tipo de anúncio/troca inválido.")
        };

        return dutyAnnouncement;
    }

    private static DutyAnnouncement CreateForGroups(CreateDutyAnnouncemenDTO annoucemet, Institution institution, Duty duty)
    {
        if (annoucemet.TargetGroupIds == null || !annoucemet.TargetGroupIds.Any())
            throw new BusinessException("DutyAnnouncement.GroupsRequired", "Ao menos um grupo deve ser informado.");

        foreach (var groupId in annoucemet.TargetGroupIds)
        {
            institution.GetGroupByIdOrThrow(groupId);
        }

        return DutyAnnouncement.CreateForGroups(
            annoucemet.InstitutionId,
            annoucemet.SectorId,
            annoucemet.DutyId,
            duty.ExecutionDate,
            annoucemet.ClosesOn,
            annoucemet.Description,
            annoucemet.IsExchange,
            annoucemet.TargetGroupIds,
            annoucemet.AnnouncerUserDoctorId);
    }

    private async Task<DutyAnnouncement> CreateForSpecificDoctorAsync(CreateDutyAnnouncemenDTO annoucemet, Duty duty)
    {
        if (string.IsNullOrWhiteSpace(annoucemet.TargetUserDoctorId))
            throw new BusinessException("CreateForSpecificDoctorAsync", "Médico(a) alvo deve ser informado.");

        var affiliation = await _doctorAffiliationRepository.GetByAsync(
            a => a.UserDoctorId == annoucemet.TargetUserDoctorId && a.InstitutionId == annoucemet.InstitutionId && a.DeletedOn == null);

        var hasAffiliation = affiliation != null;

        if (!hasAffiliation)
            throw new BusinessException("CreateForSpecificDoctorAsync", "Médico(a) alvo não possuí vínculo com a instituição.");

        return DutyAnnouncement.CreateForSpecificDoctor(
            annoucemet.InstitutionId,
            annoucemet.SectorId,
            annoucemet.DutyId,
            duty.ExecutionDate,
            annoucemet.ClosesOn,
            annoucemet.Description,
            annoucemet.IsExchange,
            annoucemet.TargetUserDoctorId,
            annoucemet.AnnouncerUserDoctorId);
    }

}

public class CreateDutyAnnouncemenDTO
{
    public Guid InstitutionId { get; private set; }
    public ApplicationTypeEnum ApplicationType { get; set; }
    public Guid SectorId { get; set; }
    public Guid DutyId { get; set; }
    public DutyAnnouncementTargetTypeEnum TargetType { get; set; }
    public bool IsExchange { get; set; }
    public DateTime ClosesOn { get; set; }
    public string Description { get; set; }
    public string? AnnouncerUserDoctorId { get; set; }
    public string? TargetUserDoctorId { get; set; }
    public IEnumerable<Guid>? TargetGroupIds { get; set; }
}