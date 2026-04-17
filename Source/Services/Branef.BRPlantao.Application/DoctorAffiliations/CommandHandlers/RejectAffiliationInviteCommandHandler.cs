using Branef.BRPlantao.Domain.DoctorAffiliations.Repositories;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;

namespace Branef.BRPlantao.Application.DoctorAffiliations.CommandHandlers;

public class RejectAffiliationInviteCommandHandler(
    IAffiliationInviteRepository affiliationInviteRepository,
    IUnitOfWorkFactory unitOfWorkFactory,
    IUserRepository userRepository) : ICommandHandler<RejectAffiliationInviteCommand>
{
    private readonly IAffiliationInviteRepository _affiliationInviteRepository = affiliationInviteRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;
    private readonly IUserRepository _userRepository = userRepository;

    public async Task HandleAsync(RejectAffiliationInviteCommand command)
    {
        var invite = await _affiliationInviteRepository.GetByAsync(i => i.Id == command.Id)
            ?? throw new NotFoundException(nameof(command), "Convite não encontrado.");

        if (string.IsNullOrEmpty(command.UserAuthenticatorId))
        {
            throw new NotFoundException(nameof(command), "Usuário não encontrado.");
        }

        var user = await _userRepository.GetUserByAutenticatorId(command.UserAuthenticatorId)
            ?? throw new NotFoundException(nameof(command), "Usuário não encontrado.");

        if (invite.UserDoctorId != user.Id)
            throw new BusinessException(nameof(command), "O convite não pertence ao médico(a) informado.");

        invite.Reject();

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _affiliationInviteRepository.UpdateAsync(invite);
        unitOfWork.Complete();
    }
}

[AuditLog(
description: "Convite de afiliação de profissional rejeitado.",
entityName: EntityNameConst.AFFILIATION_INVITE,
eventName: EventNameConst.UPDATE,
key: nameof(RejectAffiliationInviteCommand),
keyFields: nameof(Id))]
public record RejectAffiliationInviteCommand(Guid Id, string? UserAuthenticatorId) : ICommand;