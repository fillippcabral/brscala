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

public class ActivateInstitutionCommandHandler : ICommandHandler<ActivateInstitutionCommand>
{
    private readonly IInstitutionRepository _institutionRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory;

    public ActivateInstitutionCommandHandler(
        IInstitutionRepository institutionRepository,
        IUnitOfWorkFactory unitOfWorkFactory)
    {
        _institutionRepository = institutionRepository;
        _unitOfWorkFactory = unitOfWorkFactory;
    }

    public async Task HandleAsync(ActivateInstitutionCommand command)
    {
        var institution = await GetInstitutionAsync(command.Id);

        ValidateInstitutionStateChange(institution, command.Active);

        if (ShouldValidateUnits(institution, command.Active))
        {
            await ValidateHeadInstitutionHasUnitsAsync(command.Id);
        }

        command.OldEntityJson = JsonSerializerUtils.SerializeEntity(institution);

        UpdateInstitutionStatus(institution, command.Active);

        using var unitOfWork = _unitOfWorkFactory.Get(true);
        await _institutionRepository.UpdateAsync(institution);
        unitOfWork.Complete();
    }

    private async Task<Institution> GetInstitutionAsync(Guid institutionId)
    {
        var headInstitution = await _institutionRepository.GetHeadInstitutionByAsync(
            i => i.Id == institutionId,
            [i => i.Members, i => i.Sectors, i => i.Groups, i => i.Shifts, i => i.Unities]);

        if (headInstitution is not null)
            return headInstitution;

        return await _institutionRepository.GetByAsync(
            i => i.Id == institutionId,
            [i => i.Members, i => i.Sectors, i => i.Groups, i => i.Shifts])
            ?? throw new NotFoundException(nameof(ActivateInstitutionCommandHandler), "Instituição não encontrada.");
    }

    private static void ValidateInstitutionStateChange(Institution institution, bool targetState)
    {
        if (institution.Active == targetState)
        {
            var currentState = targetState ? "ativa" : "inativa";
            throw new BusinessException(nameof(ActivateInstitutionCommandHandler), $"Instituição já está {currentState}.");
        }
    }

    private static bool ShouldValidateUnits(Institution institution, bool targetState)
        => institution.ManagementType == ManagementTypeEnum.Head && targetState;

    private async Task ValidateHeadInstitutionHasUnitsAsync(Guid institutionId)
    {
        var units = await _institutionRepository.GetUnitsByParentInstitutionIdAsync(institutionId);

        if (!units.Any())
        {
            throw new BusinessException(nameof(ActivateInstitutionCommandHandler),"Necessário adicionar pelo menos uma unidade para ativar a instituição.");
        }
    }

    private static void UpdateInstitutionStatus(Institution institution, bool activate)
    {
        if (activate)
        {
            institution.Activate();
        }
        else
        {
            institution.Deactivate();
        }
    }
}

public record ActivateInstitutionRequest(bool Active);

[AuditLog(
description: "Instituição ativada.",
entityName: EntityNameConst.INSTITUTION,
eventName: EventNameConst.UPDATE,
key: nameof(ActivateInstitutionCommand),
keyFields: nameof(Id))]
public record ActivateInstitutionCommand : ICommand, IAuditableCommand
{
    [JsonIgnore]
    public Guid Id { get; init; }

    public bool Active { get; init; }

    [JsonIgnore]
    public string? OldEntityJson { get; set; }
}