using Branef.BRPlantao.Domain.DutyDefinitions;
using Branef.BRPlantao.Domain.DutyDefinitions.Enums;
using Branef.BRPlantao.Domain.DutyDefinitions.Events;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.MedicalSpecialty;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils.Extensions;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Events;
using Conecti.Data;
using System.Linq.Expressions;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.DutyDefinitions.CommandHandlers;

public class CreateDutyDefinitionCommandHandler(
    IUnitOfWorkFactory unitOfWorkFactory,
    IInstitutionRepository institutionRepository,
    IDutyDefinitionRepository dutyDefinitionRepository,
    IMedicalSpecialtyRepository medicalSpecialtyRepository,
    IEventBus eventBus) : ICommandHandler<CreateDutyDefinitionCommand>
{
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;
    private readonly IDutyDefinitionRepository _dutyDefinitionRepository = dutyDefinitionRepository;
    private readonly IMedicalSpecialtyRepository _medicalSpecialtyRepository = medicalSpecialtyRepository;
    private readonly IEventBus _eventBus = eventBus;

    public async Task HandleAsync(CreateDutyDefinitionCommand command)
    {
        var includes = new List<Expression<Func<Institution, object>>>
        {
            i => i.Sectors,
            i => i.Shifts,
        };

        var institution = await _institutionRepository.GetByAsync(i => i.Id == command.InstitutionId, includes)
            ?? throw new NotFoundException("Institution", "Instituição não encontrada.");

        var sameSectorDutyDefinitions = await _dutyDefinitionRepository.GetActiveDefinitionsAsyncBySectorId(command.SectorId);

        if (sameSectorDutyDefinitions.Any(dd => StringExtensions.EqualsIgnoreCaseAndAccent(dd.Name, command.Name)))
            throw new BusinessException("DutyDefinition.SameNameExists", "Já existe um plantão com o mesmo nome neste setor.");

        if (command.HasSpecialty)
        {
            var medicalSpecialty = await _medicalSpecialtyRepository.GetAsyncBy(ms => ms.Id == command.SpecialtyId && ms.DeletedOn == null)
                ?? throw new NotFoundException("DutyDefinition.MedicalSpecialty", "Especialidade médica não encontrada.");
        }

        institution.GetSectorByIdOrThrow(command.SectorId);

        var shift = institution.GetShiftIdOrThrow(command.ShiftId);

        var daysToProcess = command.Days.Count > 0 ? command.Days : [null];

        var eventsToPublish = new List<DutyDefinitionCreatedEvent>();

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);

        foreach (var day in daysToProcess)
        {
            DutyDefinition dutyDefinition = new(command.Name,
                                                command.Value,
                                                command.IsCriticalCare,
                                                command.Type,
                                                command.InstitutionId,
                                                command.SpecialtyId,
                                                command.ShiftId,
                                                command.SectorId,
                                                command.Description,
                                                day,
                                                command.ScheduledDate);

            await _dutyDefinitionRepository.AddAsync(dutyDefinition);

            eventsToPublish.Add(new DutyDefinitionCreatedEvent(dutyDefinition.Id, command.SectorId));
        }

        unitOfWork.Complete();

        foreach (var @event in eventsToPublish)
            await _eventBus.PublishAsync(@event);
    }
}

[AuditLog(
description: "Plantão criado.",
entityName: EntityNameConst.DUTY_DEFINITION,
eventName: EventNameConst.CREATE,
key: nameof(CreateDutyDefinitionCommand),
keyFields: nameof(Id))]
public class CreateDutyDefinitionCommand : ICommand
{
    [JsonIgnore]
    public Guid InstitutionId { get; private set; }

    [JsonIgnore]
    public Guid? Id { get; set; }

    public Guid SectorId { get; init; }
    public Guid ShiftId { get; init; }
    public bool HasSpecialty { get; set; } = false;
    public string Name { get => _name; init => _name = value.Trim(); }
    public int? SpecialtyId { get; set; }

    public decimal Value { get; init; }
    public DutyDefinitionTypeEnum Type { get; init; }
    public bool IsCriticalCare { get; init; }
    public string? Description { get => _description; init => _description = value?.Trim(); }

    public ICollection<DayOfWeek?> Days { get; init; } = [];
    public DateTime? ScheduledDate { get => _scheduledDate; init => _scheduledDate = value?.Date; }

    public void SetInstitutionId(Guid institutionId) => (InstitutionId) = (institutionId);

    #region backing fields

    private string _name;
    private string? _description;
    private DateTime? _scheduledDate;

    #endregion
}
