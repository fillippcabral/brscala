using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Users.CommandHandlers;

public class UpdateUserCommandHandler(
    IUserRepository userRepository,
    IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<UpdateUserCommand>
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(UpdateUserCommand command)
    {
        if (string.IsNullOrEmpty(command.Id))
        {
            throw new BusinessException("UpdateUser", "Necessário informar o Id do usuário.");
        }

        var user = await _userRepository.GetUserBackofficeById(command.Id)
            ?? throw new NotFoundException("UpdateUser", "Usuário não encontrado");

        command.OldEntityJson = JsonSerializerUtils.SerializeEntity(user);

        user.Update(command.IsAdmin!.Value, command.Name, command.Active, command.Phone);

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _userRepository.UpdateAsync(user);
        unitOfWork.Complete();
    }
}

[AuditLog(
description: "Usuário atualizado.",
entityName: EntityNameConst.USER,
eventName: EventNameConst.UPDATE,
key: nameof(UpdateUserCommand),
keyFields: nameof(Id))]
public record UpdateUserCommand : ICommand, IAuditableCommand
{
    [JsonIgnore]
    public string? Id { get; set; }
    public string Name { get; set; }
    public string? Phone { get; set; }
    public bool Active { get; set; }
    public bool? IsAdmin { get; set; }
    public bool? IsManagement { get; set; }

    [JsonIgnore]
    public string? OldEntityJson { get; set; }
}