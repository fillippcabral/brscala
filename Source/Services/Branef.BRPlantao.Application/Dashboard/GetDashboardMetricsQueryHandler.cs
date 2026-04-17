using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace Branef.BRPlantao.Application.Dashboard;

public class GetDashboardMetricsQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration), IRequestHandler<GetDashboardMetricsQuery, GetDashboardMetricsResult>
{
    public async Task<GetDashboardMetricsResult> HandleAsync(GetDashboardMetricsQuery query)
    {
        const string sql = @"
            SELECT
                (
                    SELECT COUNT(*)
                    FROM Users.[User] u WITH (NOLOCK)
                    INNER JOIN Users.UserDoctor ud ON ud.Id = u.Id
                    WHERE u.Active = 1 AND u.DeletedOn IS NULL
                ) AS DoctorsActive,
                (
                    SELECT COUNT(*)
                    FROM Users.[User] u WITH (NOLOCK)
                    INNER JOIN Users.UserDoctor ud ON ud.Id = u.Id
                    WHERE u.DeletedOn IS NULL
                      AND (@StartDate IS NULL OR u.CreatedOn >= @StartDate)
                      AND (@EndDate   IS NULL OR u.CreatedOn <  @EndDate)
                ) AS DoctorsNew,
                (
                    SELECT COUNT(*)
                    FROM Users.[User] u WITH (NOLOCK)
                    WHERE u.Active = 1 AND u.DeletedOn IS NULL
                      AND NOT EXISTS (SELECT 1 FROM Users.UserDoctor ud WHERE ud.Id = u.Id)
                ) AS UsersActive,
                (
                    SELECT COUNT(*)
                    FROM Users.[User] u WITH (NOLOCK)
                    WHERE u.DeletedOn IS NULL
                      AND NOT EXISTS (SELECT 1 FROM Users.UserDoctor ud WHERE ud.Id = u.Id)
                      AND (@StartDate IS NULL OR u.CreatedOn >= @StartDate)
                      AND (@EndDate   IS NULL OR u.CreatedOn <  @EndDate)
                ) AS UsersNew;";

        using var con = CreateConnection();
        var row = await con.QueryFirstAsync<dynamic>(sql, new
        {
            StartDate = query.StartDate,
            EndDate = query.EndDate
        });

        int doctorsActive = (int)row.DoctorsActive;
        int doctorsNew = (int)row.DoctorsNew;
        int usersActive = (int)row.UsersActive;
        int usersNew = (int)row.UsersNew;

        return new GetDashboardMetricsResult
        {
            Doctors = new DoctorMetrics
            {
                Active = new MetricValue { Value = doctorsActive },
                NewInPeriod = new MetricValue { Value = doctorsNew }
            },
            Users = new UserMetrics
            {
                Active = new MetricValue { Value = usersActive },
                NewInPeriod = new MetricValue { Value = usersNew }
            }
        };
    }
}

public class GetDashboardMetricsResult : IRequestResult
{
    public DoctorMetrics Doctors { get; set; } = new();
    public UserMetrics Users { get; set; } = new();
}

public record DoctorMetrics
{
    public MetricValue Active { get; set; } = new();
    public MetricValue NewInPeriod { get; set; } = new();
}

public record UserMetrics
{
    public MetricValue Active { get; set; } = new();
    public MetricValue NewInPeriod { get; set; } = new();
}

public record MetricValue
{
    public int Value { get; set; }
    public int Limit { get; set; }
    public decimal Percentage => Limit > 0 ? Math.Round((decimal)Value / Limit * 100, 1) : 0;
}

public record GetDashboardMetricsQuery : IRequest<GetDashboardMetricsResult>
{
    public DateTime? StartDate { get; init; } = DateTime.Now;
    public DateTime? EndDate { get; init; } = DateTime.Now.AddMonths(1);
}
