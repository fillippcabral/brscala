using Branef.BRPlantao.Application.Duties.Services;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Conecti.Cqrs.Commands;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Duties.CommandHandlers;

public class AssignDutyByDayDoctorCommandHandler(IAssignDutyByDayDoctorService assignDutyByDayDoctorService) : ICommandHandler<AssignDutyByDayDoctorCommand>
{
    private readonly IAssignDutyByDayDoctorService _assignDutyByDayDoctorService = assignDutyByDayDoctorService;

    public async Task HandleAsync(AssignDutyByDayDoctorCommand command)
    {
        await _assignDutyByDayDoctorService.ExecuteAsync(command.ScheduleId, command.Id, command.UserDoctorId);
    }
}

[AuditLog(
description: "Plantão alocado a plantonista diarista.",
entityName: EntityNameConst.DUTY,
eventName: EventNameConst.UPDATE,
key: nameof(AssignDutyByDayDoctorCommand),
keyFields: nameof(Id))]
public record AssignDutyByDayDoctorCommand : ICommand
{
    [JsonIgnore]
    public Guid ScheduleId { get; private set; }

    [JsonIgnore]
    public Guid Id { get; private set; }

    public string UserDoctorId { get => _userDoctorId; init => _userDoctorId = value.Trim(); }

    public void SetIds(Guid scheduleId, Guid id) { ScheduleId = scheduleId; Id = id; }

    #region backing fields

    private string _userDoctorId = string.Empty;

    #endregion backing fields
}
