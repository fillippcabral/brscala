using Conecti.Common.Collections;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.DutySchedules.QueryHandlers
{
    public class GetUpcomingDutyScheduleSummariesQueryHandler(
    IConfiguration configuration) : BaseDataAccess(configuration),
    IRequestHandler<GetUpcomingDutyScheduleSummariesQuery, GetUpcomingDutyScheduleSummariesResult>
    {
        public async Task<GetUpcomingDutyScheduleSummariesResult> HandleAsync(GetUpcomingDutyScheduleSummariesQuery query)
        {
            const string sql = $@"
                                SELECT
	                                Id,
	                                [Month],
	                                [Year]
                                FROM Duties.DutySchedule
                                WHERE SectorId = @SectorId;
                                ";

            var result = new GetUpcomingDutyScheduleSummariesResult();

            using IDbConnection con = CreateConnection();
            using var multi = await con.QueryMultipleAsync(sql, query);

            var rows = await multi.ReadAsync();

            foreach (var row in rows)
            {
                result.Itens.Add(new GetUpcomingDutyScheduleSummariesItemResult(
                    Id: (Guid)row.Id,
                    Month: (int)row.Month,
                    Year: (int)row.Year
                ));
            }

            return result;
        }
    }

    public class GetUpcomingDutyScheduleSummariesResult : PartialCollection<GetUpcomingDutyScheduleSummariesItemResult>, IRequestResult;

    public record GetUpcomingDutyScheduleSummariesItemResult(Guid Id, int Month, int Year);

    public record GetUpcomingDutyScheduleSummariesQuery(Guid SectorId) : IRequest<GetUpcomingDutyScheduleSummariesResult>;
}
