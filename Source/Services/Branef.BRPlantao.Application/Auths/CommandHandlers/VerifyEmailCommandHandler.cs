using Branef.BRPlantao.Application.Auths.Requests;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Integration.Keycloak.Services;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;

namespace Branef.BRPlantao.Application.Auths.CommandHandlers; 

public class VerifyEmailCommandHandler(
    IUserRepository userRepository,
    ISearchUserKeycloakByEmailService searchUserKeycloakByEmailService,
    ICompactTokenGenerator compactTokenGenerator,
    IVerifyUserEmailKeycloakService verifyUserEmailKeycloak,
    IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<VerifyEmailCommand>
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly ICompactTokenGenerator _compactTokenGenerator = compactTokenGenerator;
    private readonly ISearchUserKeycloakByEmailService _searchUserKeycloakByEmailService = searchUserKeycloakByEmailService;
    private readonly IVerifyUserEmailKeycloakService _verifyUserEmailKeycloak = verifyUserEmailKeycloak;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(VerifyEmailCommand command)
    {
        if (string.IsNullOrEmpty(command.Token))
            throw new BusinessException("VerifyEmail", "Token inválido.");

        var (email, id) = _compactTokenGenerator.Read(command.Token);

        var user = await _userRepository.GetAsyncById(id)
            ?? throw new NotFoundException("VerifyEmail", "Usuário não encontrado");

        if (user.EmailVerified)
        {
            throw new BusinessException("VerifyEmail", "E-mail já verificado.");
        }

        var keycloakUser = await _searchUserKeycloakByEmailService.SearchUserByEmailAsync(new SearchUserKeycloakByEmailQuery { Email = email })
            ?? throw new NotFoundException("VerifyEmail", "Usuário não encontrado no Keycloak.");

        user.SetIsEmailVerified();
        await _verifyUserEmailKeycloak.VerifyEmailAsync(user.AutenticatorId!);

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _userRepository.UpdateAsync(user);
        unitOfWork.Complete();
    }
}

public record VerifyEmailRequest
{
    public string Token { get; set; } = string.Empty;
}

public record VerifyEmailCommand : BaseAuthRequest, ICommand
{
    public string Token { get; set; } = string.Empty;
}