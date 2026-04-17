using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Requests;

namespace Branef.BRPlantao.Application.UserInstitutions.QueryHandler;

public class GetCurrentUserInstitutionQueryHandler(
    IUserRepository userRepository, 
    IInstitutionRepository institutionRepository) : IRequestHandler<GetCurrentUserInstitutionQuery, GetCurrentUserInstitutionResponse>
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;

    public async Task<GetCurrentUserInstitutionResponse> HandleAsync(GetCurrentUserInstitutionQuery query)
    {
        if (string.IsNullOrEmpty(query.AutenticatorId))
            throw new NotFoundException("GetCurrentUser", "Usuário não encontrado.");

        var userInstitution = await _userRepository.GetAsyncBy<UserInstitution>(u => u.AutenticatorId == query.AutenticatorId)
            ?? throw new NotFoundException("GetCurrentUser", "Usuário não encontrado");

        var institutions = await _institutionRepository.GetInstitutionsByMemberIdAsync(userInstitution.Id);

        if (institutions == null || !institutions.Any())
            throw new NotFoundException("GetCurrentUser", "Usuário não encontrado em nenhuma instituição.");

        var response = new GetCurrentUserInstitutionResponse
        {
            User = new CurrentUserInstitutionDTO
            {
                Id = userInstitution.Id,
                Name = userInstitution.Name,
                Email = userInstitution.Email,
                Active = userInstitution.Active,
                ProfilePictureUrl = userInstitution.ProfilePictureUrl,
                UserType = "institution",
                Institutions = await BuildInstitutionDTO(userInstitution.Id, institutions)
            }
        };

        return response;
    }

    private async Task<IEnumerable<CurrentInstitutionItemDTO>> BuildInstitutionDTO(string userId, IEnumerable<Institution> institutions)
    {
        var result = new List<CurrentInstitutionItemDTO>();

        var unitInstitutions = institutions.OfType<UnitInstitution>().ToList();
        var nonUnitInstitutions = institutions.Where(i => i is not UnitInstitution).ToList();

        foreach (var institution in nonUnitInstitutions)
        {
            var member = institution.Members.FirstOrDefault(m => m.UserInstitutionId == userId && m.DeletedOn == null);

            IEnumerable<UnitInstitutionItemDTO>? unities = null;
            if (institution is HeadInstitution)
            {
                var units = await _institutionRepository.GetUnitsByParentInstitutionIdAsync(institution.Id);
                unities = units.Select(u => new UnitInstitutionItemDTO
                {
                    ParentInstitutionId = u.ParentInstitutionId,
                    InstitutionId = u.Id,
                    InstitutionName = u.Name,
                    ManagementType = u.ManagementType.ToString(),
                    CNPJ = u.CNPJ
                });
            }

            result.Add(new CurrentInstitutionItemDTO
            {
                InstitutionId = institution.Id,
                InstitutionName = institution.Name,
                ManagementType = institution.ManagementType.ToString(),
                CNPJ = (institution as HeadInstitution)?.CNPJ ?? (institution as UnitInstitution)?.CNPJ,
                IsResponsible = member?.IsResponsible ?? false,
                Unities = unities
            });
        }

        if (unitInstitutions.Any())
        {
            var unitGroups = unitInstitutions.GroupBy(u => u.ParentInstitutionId);

            foreach (var group in unitGroups)
            {
                var parentId = group.Key;

                if (nonUnitInstitutions.Any(i => i.Id == parentId))
                    continue;

                var parentInstitution = await _institutionRepository.GetByAsync(i => i.Id == parentId);
                if (parentInstitution == null) continue;

                var unities = group.Select(u =>
                {
                    var member = u.Members.FirstOrDefault(m => m.UserInstitutionId == userId && m.DeletedOn == null);
                    return new UnitInstitutionItemDTO
                    {
                        ParentInstitutionId = parentId,
                        InstitutionId = u.Id,
                        InstitutionName = u.Name,
                        ManagementType = u.ManagementType.ToString(),
                        CNPJ = u.CNPJ,
                        IsResponsible = member?.IsResponsible ?? false
                    };
                }).ToList();

                result.Add(new CurrentInstitutionItemDTO
                {
                    InstitutionId = parentId,
                    InstitutionName = parentInstitution.Name,
                    ManagementType = parentInstitution.ManagementType.ToString(),
                    CNPJ = (parentInstitution as HeadInstitution)?.CNPJ,
                    IsResponsible = unities.Any(u => u.IsResponsible),
                    Unities = unities
                });
            }
        }

        return result;
    }
}

public record GetCurrentUserInstitutionQuery(string? AutenticatorId) : IRequest<GetCurrentUserInstitutionResponse>;

public record GetCurrentUserInstitutionResponse : IRequestResult
{
    public CurrentUserInstitutionDTO User { get; set; }
}

public record CurrentUserInstitutionDTO
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserType { get; set; } = string.Empty;
    public bool Active { get; set; }
    public string? ProfilePictureUrl { get; set; } = string.Empty;
    public IEnumerable<CurrentInstitutionItemDTO>? Institutions { get; set; }
}

public record CurrentInstitutionItemDTO
{
    public Guid InstitutionId { get; set; }
    public string InstitutionName { get; set; } = string.Empty;
    public string ManagementType { get; set; } = string.Empty;
    public string? CNPJ { get; set; }
    public bool IsResponsible { get; set; }
    public IEnumerable<UnitInstitutionItemDTO>? Unities { get; set; }
}

public record UnitInstitutionItemDTO
{
    public Guid? ParentInstitutionId { get; set; }
    public Guid InstitutionId { get; set; }
    public string InstitutionName { get; set; } = string.Empty;
    public string ManagementType { get; set; } = string.Empty;
    public string? CNPJ { get; set; }
    public bool IsResponsible { get; set; }
}

