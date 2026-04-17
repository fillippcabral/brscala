using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using DocumentFormat.OpenXml.Office2010.Excel;
using System.Linq.Expressions;


namespace Branef.BRPlantao.Application.Groups.CommandHandlers;

public class RemoveGroupCommandHandler(
    IInstitutionRepository institutionRepository,
    IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<RemoveGroupCommand>
{
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(RemoveGroupCommand command)
    {
        var includes = new List<Expression<Func<Institution, object>>>
        {
            i => i.Groups
        };

        var institution = await _institutionRepository.GetByAsync(i => i.Id == command.InstitutionId, includes)
                ?? throw new NotFoundException("RemoveGroup", "Instituição não encontrada.");

        var group = institution.Groups.FirstOrDefault(g => g.Id == command.Id)
            ?? throw new NotFoundException("RemoveGroup", "Grupo não encontrado nesta instituição.");

        institution.RemoveGroup(command.Id);

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _institutionRepository.UpdateAsync(institution);
        unitOfWork.Complete();
    }
}

[AuditLog(
description: "Grupo removido.",
entityName: EntityNameConst.GROUP,
eventName: EventNameConst.DELETE,
key: nameof(RemoveGroupCommand),
keyFields: nameof(Id))]
public record RemoveGroupCommand : ICommand 
{
    public RemoveGroupCommand(Guid groupId, Guid institutionId)
    {
        Id = groupId;
        InstitutionId = institutionId;
    }

    public Guid Id { get; set; }
    public Guid InstitutionId { get; set; }        
}

