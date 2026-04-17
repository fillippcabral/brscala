using Branef.BRPlantao.Domain.DutyDefinitions;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.DutyDefinitions.CommandHandlers;

public class UpdateDutyDefinitionCommandHandler(IUnitOfWorkFactory unitOfWorkFactory,
                                      IDutyDefinitionRepository dutyDefinitionRepository) : ICommandHandler<UpdateDutyDefinitionCommand>
{
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;
    private readonly IDutyDefinitionRepository _dutyDefinitionRepository = dutyDefinitionRepository;

    public async Task HandleAsync(UpdateDutyDefinitionCommand command)
    {
        var dutyDefinition = await _dutyDefinitionRepository.GetAsyncBy(dd => dd.Id == command.Id && dd.Active)
            ?? throw new NotFoundException("DutyDefinition", "Plantão não encontrado ou inativo.");

        command.OldEntityJson = JsonSerializerUtils.SerializeEntity(dutyDefinition);

        dutyDefinition.Update(command.Name, command.IsCriticalCare, command.Description);

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);

        await _dutyDefinitionRepository.UpdateAsync(dutyDefinition);

        unitOfWork.Complete();
    }
}

[AuditLog(
description: "Plantão atualizado.",
entityName: EntityNameConst.DUTY_DEFINITION,
eventName: EventNameConst.UPDATE,
key: nameof(UpdateDutyDefinitionCommand),
keyFields: nameof(Id))]
public class UpdateDutyDefinitionCommand : ICommand, IAuditableCommand
{
    [JsonIgnore]
    public Guid Id { get; private set; }

    public string Name { get => _name; init => _name = value.Trim(); }
    public bool IsCriticalCare { get; init; }
    public string? Description { get => _description; init => _description = value?.Trim(); }

    [JsonIgnore]
    public string? OldEntityJson { get; set; }

    public void SetId(Guid dutyId) => Id = dutyId;

    #region backing fields

    private string _name;
    private string? _description;

    #endregion
}
