using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;

namespace Branef.BRPlantao.Application.UserInstitutions.CommandHandlers;

public class UnlinkUserInstitutionCommandHandler(
    IInstitutionRepository institutionRepository,
    IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<UnlinkUserInstitutionCommand>
{
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(UnlinkUserInstitutionCommand command)
    {
        var member = await _institutionRepository.GetEntityAsync<Member>(
            m => m.DeletedOn == null
              && m.InstitutionId == command.UnitId
              && m.UserInstitutionId == command.UserInstitutionId
              && m.ParentInstitutionId == command.InstitutionId)
            ?? throw new NotFoundException("UnlinkUserInstitution", "Vínculo não encontrado.");

        member.Remove();

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _institutionRepository.UpdateMemberAsync(member);
        unitOfWork.Complete();
    }
}

[AuditLog(
description: "Vínculo de usuário com unidade removido.",
entityName: EntityNameConst.USER_INSTITUION,
eventName: EventNameConst.DELETE,
key: nameof(UnlinkUserInstitutionCommand),
keyFields: nameof(UserInstitutionId))]
public record UnlinkUserInstitutionCommand : ICommand
{
    public string UserInstitutionId { get; set; } = string.Empty;
    public Guid UnitId { get; set; }
    public Guid InstitutionId { get; set; }
}
