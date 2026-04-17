using Branef.BRPlantao.Application.Duties.Services;
using Branef.BRPlantao.Domain.DutySchedules;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Duties.CommandHandlers;

public class UnassignDutyDoctorCommandHandler(
    IDutyScheduleRepository dutyScheduleRepository,
    IFetchDutyContextService fetchDutyContextService,
    IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<UnassignDutyDoctorCommand>
{
    private readonly IDutyScheduleRepository _dutyScheduleRepository = dutyScheduleRepository;
    private readonly IFetchDutyContextService _fetchDutyContextService = fetchDutyContextService;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(UnassignDutyDoctorCommand command)
    {
        var commandData = await _fetchDutyContextService.ExecuteAsync(command.ScheduleId, command.Id);

        commandData.DutyDefinition.EnsureIsActive();

        commandData.Duty.EnsureNotBlocked();

        commandData.Duty.EnsureNotStarted(commandData.Shift.Hours.Start);

        command.OldEntityJson = JsonSerializerUtils.SerializeEntity(commandData.Duty);

        using var unitOfWork = _unitOfWorkFactory.Get(true);

        commandData.Duty.UnassignDoctor();

        await _dutyScheduleRepository.UpdateAsync(commandData.Schedule);

        unitOfWork.Complete();
    }
}

[AuditLog(
description: "Alocação de plantão removida.",
entityName: EntityNameConst.DUTY,
eventName: EventNameConst.UPDATE,
key: nameof(UnassignDutyDoctorCommand),
keyFields: nameof(Id))]
public record UnassignDutyDoctorCommand : ICommand, IAuditableCommand
{
    [JsonIgnore]
    public Guid ScheduleId { get; init; }

    [JsonIgnore]
    public Guid Id { get; init; }

    [JsonIgnore]
    public string? OldEntityJson { get; set; }
}
