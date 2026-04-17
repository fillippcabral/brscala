using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using System.Linq.Expressions;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Shifts.CommandHandlers;

public class UpdateShiftCommandHandler(
    IInstitutionRepository institutionRepository,
    IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<UpdateShiftCommand>
{
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(UpdateShiftCommand command)
    {
        var institution = await FindInstitution(command.InstitutionId);

        var shift = institution.Shifts.FirstOrDefault(s => s.Id == command.Id)
             ?? throw new NotFoundException("UpdateShift", "Turno não encontrado.");

        command.OldEntityJson = JsonSerializerUtils.SerializeEntity(shift);

        shift.Update(command.Name, command.StartTime, command.EndTime, command.ColorHex);

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _institutionRepository.UpdateAsync(institution);
        unitOfWork.Complete();
    }

    private async Task<Institution> FindInstitution(Guid institutionId)
    {
        var includes = new List<Expression<Func<Institution, object>>>
        {
            i => i.Shifts
        };

        return await _institutionRepository.GetByAsync(i => i.Id == institutionId, includes)
            ?? throw new NotFoundException("InstitutionNotFound", "Instituição não encontrada.");
    }
}

[AuditLog(
description: "Turno atualizado.",
entityName: EntityNameConst.SHIFT,
eventName: EventNameConst.UPDATE,
key: nameof(RemoveShiftCommand),
keyFields: nameof(Id))]
public record UpdateShiftCommand : ICommand, IAuditableCommand
{
    [JsonIgnore]
    public Guid InstitutionId { get; set; }

    [JsonIgnore]
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ColorHex { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }

    [JsonIgnore]
    public string? OldEntityJson { get; set; }

    public void SetInstitutionId(Guid institutionId) => InstitutionId = institutionId;
    public void SetShiftId(Guid shiftId) => Id = shiftId;
}