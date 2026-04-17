using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Domain.Users.Events;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Events;
using Conecti.Data;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Institutions.CommandHandlers;

public class UpdateInstitutionResposibleCommandHandler(
    IInstitutionRepository institutionRepository,
    IUnitOfWorkFactory unitOfWorkFactory,
    IEventBus eventBus,
    IUserRepository userRepository) : ICommandHandler<UpdateInstitutionResposibleCommand>
{
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;
    private readonly IEventBus _eventBus = eventBus;
    private readonly IUserRepository _userRepository = userRepository;

    public async Task HandleAsync(UpdateInstitutionResposibleCommand command)
    {
        if (command.Id == null || command.Id == Guid.Empty)
            throw new BusinessException("UpdateInstitutionResposible", "Id da instituição é obrigatório.");

        command.CPF = command.CPF?.ReturnOnlyNumbers();
        command.Phone = command.Phone.ReturnOnlyNumbers();

        var institution = await _institutionRepository.GetByAsync(
            i => i.Id == command.Id.Value,
            [i => i.Members, i => i.Sectors, i => i.Groups, i => i.Shifts])
            ?? throw new NotFoundException("UpdateInstitutionResposible", "Instituição não encontrada.");

        var members = await _institutionRepository.GetMembersByIdAsync(command.Id.Value);

        var responsible = members.FirstOrDefault(r => r.IsResponsible)
            ?? throw new NotFoundException("UpdateInstitutionResposible", "Responsável não encontrado.");

        var user = await _userRepository.GetUserInstitutionById(responsible.UserInstitutionId)
            ?? throw new NotFoundException("UpdateInstitutionResposible", "Usuario nao encontrado");

        await ValidateCPFNotExistsAsync(command.CPF, user);

        command.OldEntityJson = JsonSerializerUtils.SerializeEntity(responsible);
        responsible.Update();

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _institutionRepository.UpdateAsync(institution);
        unitOfWork.Complete();

        var userEvent = new UserInstitutionUpdatedEvent() {
            Id = responsible.UserInstitutionId,
            Name = command.Name,
            Active = user.Active,
            Phone = command.Phone,
        };

        await _eventBus.PublishAsync(userEvent);
    }

    private async Task ValidateCPFNotExistsAsync(string? cpf, UserInstitution currentUser)
    {
        if (string.IsNullOrWhiteSpace(cpf) || cpf == currentUser.CPF)
            return;

        var existingUser = await _userRepository.GetUserByCPFAsync(cpf);
        if (existingUser != null && existingUser.Id != currentUser.Id)
            throw new BusinessException("UpdateInstitutionResposible", "CPF já cadastrado no sistema.");
    }
}

[AuditLog(
description: "Responsável da instituição atualizado.",
entityName: EntityNameConst.INSTITUTION,
eventName: EventNameConst.UPDATE,
key: nameof(UpdateInstitutionResposibleCommand),
keyFields: nameof(Id))]
public class UpdateInstitutionResposibleCommand : ICommand, IAuditableCommand
{
    [JsonIgnore]
    public Guid? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? CPF { get; set; } = string.Empty;

    [JsonIgnore]
    public string? OldEntityJson { get; set; }

    public void SetId(Guid id) => Id = id;
}