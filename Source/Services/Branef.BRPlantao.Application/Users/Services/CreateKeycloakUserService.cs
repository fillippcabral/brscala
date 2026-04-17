using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.Integration.Keycloak.Services;

namespace Branef.BRPlantao.Application.Users.Services;

public interface ICreateKeycloakUserService
{
    Task<string> CreateKeycloakUser(string name, string email, string password, UserTypeEnum userType);
}

public class CreateKeycloakUserService(
    ICreateUserKeycloakService createUserKeycloakService,
    ISearchUserKeycloakByEmailService searchUserKeycloakByEmailService) : ICreateKeycloakUserService
{
    private readonly ICreateUserKeycloakService _createUserKeycloakService = createUserKeycloakService;
    private readonly ISearchUserKeycloakByEmailService _searchUserKeycloakByEmailService = searchUserKeycloakByEmailService;

    public async Task<string> CreateKeycloakUser(string name, string email, string password, UserTypeEnum userType)
    {
        var result = await _searchUserKeycloakByEmailService.SearchUserByEmailAsync(new SearchUserKeycloakByEmailQuery { Email = email });

        if (result is not null)
        {
            return result.Id;
        }

        var nameParts = name.Split(' ', 2);
        var firstName = nameParts[0];
        var lastName = nameParts.Length > 1 ? nameParts[1] : "";
        string type = userType == UserTypeEnum.BackOffice ? "backoffice" : userType == UserTypeEnum.Institution ? "institution" : "doctor";

        var request = new CreateUserKeycloakRequest()
        {
            Username = email,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            EmailVerified = false,
            Password = password,
            Attributes = new Dictionary<string, string[]>
            {
                { "user_application_type", new string[] { type } }
            },
        };

        var keycloakUserId = await _createUserKeycloakService.CreateAsync(request);

        return keycloakUserId;
    }
}
