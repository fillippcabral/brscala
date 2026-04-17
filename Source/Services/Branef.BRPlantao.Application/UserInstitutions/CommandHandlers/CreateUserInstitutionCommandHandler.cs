using Branef.BRPlantao.Application.Users.Services;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Institutions.Events;
using Branef.BRPlantao.Domain.Users.DTOs;
using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Events;
using System.Linq.Expressions;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.UserInstitutions.CommandHandlers;

public class CreateUserInstitutionCommandHandler(
    ICreateUserService createUserService, 
    IEventBus eventBus,
    IInstitutionRepository institutionRepository) : ICommandHandler<CreateUserInstitutionCommand>
{
    private readonly ICreateUserService _createUserService = createUserService;
    private readonly IEventBus _eventBus = eventBus;
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;

    public async Task HandleAsync(CreateUserInstitutionCommand command)
    {
        var institution = await _institutionRepository.GetAsyncById(command.InstitutionId)
            ?? throw new BusinessException("CreateUserInstitution", "Instituição não encontrada.");

        if (command.UnitIds is not null && command.UnitIds.Any())
        {
            foreach (var unitId in command.UnitIds)
            {
                var unitInstitution = await _institutionRepository.GetUnitInstitutionByAsync(i => i.Id == unitId && i.ParentInstitutionId == command.InstitutionId)
                    ?? throw new BusinessException("CreateUserInstitution", "Instituição não encontrada para as unidades informadas.");
            }
        }

        var createUserDTO = new CreateUserDTO
        {
            Name = command.Name,
            Email = command.Email,
            Phone = command.Phone,
            CPF = command.CPF,
            IsResponsible = command.IsResponsible,
            InstitutionId = command.InstitutionId,
        };

        var userInstitution = await _createUserService.CreateUserAsync(createUserDTO, UserTypeEnum.Institution);
        command.Id = userInstitution.Id;

        if (command.UnitIds?.Any() == true)
        {
            await _eventBus.PublishAsync(new UnitUserCreatedDomainEvent(userInstitution.Id, command.InstitutionId, command.UnitIds));
        }
    }
}

[AuditLog(
description: "Usuário de instituição criado.",
entityName: EntityNameConst.USER_INSTITUION,
eventName: EventNameConst.CREATE,
key: nameof(CreateUserInstitutionCommand),
keyFields: nameof(Id))]
public record CreateUserInstitutionCommand : ICommand
{
    [JsonIgnore]
    public string? Id { get; set; }

    [JsonIgnore]
    public Guid InstitutionId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? CPF { get; set; }
    public bool? IsResponsible { get; set; } = false;

    public IEnumerable<Guid>? UnitIds { get; set; } = [];
}