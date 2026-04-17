using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.Integration.Keycloak.Services;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Commands;

namespace Branef.BRPlantao.Application.Auths.CommandHandlers;

public class SetUserApplicationTypeCommandHandler(
    IUpdateUserAttributesKeycloakService updateUserAttributesKeycloakService,
    ISearchUserKeycloakByEmailService searchUserKeycloakByEmailService,
    IUserRepository userRepository) : ICommandHandler<SetUserApplicationTypeCommand>
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IUpdateUserAttributesKeycloakService _updateUserAttributesKeycloakService = updateUserAttributesKeycloakService;
    private readonly ISearchUserKeycloakByEmailService _searchUserKeycloakByEmailService = searchUserKeycloakByEmailService;

    public async Task HandleAsync(SetUserApplicationTypeCommand command)
    {
        if (command.ApplicationType is not ApplicationTypeEnum.BackOffice)
        {
            throw new BusinessException("SetUserApplicationType", "Não é possível alterar o user-application-type");
        }

        var user = await _userRepository.GetUserByEmail(command.Email)
            ?? throw new NotFoundException("SetUserApplicationType", "Usuario nao encontrado");

        var keycloakUser = await _searchUserKeycloakByEmailService.SearchUserByEmailAsync(new SearchUserKeycloakByEmailQuery { Email = command.Email })
            ?? throw new NotFoundException("SetUserApplicationType", "Usuario nao encontrado no Keycloak.");

        var userType = user.UserType switch
        {
            UserTypeEnum.BackOffice => "backoffice",
            UserTypeEnum.Institution => "institution",
            UserTypeEnum.Doctor => "doctor",
            _ => "doctor"
        };

        var attributes = new Dictionary<string, string[]>
        {
            { "user_application_type", new[] { userType } }
        };

        await _updateUserAttributesKeycloakService.UpdateAttributesAsync(keycloakUser.Id, attributes);
    }
}

public record SetUserApplicationTypeRequest
{
    public string Email { get; set; } = string.Empty;
}

public record SetUserApplicationTypeCommand : ICommand
{
    public string Email { get; set; } = string.Empty;
    public ApplicationTypeEnum ApplicationType { get; set; }
}
