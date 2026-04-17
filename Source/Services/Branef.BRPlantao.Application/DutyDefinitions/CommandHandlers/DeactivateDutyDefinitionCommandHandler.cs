using Branef.BRPlantao.Domain.DutyDefinitions;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.DutyDefinitions.CommandHandlers;

public class DeactivateDutyDefinitionCommandHandler(IUnitOfWorkFactory unitOfWorkFactory,
                                      IDutyDefinitionRepository dutyDefinitionRepository) : ICommandHandler<DeactivateDutyDefinitionCommand>
{
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;
    private readonly IDutyDefinitionRepository _dutyDefinitionRepository = dutyDefinitionRepository;

    public async Task HandleAsync(DeactivateDutyDefinitionCommand command)
    {
        var dutyDefinition = await _dutyDefinitionRepository.GetAsyncBy(dd => dd.Id == command.Id && dd.Active)
            ?? throw new NotFoundException("DutyDefinition", "Plantão não encontrado ou já inativado.");

        command.OldEntityJson = JsonSerializerUtils.SerializeEntity(dutyDefinition);

        dutyDefinition.Deactivate();

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);

        await _dutyDefinitionRepository.UpdateAsync(dutyDefinition);
        unitOfWork.Complete();
    }
}

[AuditLog(
description: "Plantão desativado.",
entityName: EntityNameConst.DUTY_DEFINITION,
eventName: EventNameConst.UPDATE,
key: nameof(DeactivateDutyDefinitionCommand),
keyFields: nameof(Id))]
public class DeactivateDutyDefinitionCommand : ICommand, IAuditableCommand
{
    public Guid Id { get; set; }

    [JsonIgnore]
    public string? OldEntityJson { get; set; }
}
