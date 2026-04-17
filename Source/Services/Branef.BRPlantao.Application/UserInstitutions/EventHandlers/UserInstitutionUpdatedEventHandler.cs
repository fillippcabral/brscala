using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Domain.Users.Events;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Cqrs.Events;
using Conecti.Data;

namespace Branef.BRPlantao.Application.UserInstitutions.EventHandlers;

public class UserInstitutionUpdatedEventHandler(
    IUserRepository userRepository, 
    IUnitOfWorkFactory unitOfWorkFactory) : IEventHandler<UserInstitutionUpdatedEvent>
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(UserInstitutionUpdatedEvent @event)
    {
        var user = await _userRepository.GetUserInstitutionById(@event.Id)
            ?? throw new NotFoundException("UpdateInstitutionUser", "Usuario nao encontrado");

        @event.OldEntityJson = JsonSerializerUtils.SerializeEntity(user);
        user.Update(@event.Name, @event.Active, @event.Phone);

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _userRepository.UpdateAsync(user);
        unitOfWork.Complete();
    }
}
