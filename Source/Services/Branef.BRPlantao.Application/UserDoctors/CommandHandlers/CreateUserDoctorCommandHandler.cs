using Branef.BRPlantao.Application.Auths.Requests;
using Branef.BRPlantao.Application.Users.Services;
using Branef.BRPlantao.Domain.Users.DTOs;
using Branef.BRPlantao.Domain.Users.Enums;
using Conecti.Cqrs.Commands;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.UserDoctors.CommandHandlers;

public class CreateUserDoctorCommandHandler(IServiceScopeFactory serviceScopeFactory) : ICommandHandler<CreateDoctorUserCommand>
{
    private readonly IServiceScopeFactory _serviceScopeFactory = serviceScopeFactory;

    public async Task HandleAsync(CreateDoctorUserCommand command)
    {
        using var scope = _serviceScopeFactory.CreateScope();
        var createUserService = scope.ServiceProvider.GetRequiredService<ICreateUserService>();

        var createUserDTO = new CreateUserDTO
        {
            Name = command.Name,
            Email = command.Email,
            Phone = command.Phone,
            CRM = command.CRM,
            CPF = command.CPF,
            StateId = command.StateId,
            CityId = command.CityId,
            Password = command.Password
        };

        var userDoctor = await createUserService.CreateUserAsync(createUserDTO, UserTypeEnum.Doctor);
        command.Id = userDoctor.Id;
    }
}

public record CreateDoctorUserCommand : BaseAuthRequest, ICommand
{
    [JsonIgnore]
    public string? Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
    public string CRM { get; set; } = string.Empty;
    public string CPF { get; set; } = string.Empty;
    public int StateId { get; set; }
    public int CityId { get; set; }
}