using Branef.BRPlantao.Application.DutyRecurrences.EventHandlers;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Institutions.Events;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Events;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Application.Institutions.EventHandlers;

[AuditLog(
description: "Usuário adicionado em uma instituição.",
entityName: EntityNameConst.USER_INSTITUION,
eventName: EventNameConst.UPDATE,
key: nameof(DutyRecurrenceUpdatedEventHandler))]
public class UnitInstitutionUserCreatedDomainEventHandler(IInstitutionRepository institutionRepository) : IEventHandler<UnitUserCreatedDomainEvent>
{
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;

    public async Task HandleAsync(UnitUserCreatedDomainEvent @event)
    {
        if (@event.UnitIds is null || !@event.UnitIds.Any())
        {
            throw new BusinessException("UnitUserCreated", "Necessário informar unidades.");
        }

        var institution = await _institutionRepository.GetByAsync(
            i => i.Id == @event.InstitutionId,
            new List<Expression<Func<Institution, object>>> { i => i.Members }
        ) ?? throw new BusinessException("UnitUserCreated", "Instituição não encontrada para as unidades informadas.");

        foreach (var unitId in @event.UnitIds)
        {
            var unitInstitution = await _institutionRepository.GetUnitInstitutionByAsync(i => i.Id == unitId)
                ?? throw new BusinessException("UnitUserCreated", "Unidade não encontrada.");

            var member = new Member(unitId, @event.UserId, false, @event.InstitutionId);
            institution.AddMember(member);
            await _institutionRepository.UpdateAsync(institution);
        }
    }
}