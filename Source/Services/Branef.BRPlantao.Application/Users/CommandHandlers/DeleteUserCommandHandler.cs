using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;

namespace Branef.BRPlantao.Application.Users.CommandHandlers;

public class DeleteUserCommandHandler(
    IUserRepository userRepository,
    IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<DeleteUserCommand>
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(DeleteUserCommand command)
    {
        var user = await _userRepository.GetAsyncBy<User>(u => u.Id == command.Id)
            ?? throw new NotFoundException("DeleteUser", "Usuário não encontrado");

        user.Delete();

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _userRepository.UpdateAsync(user);
        unitOfWork.Complete();
    }
}

[AuditLog(
description: "Usuário removido.",
entityName: EntityNameConst.USER,
eventName: EventNameConst.DELETE,
key: nameof(DeleteUserCommand),
keyFields: nameof(Id))]
public record DeleteUserCommand : ICommand
{
    public string Id { get; set; } = string.Empty;
}
