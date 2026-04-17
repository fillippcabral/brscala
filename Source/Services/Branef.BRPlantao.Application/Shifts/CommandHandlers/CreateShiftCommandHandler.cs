using Branef.BRPlantao.Application.UserDoctors.CommandHandlers;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using DocumentFormat.OpenXml.Office2010.Excel;
using System.Linq.Expressions;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Shifts.CommandHandlers;

public class CreateShiftCommandHandler(
    IInstitutionRepository institutionRepository,
    IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<CreateShiftCommand>
{
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(CreateShiftCommand command)
    {
        var institution = await FindInstitution(command.InstitutionId);

        var shift = institution.CreateShift(command.Name, command.StartTime, command.EndTime, command.ColorHex);

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _institutionRepository.UpdateAsync(institution);
        unitOfWork.Complete();

        command.Id = shift.Id;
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
description: "Turno criado.",
entityName: EntityNameConst.SHIFT,
eventName: EventNameConst.CREATE,
key: nameof(CreateShiftCommand),
keyFields: nameof(Id))]
public record CreateShiftCommand : ICommand
{
    [JsonIgnore]
    public Guid InstitutionId { get; set; }

    [JsonIgnore]
    public Guid? Id { get; set; }
    public string Name { get; set; }
    public string ColorHex { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }

    public void SetInstitutionId(Guid institutionId) => InstitutionId = institutionId;
}