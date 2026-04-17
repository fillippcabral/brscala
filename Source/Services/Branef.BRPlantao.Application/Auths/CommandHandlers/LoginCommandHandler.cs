using Branef.BRPlantao.Application.Auths.Commands;
using Branef.BRPlantao.Application.Auths.Extensions;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.Integration.Keycloak.Services;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;

namespace Branef.BRPlantao.Application.Auths.CommandHandlers;

public class LoginCommandHandler(
    ISessiongKeycloakService loginKeycloakService,
    IUserRepository userRepository,
    IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<LoginUserCommand>
{
    private readonly ISessiongKeycloakService _loginKeycloakService = loginKeycloakService;
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(LoginUserCommand command)
    {
        var userType = command.ApplicationType.ToUserTypeEnum();

        var user = await _userRepository.GetAsyncBy<User>(u => u.Email == command.Email && u.UserType == userType && !u.DeletedOn.HasValue)
            ?? throw new NotFoundException("LoginUser", "Usuário não encontrado");

        if (user.UserType != command.ApplicationType.ToUserTypeEnum())
        {
            throw new BusinessException("LoginUser", "Tipo de usuário inválido para esta aplicação.");
        }

        if (!user.Active)
        {
            throw new BusinessException("LoginUser", "Usuário inválido.");
        }

        await LoginUser(user, command);

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _userRepository.UpdateAsync(user);
        unitOfWork.Complete();
    }

    private async Task<SessiongKeycloakResponse> LoginKeycloak(LoginUserCommand command)
    {
        var keycloakRequest = new LoginKeycloakRequest
        {
            Username = command.Email,
            Password = command.Password
        };

        return await _loginKeycloakService.LoginAsync(keycloakRequest);
    }

    private async Task<User> LoginUser(User user, LoginUserCommand command)
    {
        command.Id = user.Id;
        command.Name = user.Name;
        command.Email = user.Email;
        command.Active = user.Active;
        command.IsFirstAccess = user.IsFirstAccess;
        command.EmailVerified = user.EmailVerified;
        command.UserType = user.UserType;
        command.ProfilePictureUrl = user.ProfilePictureUrl;

        if (user.UserType == UserTypeEnum.Doctor)
        {
            if (!user.EmailVerified)
                throw new BusinessException("LoginUser", "Necessário verificar o email para acessar.");

            if (user.IsFirstAccess)
                user.SetIsFirstAccess();
        }
        else if (user.IsFirstAccess)
        {
            return user;
        }

        var keycloakResponse = await LoginKeycloak(command);

        if (keycloakResponse is not null)
        {
            command.ExpiresIn = DateTime.UtcNow.AddSeconds(keycloakResponse.ExpiresIn);
            command.AccessToken = keycloakResponse.AccessToken;
            command.RefreshToken = keycloakResponse.RefreshToken;
            command.SessionId = keycloakResponse.SessionState;
        }

        user.SetLastLogin();
        return user;
    }
}