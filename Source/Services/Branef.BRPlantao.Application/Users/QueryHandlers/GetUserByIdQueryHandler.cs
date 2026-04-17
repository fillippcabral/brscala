using Branef.BRPlantao.Domain.Users.Enums;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.Users.QueryHandlers;

public class GetUserByIdQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration), IRequestHandler<UserQueryById, UserQueryByIdResult>
{
    public async Task<UserQueryByIdResult> HandleAsync(UserQueryById query)
    {
        if (string.IsNullOrWhiteSpace(query.Id))
        {
            throw new BusinessException("User.InvalidId", "Id do usuário inválido.");
        }

        const string sql = @"SELECT
                            u.Id,
                            u.[Name],
                            u.[Email],
                            u.[Phone],
                            u.[AutenticatorId],
                            u.[Active],
                            u.[UserType],
	                        ub.IsAdmin,
                            u.CreatedOn,
                            u.UpdatedOn
                        FROM Users.[User] AS u
                        LEFT JOIN Users.UserBackoffice ub ON ub.Id = u.Id
                        WHERE (u.Id = @Id OR u.AutenticatorId = @Id)
                          AND u.DeletedOn IS NULL;";

        using var con = CreateConnection();
        var cmd = new CommandDefinition(sql, new { query.Id }, commandType: CommandType.Text);

        var user = await con.QuerySingleOrDefaultAsync<UserQueryByIdResult>(cmd).ConfigureAwait(false);
        return user;
    }
}

public record UserQueryByIdResult : IRequestResult
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public UserTypeEnum Type { get; set; }
    public bool Active { get; set; }
    public string? AutenticatorId { get; set; }
    public string? Phone { get; set; }
    public bool? IsAdmin { get; set; } = false;
    public Guid? InstitutionId { get; set; } = Guid.Empty;
    public DateTime? CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
}

public record UserQueryById : IRequest<UserQueryByIdResult>
{
    public UserQueryById(string? id)
    {
        Id = id;
    }

    public string? Id { get; set; }
}