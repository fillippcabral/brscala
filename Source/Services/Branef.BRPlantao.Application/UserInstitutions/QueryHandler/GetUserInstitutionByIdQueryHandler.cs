using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace Branef.BRPlantao.Application.UserInstitutions.QueryHandler;

public class GetUserInstitutionByIdQueryHandler(IConfiguration configuration)
    : BaseDataAccess(configuration), IRequestHandler<GetUserInstitutionByIdQuery, GetUserInstitutionByIdResult>
{
    public async Task<GetUserInstitutionByIdResult> HandleAsync(GetUserInstitutionByIdQuery query)
    {
        string sql = @"
            SELECT TOP 1
                   u.Id,
                   u.[Name],
                   u.Email,
                   u.Phone,
                   u.CPF,
                   u.Active,
                   m.IsResponsible,
                   m.InstitutionId,
                   u.LastLoginOn,
                   u.CreatedOn,
                   u.UpdatedOn
            FROM Users.[User] u WITH (NOLOCK)
            INNER JOIN Institutions.[Member] m WITH (NOLOCK) ON m.UserInstitutionId = u.Id
            WHERE u.Id = @Id
              AND (m.InstitutionId = @InstitutionId OR m.ParentInstitutionId = @InstitutionId)
              AND u.DeletedOn IS NULL
              AND m.DeletedOn IS NULL
            ORDER BY m.InstitutionId DESC;";

        const string unitsSql = @"
            SELECT i.Id, i.[Name]
            FROM Institutions.[Member] m WITH (NOLOCK)
            INNER JOIN Institutions.Institution i WITH (NOLOCK) ON i.Id = m.InstitutionId
            WHERE m.UserInstitutionId = @Id
              AND m.ParentInstitutionId = @InstitutionId
              AND m.DeletedOn IS NULL
              AND i.DeletedOn IS NULL
            ORDER BY i.[Name] ASC;";

        using var con = CreateConnection();

        var row = await con.QueryFirstOrDefaultAsync(sql, new { query.Id, query.InstitutionId })
            ?? throw new NotFoundException("GetUserInstitutionById", "Usuario nao encontrado.");

        var unitRows = await con.QueryAsync(unitsSql, new { query.Id, query.InstitutionId });

        return new GetUserInstitutionByIdResult
        {
            Id = (string)row.Id,
            Name = (string)row.Name,
            Email = (string)row.Email,
            Phone = row.Phone as string,
            CPF = row.CPF as string,
            Active = (bool)row.Active,
            IsResponsible = (bool)row.IsResponsible,
            InstitutionId = (Guid)row.InstitutionId,
            LastLoginOn = row.LastLoginOn as DateTime?,
            CreatedOn = row.CreatedOn as DateTime?,
            UpdatedOn = row.UpdatedOn as DateTime?,
            Unities = unitRows.Select(u => new UserInstitutionUnityItem
            {
                Id = (Guid)u.Id,
                Name = (string)u.Name
            }).ToList()
        };
    }
}

public record GetUserInstitutionByIdQuery : IRequest<GetUserInstitutionByIdResult>
{
    public string Id { get; set; } = string.Empty;
    public Guid InstitutionId { get; set; }
}

public record GetUserInstitutionByIdResult : IRequestResult
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? CPF { get; set; }
    public bool Active { get; set; }
    public bool IsResponsible { get; set; }
    public Guid InstitutionId { get; set; }
    public DateTime? LastLoginOn { get; set; }
    public DateTime? CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
    public List<UserInstitutionUnityItem> Unities { get; set; } = [];
}

public record UserInstitutionUnityItem
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
