using Branef.BRPlantao.Domain.DoctorAffiliations.Repositories;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Institutions.Enums;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using System.Linq.Expressions;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Groups.CommandHandlers;

public class UpdateGroupCommandHandler(
    IInstitutionRepository institutionRepository,
    IUnitOfWorkFactory unitOfWorkFactory,
    IDoctorAffiliationRepository doctorAffiliationRepository,
    IUserRepository userRepository) : ICommandHandler<UpdateGroupCommand>
{
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;
    private readonly IDoctorAffiliationRepository _doctorAffiliationRepository = doctorAffiliationRepository;
    private readonly IUserRepository _userRepository = userRepository;

    public async Task HandleAsync(UpdateGroupCommand command)
    {
        var institution = await LoadInstitutionOrThrow(command.InstitutionId);

        var group = institution.Groups.FirstOrDefault(g => g.Id == command.Id)
            ?? throw new NotFoundException("UpdateGroup", "Grupo não encontrado nesta instituição.");

        await ValidateUserDoctors(command.DoctorAffiliationIds, command.InstitutionId, command.SpecialtyId);

        command.OldEntityJson = JsonSerializerUtils.SerializeEntity(group);

        group.Update(
            command.Name,
            command.Type,
            command.DoctorAffiliationIds,
            command.Description,
            command.SpecialtyId,
            command.SectorId);

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _institutionRepository.UpdateAsync(institution);
        unitOfWork.Complete();
    }

    private async Task<Institution> LoadInstitutionOrThrow(Guid institutionId)
    {
        var includes = new List<Expression<Func<Institution, object>>>
        {
            i => i.Groups
        };

        return await _institutionRepository.GetByAsync(i => i.Id == institutionId, includes)
            ?? throw new NotFoundException("UpdateGroup", "Instituição não encontrada.");
    }

    private async Task ValidateUserDoctors(Guid[] doctorAffiliationIds, Guid institutionId, int? specialtyId)
    {
        foreach (var affiliationId in doctorAffiliationIds)
        {
            var affiliation = await _doctorAffiliationRepository.GetByAsync(i => i.Id == affiliationId && i.InstitutionId == institutionId && i.Active && !i.DeletedOn.HasValue)
                    ?? throw new NotFoundException("DoctorAffiliationNotFound", $"Vínculo com profissional não encontrado para esta instituição.");

            var includes = new List<Expression<Func<UserDoctor, object>>> { i => i.ProfessionalRecords };
            var userDoctor = await _userRepository.GetAsyncBy(u => u.Id == affiliation.UserDoctorId, includes)
                 ?? throw new NotFoundException("DoctorAffiliationNotFound", $"Usuário não econtrado.");

            ValidateDoctorSpecialty(userDoctor, specialtyId);
        }
    }

    private static void ValidateDoctorSpecialty(UserDoctor userDoctor, int? specialtyId)
    {
        if (!userDoctor.ProfessionalRecords.Any(pr => pr.SpecialtyId == specialtyId && !pr.DeletedOn.HasValue))
        {
            throw new NotFoundException("DoctorAffiliationNotFound", $"Profissional não possui especialização do grupo.");
        }
    }
}

[AuditLog(
description: "Grupo atualizado.",
entityName: EntityNameConst.GROUP,
eventName: EventNameConst.UPDATE,
key: nameof(UpdateGroupCommand),
keyFields: nameof(Id))]
public record UpdateGroupCommand : ICommand, IAuditableCommand
{
    [JsonIgnore]
    public Guid InstitutionId { get; set; }

    [JsonIgnore]
    public Guid Id { get; set; }

    public Guid? SectorId { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public int? SpecialtyId { get; set; }
    public GroupTypeEnum Type { get; set; }
    public Guid[] DoctorAffiliationIds { get; set; } = [];

    [JsonIgnore]
    public string? OldEntityJson { get; set; }

    public void SetInstitutionId(Guid institutionId) => InstitutionId = institutionId;
    public void SetGroupId(Guid groupId) => Id = groupId;
}
