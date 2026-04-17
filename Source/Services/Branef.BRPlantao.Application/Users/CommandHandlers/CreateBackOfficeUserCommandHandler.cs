using Branef.BRPlantao.Application.Users.Services;
using Branef.BRPlantao.Domain.Users.DTOs;
using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Conecti.Cqrs.Commands;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.Users.CommandHandlers;

public class CreateBackOfficeUserCommandHandler(ICreateUserService createUserService) : ICommandHandler<CreateBackOfficeUserCommand>
{
    private readonly ICreateUserService _createUserService = createUserService;

    public async Task HandleAsync(CreateBackOfficeUserCommand command)
    {
        var createUserDTO = new CreateUserDTO
        {
            Name = command.Name,
            Email = command.Email,
            Phone = command.Phone,
            IsAdmin = command.IsAdmin
        };

        await _createUserService.CreateUserAsync(createUserDTO, UserTypeEnum.BackOffice);
    }
}

[AuditLog(
description: "Usuário backoffice criado.",
entityName: EntityNameConst.USER,
eventName: EventNameConst.CREATE,
key: nameof(CreateBackOfficeUserCommand),
keyFields: nameof(Id))]
public record CreateBackOfficeUserCommand : ICommand
{
    [JsonIgnore]
    public string? Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public bool IsAdmin { get; set; }
}