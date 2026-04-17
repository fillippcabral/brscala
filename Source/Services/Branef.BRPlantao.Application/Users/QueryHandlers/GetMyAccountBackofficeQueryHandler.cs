using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Requests;

namespace Branef.BRPlantao.Application.Users.QueryHandlers;

public class GetMyAccountBackofficeQueryHandler(
    IUserRepository userRepository) : IRequestHandler<GetMyAccountBackofficeQuery, GetMyAccountBackofficeResponse>
{
    private readonly IUserRepository _userRepository = userRepository;

    public async Task<GetMyAccountBackofficeResponse> HandleAsync(GetMyAccountBackofficeQuery query)
    {
        var user = await _userRepository.GetAsyncBy<UserBackoffice>(u => u.AutenticatorId == query.AutenticatorId)
            ?? throw new NotFoundException("GetMyAccountBackoffice", "Usuário não encontrado");

        return new GetMyAccountBackofficeResponse
        {
            User = new MyAccountBackofficeDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Phone = user.Phone,
                UserType = "backoffice",
            }
        };
    }
}

public record GetMyAccountBackofficeQuery(string AutenticatorId) : IRequest<GetMyAccountBackofficeResponse>;

public record GetMyAccountBackofficeResponse : IRequestResult
{
    public MyAccountBackofficeDTO User { get; set; }
}

public record MyAccountBackofficeDTO
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserType { get; set; } = string.Empty;
    public string? Phone { get; set; } = string.Empty;
}