using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Requests;

namespace Branef.BRPlantao.Application.Institutions.QueryHandlers;

public class GetResponsibleInstitutionByIdQueryHandler(
    IInstitutionRepository institutionRepository,
    IUserRepository userRepository) : IRequestHandler<GetResponsibleInstitutionByIdQuery, GetResponsibleInstitutionByIdResponse>
{
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;
    private readonly IUserRepository _userRepository = userRepository;

    public async Task<GetResponsibleInstitutionByIdResponse> HandleAsync(GetResponsibleInstitutionByIdQuery query)
    {
        var responsibles = await _institutionRepository.GetMembersByIdAsync(query.Id);

        var responsible = responsibles.FirstOrDefault(r => r.IsResponsible && r.InstitutionId == query.Id)
            ?? throw new NotFoundException("GetResponsibleInstitutionById", "Responsável não encontrado.");

        var userInstitution = await _userRepository.GetUserInstitutionById(responsible.UserInstitutionId)
             ?? throw new NotFoundException("GetResponsibleInstitutionById", "Usuário não encontrado.");

        return new GetResponsibleInstitutionByIdResponse
        {
            Id = responsible.Id,
            InstitutionId = responsible.InstitutionId,
            Name = userInstitution.Name,
            Email = userInstitution.Email,
            Phone = userInstitution.Phone,
            CPF = userInstitution.CPF,
            CreatedOn = responsible.CreatedOn,
            UpdatedOn = responsible.UpdatedOn
        };
    }
}

public record GetResponsibleInstitutionByIdResponse : IRequestResult
{
    public Guid Id { get; set; }
    public Guid InstitutionId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string? Phone { get; set; }
    public string? CPF { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime UpdatedOn { get; set; }
}

public record GetResponsibleInstitutionByIdQuery(Guid Id) : IRequest<GetResponsibleInstitutionByIdResponse>;