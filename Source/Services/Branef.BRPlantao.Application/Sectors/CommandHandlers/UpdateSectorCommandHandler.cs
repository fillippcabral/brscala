using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using System.Linq.Expressions;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Sectors.CommandHandlers;

public class UpdateSectorCommandHandler(
    IInstitutionRepository institutionRepository,
    IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<UpdateSectorCommand>
{
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(UpdateSectorCommand command)
    {
        var includes = new List<Expression<Func<Institution, object>>>
        {
            i => i.Sectors,
        };

        var institution = await _institutionRepository.GetByAsync(i => i.Id == command.InstitutionId, includes)
                ?? throw new NotFoundException("CreateSector", "Instituição não encontrada.");

        var sector = institution.Sectors.FirstOrDefault(s => s.Id == command.Id)
             ?? throw new NotFoundException("CreateSector", "Instituição não encontrada.");

        command.OldEntityJson = JsonSerializerUtils.SerializeEntity(sector);

        sector.Update(command.Name, command.IsCriticalCare, command.CategoryId);

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _institutionRepository.UpdateAsync(institution);
        unitOfWork.Complete();
        command.Id = command.Id;
    }
}


[AuditLog(
description: "Setor atualizado.",
entityName: EntityNameConst.SECTOR,
eventName: EventNameConst.UPDATE,
key: nameof(UpdateSectorCommand),
keyFields: nameof(Id))]
public record UpdateSectorCommand : ICommand, IAuditableCommand
{
    [JsonIgnore]
    public Guid Id { get; set; }
    [JsonIgnore]
    public Guid InstitutionId { get; set; }
    public string Name { get; set; }
    public int CategoryId { get; set; }
    public bool IsCriticalCare { get; set; }

    [JsonIgnore]
    public string? OldEntityJson { get; set; }

    public void SetInstitutionId(Guid institutionId) => InstitutionId = institutionId;
    public void SetSectorId(Guid sectorId) => Id = sectorId;
}
