using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Requests;

namespace Branef.BRPlantao.Application.UserInstitutions.QueryHandler;

public class GetMyAccountInstitutionQueryHandler(
    IUserRepository userRepository,
    IInstitutionRepository institutionRepository) : IRequestHandler<GetMyAccountInstitutionQuery, GetMyAccountInstitutionResponse>
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;

    public async Task<GetMyAccountInstitutionResponse> HandleAsync(GetMyAccountInstitutionQuery query)
    {
        var user = await _userRepository.GetAsyncBy<UserInstitution>(u => u.AutenticatorId == query.AutenticatorId)
            ?? throw new NotFoundException("GetMyAccountInstitution", "Usuário não encontrado");

        //if (user.InstitutionId == Guid.Empty)
        //    throw new NotFoundException("GetMyAccountInstitution", "Usuário não vinculado a nenhuma instituição");

        //var institution = await _institutionRepository.GetAsyncById(user.InstitutionId)
        //    ?? throw new NotFoundException("GetMyAccountInstitution", "Instituição não encontrada");

        var currentUser = new MyAccountInstitutionDTO()
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Phone = user.Phone,
            //UnitInstitutions = await GetUnitInstitutionsAsync(institution, user.Id)
        };

        return new GetMyAccountInstitutionResponse { User = currentUser };
    }

    //private async Task<IEnumerable<UnitInstitutionDTO>> GetUnitInstitutionsAsync(Institution institution, string userId)
    //{
    //    if (institution is not HeadInstitution)
    //        return [];

    //    var units = await _institutionRepository.GetUnitsInstitutionByAsync(
    //        u => u.ParentInstitutionId == institution.Id && u.Users.Any(us => us.UserInstitutionId == userId)
    //    );

    //    return units.Select(u => new UnitInstitutionDTO
    //    {
    //        InstitutionId = u.Id,
    //        Name = u.Name,
    //        CNPJ = u.CNPJ,
    //        ParentInstitutionId = u.ParentInstitutionId,
    //    });
    //}
}

public record GetMyAccountInstitutionQuery(string AutenticatorId) : IRequest<GetMyAccountInstitutionResponse>;

public record GetMyAccountInstitutionResponse : IRequestResult
{
    public MyAccountInstitutionDTO User { get; set; }
}

public record MyAccountInstitutionDTO
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; } = string.Empty;
    public IEnumerable<UnitInstitutionDTO> UnitInstitutions { get; set; } = [];
}

public record UnitInstitutionDTO
{
    public Guid InstitutionId { get; set; }
    public Guid? ParentInstitutionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CNPJ { get; set; } = string.Empty;
}