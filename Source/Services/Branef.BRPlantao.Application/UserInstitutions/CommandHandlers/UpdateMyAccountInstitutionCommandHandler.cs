using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Integration.Keycloak.Services;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.UserInstitutions.CommandHandlers;

public class UpdateMyAccountInstitutionCommandHandler(
    IUserRepository userRepository,
    IUnitOfWorkFactory unitOfWorkFactory,
    IUpdateUserKeycloakService updateUserKeycloak) : ICommandHandler<UpdateMyAccountInstitutionCommand>
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;
    private readonly IUpdateUserKeycloakService _updateUserKeycloakService = updateUserKeycloak;

    public async Task HandleAsync(UpdateMyAccountInstitutionCommand command)
    {
        if (string.IsNullOrEmpty(command.Id))
        {
            throw new BusinessException("UpdateMyAccountInstitution", "Necessário informar o Id do usuário.");
        }

        var user = await _userRepository.GetAsyncBy<UserInstitution>(u => u.AutenticatorId == command.Id)
            ?? throw new NotFoundException("UpdateMyAccountInstitution", "Usuário não encontrado");

        command.OldEntityJson = JsonSerializerUtils.SerializeEntity(user);

        user.UpdateProfile(command.Name, phone: command.Phone);

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _userRepository.UpdateAsync(user);
        unitOfWork.Complete();

        await _updateUserKeycloakService.UpdateUserAsync(
            user.AutenticatorId!,
            UpdateUserKeycloakRequest.FromFullName(user.Name));
    }
}

public record UpdateMyAccountInstitutionRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; } = string.Empty;
}

[AuditLog(
description: "Usuário da instituição atualizado.",
entityName: EntityNameConst.USER_INSTITUION,
eventName: EventNameConst.UPDATE,
key: nameof(UpdateMyAccountInstitutionCommand),
keyFields: nameof(Id))]
public record UpdateMyAccountInstitutionCommand : ICommand, IAuditableCommand
{
    [JsonIgnore]
    public string? Id { get; set; }
    public string Name { get; set; }
    public string? Phone { get; set; }

    [JsonIgnore]
    public string? OldEntityJson { get; set; }
}
