using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using DocumentFormat.OpenXml.Office2010.Excel;

namespace Branef.BRPlantao.Application.Institutions.CommandHandlers;

public class RemoveInstitutionCommandHandler(
    IInstitutionRepository institutionRepository,
    IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<RemoveInstitutionCommand>
{
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(RemoveInstitutionCommand command)
    {
        var institution = await _institutionRepository.GetAsyncById(command.Id)
            ?? throw new NotFoundException("RemoveInstitution", "Instituição não encontrada.");

        institution.Remove();

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _institutionRepository.UpdateAsync(institution);
        unitOfWork.Complete();
    }
}

[AuditLog(
description: "Instituição removida.",
entityName: EntityNameConst.INSTITUTION,
eventName: EventNameConst.DELETE,
key: nameof(RemoveInstitutionCommand),
keyFields: nameof(Id))]
public record RemoveInstitutionCommand(Guid Id) : ICommand;