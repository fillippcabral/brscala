using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using DocumentFormat.OpenXml.Office2010.Excel;
using System.Linq.Expressions;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Groups.CommandHandlers;

public class RemoveGroupMemberCommandHandler(
    IInstitutionRepository institutionRepository,
    IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<RemoveGroupMemberCommand>
{
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(RemoveGroupMemberCommand command)
    {
        var includes = new List<Expression<Func<Institution, object>>>
        {
            i => i.Groups
        };

        var institution = await _institutionRepository.GetByAsync(i => i.Id == command.InstitutionId, includes)
                ?? throw new NotFoundException("RemoveGroup", "Instituição não encontrada.");

        var group = institution.Groups.FirstOrDefault(g => g.Id == command.Id)
            ?? throw new NotFoundException("RemoveGroup", "Grupo não encontrado nesta instituição.");

        var member = group.GetMemberByIdOrThrow(command.GroupMemberId);
        member.Remove();

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _institutionRepository.UpdateAsync(institution);
        unitOfWork.Complete();
    }
}

[AuditLog(
description: "Membro do grupo removido.",
entityName: EntityNameConst.GROUP_MEMBER,
eventName: EventNameConst.DELETE,
key: nameof(RemoveGroupMemberCommand),
keyFields: nameof(Id))]
public record RemoveGroupMemberCommand : ICommand 
{
    public RemoveGroupMemberCommand(Guid groupId, Guid groupMemberId, Guid institutionId)
    {
        Id = groupId;
        InstitutionId = institutionId;
        GroupMemberId = groupMemberId;
    }

    [JsonIgnore]
    public Guid GroupMemberId { get; set; }

    [JsonIgnore]
    public Guid Id { get; set; }

    [JsonIgnore]
    public Guid InstitutionId { get; set; }       
}