using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Requests;

namespace Branef.BRPlantao.Application.UserDoctors.QueryHandlers;

public class GetCurrentUserDoctorQueryHandler(
    IUserRepository userRepository, 
    IInstitutionRepository institutionRepository) : IRequestHandler<GetCurrentUserDoctorQuery, GetCurrentUserDoctorResponse>
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;

    public async Task<GetCurrentUserDoctorResponse> HandleAsync(GetCurrentUserDoctorQuery query)
    {
        var response = new GetCurrentUserDoctorResponse();

        var userDoctor = await _userRepository.GetAsyncBy<UserDoctor>(u => u.AutenticatorId == query.AutenticatorId)
            ?? throw new NotFoundException("GetCurrentUser", "Usuário não encontrado");

        var user = MapCurrentUserResponse(userDoctor);
        return user;
    }

    public static GetCurrentUserDoctorResponse MapCurrentUserResponse(User user)
    {
        var currentUser = new CurrentUserDoctorDTO()
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Active = user.Active,
            ProfilePictureUrl = user.ProfilePictureUrl,
            UserType = "doctor"
        };

        var response = new GetCurrentUserDoctorResponse
        {
            User = currentUser
        };

        return response;
    }
}

public record GetCurrentUserDoctorQuery(string AutenticatorId) : IRequest<GetCurrentUserDoctorResponse>;

public record GetCurrentUserDoctorResponse : IRequestResult
{
    public CurrentUserDoctorDTO User { get; set; }
}

public record CurrentUserDoctorDTO
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserType { get; set; } = string.Empty;
    public bool Active { get; set; }
    public string? ProfilePictureUrl { get; set; } = string.Empty;
}