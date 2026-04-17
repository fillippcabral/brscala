using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Requests;

namespace Branef.BRPlantao.Application.Users.QueryHandlers;

public class GetCurrentUserQueryHandler(IUserRepository userRepository, IInstitutionRepository institutionRepository) : IRequestHandler<GetCurrentUserQuery, GetCurrentUserResponse>
{
    private readonly IUserRepository _userRepository = userRepository;

    public async Task<GetCurrentUserResponse> HandleAsync(GetCurrentUserQuery query)
    {
        var response = new GetCurrentUserResponse();

        var userBackOffice =  await _userRepository.GetAsyncBy<UserBackoffice>(u => u.AutenticatorId == query.AutenticatorId)
            ?? throw new NotFoundException("GetCurrentUser", "Usuário não encontrado");

        var user = MapCurrentUserResponse(userBackOffice);
        return user;
    }

    public static GetCurrentUserResponse MapCurrentUserResponse(UserBackoffice user)
    {
        var currentUser = new CurrentUserDTO()
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Active = user.Active,
            ProfilePictureUrl = user.ProfilePictureUrl,
            UserType = "backoffice",
            IsAdmin = user.IsAdmin        
        };

        var response = new GetCurrentUserResponse
        {
            User = currentUser,
        };

        return response;
    }
}

public record GetCurrentUserQuery(string AutenticatorId, ApplicationTypeEnum ApplicationType) : IRequest<GetCurrentUserResponse>;

public record GetCurrentUserResponse : IRequestResult
{
    public CurrentUserDTO User { get; set; }
}

public record CurrentUserDTO
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserType { get; set; } = string.Empty;
    public bool Active { get; set; }
    public bool? IsAdmin { get; set; }
    public string? ProfilePictureUrl { get; set; } = string.Empty;
}