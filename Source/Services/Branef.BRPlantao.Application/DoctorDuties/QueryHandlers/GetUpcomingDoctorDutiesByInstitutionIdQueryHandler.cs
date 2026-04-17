using Branef.BRPlantao.Application.Common;
using Branef.BRPlantao.Application.Shifts.DTOs;
using Conecti.Common.Collections;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Text;

namespace Branef.BRPlantao.Application.DoctorDuties.QueryHandlers
{
    public class GetUpcomingDoctorDutiesByInstitutionIdQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration),
    IRequestHandler<GetUpcomingDoctorDutiesByInstitutionIdQuery, GetUpcomingDoctorDutiesByInstitutionIdResult>
    {
        public async Task<GetUpcomingDoctorDutiesByInstitutionIdResult> HandleAsync(GetUpcomingDoctorDutiesByInstitutionIdQuery query)
        {
            string conditions = BuildConditions(query);

            string sql = $@"
                            WITH Records AS (
                                SELECT
	                                d.Id AS DutyId,
	                                se.Id AS SectorId,
	                                d.ExecutionDate,
	                                i.[Name] AS InstitutionName,
	                                se.[Name] AS SectorName,
	                                dd.[Value] AS DutyDefinitionValue,

	                                sh.Id AS ShiftId,
	                                sh.[Name] AS ShiftName,
	                                sh.StartTime AS ShiftStartTime,
	                                sh.EndTime AS ShiftEndTime,
	                                sh.ColorHex AS ShiftColorHex,

                                    ROW_NUMBER() OVER (ORDER BY d.ExecutionDate ASC, sh.StartTime) AS NumberLine,
                                    COUNT(*) OVER() AS TotalRows
                                FROM Duties.Duty d
                                INNER JOIN Duties.DutyDefinition dd ON d.DutyDefinitionId = dd.Id
                                INNER JOIN Institutions.Institution i ON dd.InstitutionId = i.Id
                                INNER JOIN Institutions.[Shift] sh ON dd.ShiftId = sh.Id
                                INNER JOIN Institutions.Sector se ON dd.SectorId = se.Id
                                INNER JOIN Users.[User] u ON d.UserDoctorId = u.Id
                                INNER JOIN Users.UserDoctor ud ON u.Id = ud.Id
                                CROSS APPLY (
                                    SELECT ExecutionDateTime = DATEADD(
                                        day, 
                                        DATEDIFF(day, 0, d.ExecutionDate), 
                                        CAST(sh.StartTime AS DATETIME)
                                    )
                                ) AS dsh
                                WHERE i.Id = @InstitutionId
                                AND u.AutenticatorId = @AutenticatorId
                                AND dsh.ExecutionDateTime > GETDATE()
                                AND i.DeletedOn IS NULL
                                AND sh.DeletedOn IS NULL
                                AND se.DeletedOn IS NULL
                                AND u.DeletedOn IS NULL
                                {conditions}
                            )
                            SELECT *
                            FROM Records
                            WHERE NumberLine BETWEEN @FirstResult AND @LastResult
                            ORDER BY NumberLine ASC;
                            ";

            int? total = null;

            using IDbConnection con = CreateConnection();
            var rows = await con.QueryAsync(sql, query);

            var resultItems = new List<GetUpcomingDoctorDutiesByInstitutionIdItemResult>();

            foreach (var row in rows)
            {
                total ??= (int)row.TotalRows;

                ShiftDto shift = new()
                {
                    Id = (Guid)row.ShiftId,
                    Name = (string)row.ShiftName,
                    StartTime = (TimeSpan)row.ShiftStartTime,
                    EndTime = (TimeSpan)row.ShiftEndTime,
                    ColorHex = (string)row.ShiftColorHex,
                };

                resultItems.Add(new GetUpcomingDoctorDutiesByInstitutionIdItemResult
                {
                    Id = (Guid)row.DutyId,
                    SectorId = (Guid)row.SectorId,
                    ExecutionDate = (DateTime)row.ExecutionDate,
                    Shift = shift,
                    InstitutionName = (string)row.InstitutionName,
                    SectorName = (string)row.SectorName,
                    DutyDefinitionValue = (decimal)row.DutyDefinitionValue,
                });
            }

            var result = new GetUpcomingDoctorDutiesByInstitutionIdResult(resultItems)
            {
                Page = query.Page,
                PageSize = query.PageSize,
                TotalCount = total ?? 0
            };

            result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

            return result;
        }

        private static string BuildConditions(GetUpcomingDoctorDutiesByInstitutionIdQuery query)
        {
            var sb = new StringBuilder();

            if (query.ShiftId.HasValue)
                sb.Append(" AND sh.Id = @ShiftId");

            if (query.ExecutionDate.HasValue)
                sb.Append(" AND d.ExecutionDate = @ExecutionDate");

            return sb.ToString();
        }
    }

    public class GetUpcomingDoctorDutiesByInstitutionIdResult : PartialCollection<GetUpcomingDoctorDutiesByInstitutionIdItemResult>, IRequestResult
    {
        public GetUpcomingDoctorDutiesByInstitutionIdResult() { }

        public GetUpcomingDoctorDutiesByInstitutionIdResult(IEnumerable<GetUpcomingDoctorDutiesByInstitutionIdItemResult> items) : base(items) { }

        public int TotalPages { get; set; }
        public int Page { get; init; }
        public int PageSize { get; init; }
    }

    public record GetUpcomingDoctorDutiesByInstitutionIdItemResult
    {
        public Guid Id { get; init; }
        public Guid SectorId { get; init; }
        public DateTime ExecutionDate { get; init; }
        public ShiftDto Shift { get; init; }
        public string InstitutionName { get; init; }
        public string SectorName { get; init; }
        public decimal DutyDefinitionValue { get; init; }
    }

    public record GetUpcomingDoctorDutiesByInstitutionIdQuery : PaginationCriteriaRecordModel, IRequest<GetUpcomingDoctorDutiesByInstitutionIdResult>
    {
        [BindNever]
        public Guid InstitutionId { get; init; }

        [BindNever]
        public string? AutenticatorId { get; init; }

        public Guid? ShiftId { get; init; }
        public DateTime? ExecutionDate { get => _executionDate; init => _executionDate = value?.Date; }

        #region backing fields

        private DateTime? _executionDate;

        #endregion
    }
}
