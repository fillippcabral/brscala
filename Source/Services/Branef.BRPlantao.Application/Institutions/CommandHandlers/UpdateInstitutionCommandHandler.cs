using Branef.BRPlantao.Application.Institutions.Services;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Institutions.Enums;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Institutions.CommandHandlers;

public class UpdateInstitutionCommandHandler(
    IInstitutionRepository institutionRepository,
    IUnitOfWorkFactory unitOfWorkFactory,
    IValidateCNPJService validateCNPJService) : ICommandHandler<UpdateInstitutionCommand>
{
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;
    private readonly IValidateCNPJService _validateCNPJService = validateCNPJService;

    public async Task HandleAsync(UpdateInstitutionCommand command)
    {
        if (command.Id == null || command.Id == Guid.Empty)
            throw new BusinessException("UpdateInstitution", "Id da instituição é obrigatório.");

        var institution = await _institutionRepository.GetByAsync(
            i => i.Id == command.Id.Value,
            [i => i.Members, i => i.Sectors, i => i.Groups, i => i.Shifts])
            ?? throw new NotFoundException("UpdateInstitution", "Instituição não encontrada.");

        await _validateCNPJService.ValidateCNPJNotExistsAsync(command.CNPJ, command.Id!.Value);

        institution.Update(command.Name);

        if (command.Address is not null)
        {
            institution.UpdateAddress(
                command.Address.StateId,
                command.Address.CityId,
                command.Address.Zipcode,
                command.Address.Street,
                command.Address.Neighborhood,
                command.Address.Number,
                command.Address.Complement);
        }

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _institutionRepository.UpdateAsync(institution);
        unitOfWork.Complete();
    }
}

[AuditLog(
description: "Instituição atualizada.",
entityName: EntityNameConst.INSTITUTION,
eventName: EventNameConst.UPDATE,
key: nameof(UpdateInstitutionCommand),
keyFields: nameof(Id))]
public class UpdateInstitutionCommand : ICommand, IAuditableCommand
{
    [JsonIgnore]
    public Guid? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? CNPJ { get; set; } = string.Empty;
    public PublicBondEnum? PublicBond { get; set; }
    public UpdateInstitutionAddressCommand? Address { get; set; }

    [JsonIgnore]
    public string? OldEntityJson { get; set; }

    public void SetId(Guid id) => Id = id;
}

public class UpdateInstitutionAddressCommand
{
    public int? StateId { get; set; }
    public int? CityId { get; set; }
    public string? Zipcode { get; set; } = string.Empty;
    public string? Street { get; set; } = string.Empty;
    public string? Neighborhood { get; set; } = string.Empty;
    public string? Complement { get; set; } = string.Empty;
    public int? Number { get; set; }
}