using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Users.CommandHandlers;

public class DeactivateUserCommandHandler(
    IUserRepository userRepository,
    IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<DeactivateUserCommand>
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(DeactivateUserCommand command)
    {
        var user = await _userRepository.GetAsyncBy<User>(u => u.Id == command.Id)
            ?? throw new NotFoundException("DeactivateUser", "Usuario nao encontrado");

        command.OldEntityJson = JsonSerializerUtils.SerializeEntity(user);

        user.Deactivate();

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _userRepository.UpdateAsync(user);
        unitOfWork.Complete();
    }
}

[AuditLog(
description: "Usuário desativado.",
entityName: EntityNameConst.USER,
eventName: EventNameConst.UPDATE,
key: nameof(DeactivateUserCommand),
keyFields: nameof(Id))]
public record DeactivateUserCommand : ICommand, IAuditableCommand
{
    public string Id { get; set; } = string.Empty;

    [JsonIgnore]
    public string? OldEntityJson { get; set; }
}
