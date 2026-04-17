using Branef.BRPlantao.Domain.DutySchedules.Services;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Commands;
using System.Linq.Expressions;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.DutySchedules.CommandHandlers;

public class CreateDutyScheduleCommandHandler(
    IInstitutionRepository institutionRepository,
    IGenerateDutyScheduleService generateDutyScheduleService) : ICommandHandler<CreateDutyScheduleCommand>
{
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;
    private readonly IGenerateDutyScheduleService _generateDutyScheduleService = generateDutyScheduleService;

    public async Task HandleAsync(CreateDutyScheduleCommand command)
    {
        var includes = new List<Expression<Func<Institution, object>>> { i => i.Sectors };

        var institution = await _institutionRepository.GetByAsync(i => i.Id == command.InstitutionId && i.DeletedOn == null, includes)
            ?? throw new NotFoundException("Institution.NotFound", "Instituição não encontrada.");

        var sector = institution.GetSectorByIdOrThrow(command.SectorId);

        var schedule =  await _generateDutyScheduleService.ExecuteAsync(institution.Id, sector.Id, command.Month, command.Year);
        command.Id = schedule.Id;
    }
}

[AuditLog(
description: "Escala criada.",
entityName: EntityNameConst.DUTY_SCHEDULE,
eventName: EventNameConst.CREATE,
key: nameof(CreateDutyScheduleCommand),
keyFields: nameof(Id))]
public record CreateDutyScheduleCommand : ICommand
{
    [JsonIgnore]
    public Guid InstitutionId { get; private set; }

    [JsonIgnore]
    public Guid? Id { get; set; }

    public Guid SectorId { get; init; }
    public int Month { get; init; }
    public int Year { get; init; }

    public void SetInstitutionId(Guid institutionId) => (InstitutionId) = (institutionId);
}
