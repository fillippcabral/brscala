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

namespace Branef.BRPlantao.Application.Users.CommandHandlers;

public class UpdateMyAccountBackofficeCommandHandler(
    IUserRepository userRepository,
    IUnitOfWorkFactory unitOfWorkFactory,
    IUpdateUserKeycloakService updateUserKeycloak) : ICommandHandler<UpdateMyAccountBackofficeCommand>
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;
    private readonly IUpdateUserKeycloakService _updateUserKeycloakService = updateUserKeycloak;

    public async Task HandleAsync(UpdateMyAccountBackofficeCommand command)
    {
        if (string.IsNullOrEmpty(command.Id))
        {
            throw new BusinessException("UpdateUser", "Necessário informar o Id do usuário.");
        }

        var user = await _userRepository.GetAsyncBy<UserBackoffice>(u => u.AutenticatorId == command.Id)
            ?? throw new NotFoundException("UpdateUser", "Usuário não encontrado");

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
public record UpdateMyAccountBackofficeRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; } = string.Empty;
}

[AuditLog(
description: "Usuário atualizado.",
entityName: EntityNameConst.USER,
eventName: EventNameConst.UPDATE,
key: nameof(UpdateMyAccountBackofficeCommand),
keyFields: nameof(Id))]
public record UpdateMyAccountBackofficeCommand : ICommand, IAuditableCommand
{
    [JsonIgnore]
    public string? Id { get; set; }
    public string Name { get; set; }
    public string? Phone { get; set; }

    [JsonIgnore]
    public string? OldEntityJson { get; set; }
}