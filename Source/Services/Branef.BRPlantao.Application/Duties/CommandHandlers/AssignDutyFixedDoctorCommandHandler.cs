using Branef.BRPlantao.Application.Duties.Services;
using Branef.BRPlantao.Domain.DutyAnnouncements.Events;
using Branef.BRPlantao.Domain.DutyRecurrences;
using Branef.BRPlantao.Domain.DutyRecurrences.Events;
using Branef.BRPlantao.Domain.DutySchedules;
using Branef.BRPlantao.Domain.DutySchedules.Entities.Services;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Institutions.Entities;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Events;
using Conecti.Data;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Duties.CommandHandlers;

public class AssignDutyFixedDoctorCommandHandler(
    IDutyScheduleRepository dutyScheduleRepository,
    IInstitutionRepository institutionRepository,
    IDutyRecurrenceRepository dutyRecurrenceRepository,
    IUnitOfWorkFactory unitOfWorkFactory,
    IHandleDutyConflictService handleDutyConflictService,
    IFetchDutyContextService fetchDutyContextExtension,
    IEventBus eventBus) : ICommandHandler<AssignDutyFixedDoctorCommand>
{
    private readonly IDutyScheduleRepository _dutyScheduleRepository = dutyScheduleRepository;
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;
    private readonly IDutyRecurrenceRepository _dutyRecurrenceRepository = dutyRecurrenceRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;
    private readonly IHandleDutyConflictService _handleDutyConflictService = handleDutyConflictService;
    private readonly IFetchDutyContextService _fetchDutyContextExtension = fetchDutyContextExtension;
    private readonly IEventBus _eventBus = eventBus;

    public async Task HandleAsync(AssignDutyFixedDoctorCommand command)
    {
        var commandData = await _fetchDutyContextExtension.ExecuteAsync(command.ScheduleId, command.Id, command.UserDoctorId);

        var sector = await _institutionRepository.GetEntityAsync<Sector>(s => s.Id == commandData.DutyDefinition.SectorId)
            ?? throw new NotFoundException("Sector.NotFound", "Setor não encontrado.");

        var doctorSpecialtyIds = commandData.UserDoctor.ProfessionalRecords?.Select(dpr => dpr.SpecialtyId) ?? [];

        commandData.Duty.EnsureNotBlocked();
        commandData.Duty.EnsureNotStarted(commandData.Shift.Hours.Start);
        
        commandData.DutyDefinition.EnsureDoctorSpecialtyMatch(doctorSpecialtyIds);

        commandData.DutyDefinition.EnsureIsActive();

        await _handleDutyConflictService.ValidateDoctorAvailabilityAsync(
            commandData.DutyDefinition.InstitutionId,
            commandData.UserDoctor.Id,
            commandData.Duty.ExecutionDate,
            commandData.Shift.Hours,
            commandData.Duty.Id);

        command.OldEntityJson = JsonSerializerUtils.SerializeEntity(commandData.Duty);

        DutyRecurrence recurrence = new(command.UserDoctorId,
                                        commandData.DutyDefinition.Id,
                                        sector.Id,
                                        commandData.Duty.ExecutionDate,
                                        command.RecurrenceEndDate,
                                        command.RecurrenceType);

        using var unitOfWork = _unitOfWorkFactory.Get(true);

        commandData.Duty.AssignFixedDoctor(command.UserDoctorId, recurrence.Id);
        await _dutyRecurrenceRepository.AddAsync(recurrence);
        await _dutyScheduleRepository.UpdateAsync(commandData.Schedule);

        unitOfWork.Complete();

        await _eventBus.PublishAsync(new DutyRecurrenceCreatedEvent(recurrence.Id, recurrence.SectorId));
        await _eventBus.PublishAsync(new DutyAnnoucentmentClosedEvent(commandData.Duty.Id));
    }
}

[AuditLog(
description: "Plantão alocado a plantonista fixo.",
entityName: EntityNameConst.DUTY,
eventName: EventNameConst.UPDATE,
key: nameof(AssignDutyFixedDoctorCommand),
keyFields: nameof(Id))]
public record AssignDutyFixedDoctorCommand : ICommand, IAuditableCommand
{
    [JsonIgnore]
    public Guid ScheduleId { get; private set; }

    [JsonIgnore]
    public Guid Id { get; private set; }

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
