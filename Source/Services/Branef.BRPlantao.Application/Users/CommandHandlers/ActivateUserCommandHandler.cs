using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Users.CommandHandlers;

public class ActivateUserCommandHandler(
    IUserRepository userRepository,
    IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<ActivateUserCommand>
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(ActivateUserCommand command)
    {
        var user = await _userRepository.GetAsyncBy<User>(u => u.Id == command.Id)
            ?? throw new NotFoundException("ActivateUser", "Usuario nao encontrado");

        command.OldEntityJson = JsonSerializerUtils.SerializeEntity(user);

        user.Activate();

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _userRepository.UpdateAsync(user);
        unitOfWork.Complete();
    }
}

[AuditLog(
description: "Usuário ativado.",
entityName: EntityNameConst.USER,
eventName: EventNameConst.UPDATE,
key: nameof(ActivateUserCommand),
keyFields: nameof(Id))]
public record ActivateUserCommand : ICommand, IAuditableCommand
{
    [JsonIgnore]
    public string Id { get; init; }

    [JsonIgnore]
    public string? OldEntityJson { get; set; }
}