using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace Branef.BRPlantao.Application.Dashboard;

public class GetDashboardSectorsQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration), IRequestHandler<GetDashboardSectorsQuery, GetDashboardSectorsResult>
{
    public async Task<GetDashboardSectorsResult> HandleAsync(GetDashboardSectorsQuery query)
    {
        const string sql = @"
            SELECT sec.Id, sec.[Name]
            FROM Institutions.Sector sec WITH (NOLOCK)
            WHERE sec.InstitutionId = @InstitutionId
              AND sec.DeletedOn IS NULL
            ORDER BY sec.[Name] ASC;";

        using var con = CreateConnection();
        var rows = await con.QueryAsync<dynamic>(sql, new { query.InstitutionId });

        return new GetDashboardSectorsResult
        {
            Sectors = rows.Select(r => new DashboardSectorItem
            {
                Id = (Guid)r.Id,
                Name = r.Name?.ToString()
            }).ToList()
        };
    }
}

public class GetDashboardSectorsResult : IRequestResult
{
    public List<DashboardSectorItem> Sectors { get; set; } = [];
}

public record DashboardSectorItem
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
}

public record GetDashboardSectorsQuery : IRequest<GetDashboardSectorsResult>
{
    public Guid InstitutionId { get; init; }
}
