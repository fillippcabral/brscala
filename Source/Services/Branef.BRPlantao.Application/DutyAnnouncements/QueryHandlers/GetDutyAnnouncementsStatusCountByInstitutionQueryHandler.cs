using Branef.BRPlantao.Domain.DutyAnnouncements.Enums;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace Branef.BRPlantao.Application.DutyAnnouncements.QueryHandlers;

public class GetDutyAnnouncementsStatusCountByInstitutionQueryHandler(IConfiguration configuration)
    : BaseDataAccess(configuration), IRequestHandler<GetDutyAnnouncementsStatusCountByInstitutionQuery, GetDutyAnnouncementsStatusCountByInstitutionResult>
{
    public async Task<GetDutyAnnouncementsStatusCountByInstitutionResult> HandleAsync(GetDutyAnnouncementsStatusCountByInstitutionQuery query)
    {
        if (query.InstitutionId == Guid.Empty)
        {
            throw new BusinessException("GetDutyAnnouncementsStatusCountByInstitution", "Necessário informar a instituição para buscar a contagem de anúncios.");
        }

        var parameters = new DynamicParameters();
        parameters.Add("InstitutionId", query.InstitutionId);

        var filters = BuildFilters(query, parameters);

        string sql = $@"
            SELECT da.[Status],
                   COUNT(*) AS Count
            FROM Duties.DutyAnnouncement da WITH (NOLOCK)
            INNER JOIN Duties.Duty d WITH (NOLOCK) ON d.Id = da.DutyId
            INNER JOIN Duties.DutyDefinition dd WITH (NOLOCK) ON dd.Id = d.DutyDefinitionId
            WHERE da.DeletedOn IS NULL
              AND da.InstitutionId = @InstitutionId
              AND (da.ClosesOn >= GETDATE() OR da.[Status] = 'Closed')
              {filters}
            GROUP BY da.[Status];";

        using var con = CreateConnection();

        var rows = await con.QueryAsync(sql, parameters);

        var result = new GetDutyAnnouncementsStatusCountByInstitutionResult();

        foreach (var row in rows)
        {
            var status = Enum.Parse<DutyAnnouncementStatusEnum>((string)row.Status);
            result.Items.Add(new GetDutyAnnouncementsStatusCountByInstitutionItem
            {
                Status = status,
                StatusDescription = status.GetDescription(),
                Count = (int)row.Count
            });
        }

        return result;
    }

    private static string BuildFilters(GetDutyAnnouncementsStatusCountByInstitutionQuery query, DynamicParameters parameters)
    {
        var filters = new List<string>();

        if (query.IsExchange.HasValue)
        {
            filters.Add("AND da.IsExchange = @IsExchange");
            parameters.Add("IsExchange", query.IsExchange.Value);
        }

        return string.Join("\n              ", filters);
    }
}

public record GetDutyAnnouncementsStatusCountByInstitutionRequest
{
    public bool? IsExchange { get; set; }
}

public record GetDutyAnnouncementsStatusCountByInstitutionQuery : IRequest<GetDutyAnnouncementsStatusCountByInstitutionResult>
{
    public Guid InstitutionId { get; set; }
    public bool? IsExchange { get; set; }
}

public class GetDutyAnnouncementsStatusCountByInstitutionResult : IRequestResult
{
    public List<GetDutyAnnouncementsStatusCountByInstitutionItem> Items { get; set; } = [];
}

public record GetDutyAnnouncementsStatusCountByInstitutionItem
{
    public DutyAnnouncementStatusEnum Status { get; set; }
    public string StatusDescription { get; set; } = string.Empty;
    public int Count { get; set; }
}