using Branef.BRPlantao.Application.Duties.Services;
using Branef.BRPlantao.Domain.DutyRecurrences;
using Branef.BRPlantao.Domain.DutyRecurrences.Events;
using Branef.BRPlantao.Domain.DutySchedules;
using Branef.BRPlantao.Domain.DutySchedules.Entities.Services;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Events;
using Conecti.Data;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Duties.CommandHandlers;

public class UpdateDutyFixedAssignmentCommandHandler(
    IDutyScheduleRepository dutyScheduleRepository,
    IDutyRecurrenceRepository dutyRecurrenceRepository,
    IUnitOfWorkFactory unitOfWorkFactory,
    IHandleDutyConflictService handleDutyConflictService,
    IFetchDutyContextService fetchDutyContextExtension,
    IEventBus eventBus) : ICommandHandler<UpdateDutyFixedAssignmentCommand>
{
    private readonly IDutyScheduleRepository _dutyScheduleRepository = dutyScheduleRepository;
    private readonly IDutyRecurrenceRepository _dutyRecurrenceRepository = dutyRecurrenceRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;
    private readonly IHandleDutyConflictService _handleDutyConflictService = handleDutyConflictService;
    private readonly IFetchDutyContextService _fetchDutyContextExtension = fetchDutyContextExtension;
    private readonly IEventBus _eventBus = eventBus;

    public async Task HandleAsync(UpdateDutyFixedAssignmentCommand command)
    {
        var commandData = await _fetchDutyContextExtension.ExecuteAsync(command.ScheduleId, command.Id, command.UserDoctorId);

        var recurrence = await _dutyRecurrenceRepository.GetAsyncById(command.RecurrenceId)
            ?? throw new NotFoundException("Duty.RecurrenceNotFound", "Recorrência do plantão não encontrada.");

        var doctorSpecialtyIds = commandData.UserDoctor.ProfessionalRecords?.Select(dpr => dpr.SpecialtyId) ?? [];

        commandData.Duty.EnsureNotBlocked();

        commandData.Duty.EnsureNotStarted(commandData.Shift.Hours.Start);

        commandData.DutyDefinition.EnsureDoctorSpecialtyMatch(doctorSpecialtyIds);

        commandData.DutyDefinition.EnsureIsActive();

        recurrence.EnsureIsNotCanceled();

        await _handleDutyConflictService.ValidateDoctorAvailabilityAsync(
            commandData.DutyDefinition.InstitutionId,
            commandData.UserDoctor.Id,
            commandData.Duty.ExecutionDate,
            commandData.Shift.Hours,
            commandData.Duty.Id);

        command.OldEntityJson = JsonSerializerUtils.SerializeEntity(recurrence);

        using var unitOfWork = _unitOfWorkFactory.Get(true);

        recurrence.Update(command.UserDoctorId, command.RecurrenceEndDate, command.RecurrenceType);
        commandData.Duty.AssignFixedDoctor(command.UserDoctorId, recurrence.Id);

        await _dutyRecurrenceRepository.UpdateAsync(recurrence);
        await _dutyScheduleRepository.UpdateAsync(commandData.Schedule);

        unitOfWork.Complete();

        await _eventBus.PublishAsync(new DutyRecurrenceUpdatedEvent(recurrence.Id, recurrence.SectorId));
    }
}

[AuditLog(
description: "Plantão alocado a plantonista fixo atualizado.",
entityName: EntityNameConst.DUTY,
eventName: EventNameConst.UPDATE,
key: nameof(UpdateDutyFixedAssignmentCommand),
keyFields: nameof(Id))]
public record UpdateDutyFixedAssignmentCommand : ICommand, IAuditableCommand
{
    [JsonIgnore]
    public Guid ScheduleId { get; private set; }

    [JsonIgnore]
    public Guid Id { get; private set; }

    public Guid RecurrenceId { get; init; }
    public DateTime RecurrenceEndDate { get => _recurrenceEndDate; init => _recurrenceEndDate = value.Date; }
    public string UserDoctorId { get => _userDoctorId; init => _userDoctorId = value.Trim(); }
    public RecurrenceTypeEnum RecurrenceType { get; init; }

    [JsonIgnore]
    public string? OldEntityJson { get; set; }

    public void SetIds(Guid scheduleId, Guid id) { ScheduleId = scheduleId; Id = id; }

    #region backing fields

    private string _userDoctorId;
    private DateTime _recurrenceEndDate;

    #endregion
}
