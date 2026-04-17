using Branef.BRPlantao.Application.Shifts.CommandHandlers;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using DocumentFormat.OpenXml.Office2010.Excel;
using System.Linq.Expressions;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Sectors.CommandHandlers;

public class CreateSectorCommandHandler(
    IInstitutionRepository institutionRepository,
    IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<CreateSectorCommand>
{
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(CreateSectorCommand command)
    {
        var includes = new List<Expression<Func<Institution, object>>>
        {
            i => i.Sectors,
        };

        var institution = await _institutionRepository.GetByAsync(i => i.Id == command.InstitutionId, includes)
                ?? throw new NotFoundException("CreateSector", "Instituição não encontrada.");

        institution.CreateSector(command.Name, command.CategoryId, command.IsCriticalCare);

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _institutionRepository.UpdateAsync(institution);
        unitOfWork.Complete();
        command.Id = command.Id;
    }
}

[AuditLog(
description: "Setor criado.",
entityName: EntityNameConst.SECTOR,
eventName: EventNameConst.CREATE,
key: nameof(CreateSectorCommand),
keyFields: nameof(Id))]
public record CreateSectorCommand : ICommand 
{
    [JsonIgnore]
    public Guid InstitutionId { get; set; }

    [JsonIgnore]
    public Guid? Id { get; set; }

    public string Name { get; set; }
    public int CategoryId { get; set; }
    public bool IsCriticalCare { get; set; }
    public void SetInstitutionId(Guid institutionId) => InstitutionId = institutionId;
}
