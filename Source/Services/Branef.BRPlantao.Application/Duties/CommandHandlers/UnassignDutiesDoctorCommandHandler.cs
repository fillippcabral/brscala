using Branef.BRPlantao.Application.Duties.Services;
using Branef.BRPlantao.Domain.DutyRecurrences;
using Branef.BRPlantao.Domain.DutyRecurrences.Events;
using Branef.BRPlantao.Domain.DutySchedules;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Events;
using Conecti.Data;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Duties.CommandHandlers;

public class UnassignDutiesDoctorCommandHandler(
    IDutyScheduleRepository dutyScheduleRepository,
    IFetchDutyContextService fetchDutyContextService,
    IDutyRecurrenceRepository dutyRecurrenceRepository,
    IUnitOfWorkFactory unitOfWorkFactory,
    IEventBus eventBus) : ICommandHandler<UnassignDutiesDoctorCommand>
{
    private readonly IDutyScheduleRepository _dutyScheduleRepository = dutyScheduleRepository;
    private readonly IFetchDutyContextService _fetchDutyContextService = fetchDutyContextService;
    private readonly IDutyRecurrenceRepository _dutyRecurrenceRepository = dutyRecurrenceRepository;
    private readonly IEventBus _eventBus = eventBus;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(UnassignDutiesDoctorCommand command)
    {
        var commandData = await _fetchDutyContextService.ExecuteAsync(command.ScheduleId, command.Id);

        var recurrence = await _dutyRecurrenceRepository.GetAsyncById(command.DutyRecurrenceId)
            ?? throw new NotFoundException("DutyRecurrence.NotFound", "Recorrência do plantão não encontrada.");

        commandData.Duty.EnsureNotBlocked();

        commandData.Duty.EnsureNotStarted(commandData.Shift.Hours.Start);

        commandData.DutyDefinition.EnsureIsActive();

        command.OldEntityJson = JsonSerializerUtils.SerializeEntity(commandData.Duty);

        using var unitOfWork = _unitOfWorkFactory.Get(true);

        commandData.Duty.UnassignDoctor();

        recurrence.Cancel();

        await _dutyRecurrenceRepository.UpdateAsync(recurrence);
        await _dutyScheduleRepository.UpdateAsync(commandData.Schedule);

        unitOfWork.Complete();

        await _eventBus.PublishAsync(new DutyRecurrenceCanceledEvent(recurrence.Id, recurrence.SectorId));
    }
}

[AuditLog(
description: "Alocação de plantão em recorrência removida.",
entityName: EntityNameConst.DUTY,
eventName: EventNameConst.UPDATE,
key: nameof(UnassignDutiesDoctorCommand),
keyFields: nameof(Id))]
public record UnassignDutiesDoctorCommand : ICommand, IAuditableCommand
{
    [JsonIgnore]
    public Guid ScheduleId { get; private set; }

    [JsonIgnore]
    public Guid Id { get; private set; }

    public Guid DutyRecurrenceId { get; init; }

    [JsonIgnore]
    public string? OldEntityJson { get; set; }

    public void SetIds(Guid scheduleId, Guid id) { ScheduleId = scheduleId; Id = id; }
}
