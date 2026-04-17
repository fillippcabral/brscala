using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using DocumentFormat.OpenXml.Office2010.Excel;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Application.Shifts.CommandHandlers;

public class RemoveShiftCommandHandler(IInstitutionRepository institutionRepository,
    IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<RemoveShiftCommand>
{
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(RemoveShiftCommand command)
    {
        var includes = new List<Expression<Func<Institution, object>>>
        {
            i => i.Shifts
        };

        var institution = await _institutionRepository.GetByAsync(i => i.Id == command.InstitutionId, includes)
            ?? throw new NotFoundException("InstitutionNotFound", "Instituição não encontrada.");

        institution.RemoveShift(command.Id);

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _institutionRepository.UpdateAsync(institution);
        unitOfWork.Complete();
    }
}


[AuditLog(
description: "Turno removido.",
entityName: EntityNameConst.SHIFT,
eventName: EventNameConst.DELETE,
key: nameof(RemoveShiftCommand),
keyFields: nameof(Id))]
public record RemoveShiftCommand : ICommand
{
    public RemoveShiftCommand(Guid shiftId, Guid institutionId)
    {
        Id = shiftId;
        InstitutionId = institutionId;
    }

    public Guid Id { get; set; }
    public Guid InstitutionId { get; set; }
}
