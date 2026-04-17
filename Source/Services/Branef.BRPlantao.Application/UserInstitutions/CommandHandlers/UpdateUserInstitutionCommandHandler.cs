using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.UserInstitutions.CommandHandlers;

public class UpdateUserInstitutionCommandHandler(
    IUserRepository userRepository,
    IUnitOfWorkFactory unitOfWorkFactory,
    IInstitutionRepository institutionRepository) : ICommandHandler<UpdateInstitutionUserCommand>
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;

    public async Task HandleAsync(UpdateInstitutionUserCommand command)
    {
        var institution = await _institutionRepository.GetByAsync(i => i.Id == command.InstitutionId)
            ?? throw new BusinessException("UpdateInstitutionUser", "Instituição não encontrada.");

        var user = await _userRepository.GetUserInstitutionById(command.Id)
            ?? throw new NotFoundException("UpdateInstitutionUser", "Usuario nao encontrado");

        command.OldEntityJson = JsonSerializerUtils.SerializeEntity(user);

        user.Update(command.Name, user.Active, command.Phone);

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);

        if (command.UnitIds is not null)
        {
            var existingMembers = await _institutionRepository.GetMembersByParentInstitutionIdAsync(command.InstitutionId, command.Id);
            var existingUnitIds = existingMembers.Select(m => m.InstitutionId).ToHashSet();
            var newUnitIds = command.UnitIds.ToHashSet();

            var toRemove = existingMembers.Where(m => !newUnitIds.Contains(m.InstitutionId));
            foreach (var member in toRemove)
            {
                member.Remove();
                await _institutionRepository.UpdateMemberAsync(member);
            }

            foreach (var unitId in newUnitIds.Where(id => !existingUnitIds.Contains(id)))
            {
                var unitInstitution = await _institutionRepository.GetUnitInstitutionByAsync(i => i.Id == unitId && i.ParentInstitutionId == command.InstitutionId)
                    ?? throw new BusinessException("UpdateInstitutionUser", "Unidade não encontrada para a instituição informada.");

                unitInstitution.AddMember(new Member(unitId, command.Id, false, command.InstitutionId));
                await _institutionRepository.UpdateAsync(unitInstitution);
            }
        }

        await _userRepository.UpdateAsync(user);
        unitOfWork.Complete();
    }
}

public record UpdateInstitutionUserRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public bool IsResponsible { get; set; }
    public IEnumerable<Guid>? UnitIds { get; set; } = [];
}

[AuditLog(
description: "Usuário da instituição atualizado.",
entityName: EntityNameConst.USER_INSTITUION,
eventName: EventNameConst.UPDATE,
key: nameof(UpdateInstitutionUserCommand),
keyFields: nameof(Id))]
public record UpdateInstitutionUserCommand : ICommand, IAuditableCommand
{
    public string Id { get; set; } = string.Empty;
    public Guid InstitutionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public bool IsResponsible { get; set; }
    public IEnumerable<Guid>? UnitIds { get; set; } = [];


    [JsonIgnore]
    public string? OldEntityJson { get; set; }
}
