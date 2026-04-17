using Branef.BRPlantao.Application.Duties.Services;
using Branef.BRPlantao.Domain.DutySchedules;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Duties.CommandHandlers;

public class UpdateDutyBlockedStatusCommandHandler(
    IDutyScheduleRepository dutyScheduleRepository,
    IFetchDutyContextService fetchDutyContextService,
    IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<UpdateDutyBlockedStatusCommand>
{
    private readonly IDutyScheduleRepository _dutyScheduleRepository = dutyScheduleRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;
    private readonly IFetchDutyContextService _fetchDutyContextService = fetchDutyContextService;

    public async Task HandleAsync(UpdateDutyBlockedStatusCommand command)
    {
        var commandData = await _fetchDutyContextService.ExecuteAsync(command.ScheduleId, command.Id);

        commandData.Duty.EnsureNotStarted(commandData.Shift.Hours.Start);

        command.OldEntityJson = JsonSerializerUtils.SerializeEntity(commandData.Duty);

        using var unitOfWork = _unitOfWorkFactory.Get(true);

        commandData.Duty.UpdateBlockedStatus(command.Blocked);

        await _dutyScheduleRepository.UpdateAsync(commandData.Schedule);

        unitOfWork.Complete();
    }
}

[AuditLog(
description: "Plantão bloqueado.",
entityName: EntityNameConst.DUTY,
eventName: EventNameConst.UPDATE,
key: nameof(UpdateDutyBlockedStatusCommand),
keyFields: nameof(Id))]
public record UpdateDutyBlockedStatusCommand : ICommand, IAuditableCommand
{
    [JsonIgnore]
    public Guid ScheduleId { get; private set; }

    [JsonIgnore]
    public Guid Id { get; private set; }

    public bool Blocked { get; init; }

    [JsonIgnore]
    public string? OldEntityJson { get; set; }

    public void SetIds(Guid scheduleId, Guid id) { ScheduleId = scheduleId; Id = id; }
}
