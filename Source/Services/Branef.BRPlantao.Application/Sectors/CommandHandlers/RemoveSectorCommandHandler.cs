using Branef.BRPlantao.Application.Shifts.CommandHandlers;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using DocumentFormat.OpenXml.Office2010.Excel;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Application.Sectors.CommandHandlers;

public class RemoveSectorCommandHandler(IInstitutionRepository institutionRepository,
IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<RemoveSectorCommand>
{
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(RemoveSectorCommand command)
    {
        var includes = new List<Expression<Func<Institution, object>>>
        {
            i => i.Sectors,
        };

        var institution = await _institutionRepository.GetByAsync(i => i.Id == command.InstitutionId, includes)
                ?? throw new NotFoundException("RemoveSector", "Instituição não encontrada.");

        institution.RemoveSector(command.Id);

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _institutionRepository.UpdateAsync(institution);
        unitOfWork.Complete();
        command.Id = command.Id;
    }
}

[AuditLog(
description: "Setor removido.",
entityName: EntityNameConst.SECTOR,
eventName: EventNameConst.DELETE,
key: nameof(RemoveSectorCommand),
keyFields: nameof(Id))]
public record RemoveSectorCommand : ICommand 
{
    public RemoveSectorCommand(Guid sectorId, Guid institutionId)
    {
        Id = sectorId;
        InstitutionId = institutionId;
    }

    public Guid Id { get; set; }
    public Guid InstitutionId { get; set; }        
}
