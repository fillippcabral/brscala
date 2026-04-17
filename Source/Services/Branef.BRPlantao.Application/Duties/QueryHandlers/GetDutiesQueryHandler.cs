using Branef.BRPlantao.Application.Common;
using Branef.BRPlantao.Application.Shifts.DTOs;
using Conecti.Common.Collections;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.Duties.QueryHandlers
{
    public class GetDutiesQueryHandler(
    IConfiguration configuration) : BaseDataAccess(configuration),
    IRequestHandler<GetDutiesQuery, GetDutiesResult>
    {
        public async Task<GetDutiesResult> HandleAsync(GetDutiesQuery query)
        {
            const string sql = $@"
                                WITH Records AS (
                                    SELECT
	                                    d.Id,
	                                    d.ExecutionDate,
	                                    dd.[Name],
	                                    dd.[Day],
	                                    dd.ScheduledDate,
	                                    dd.[Value],
	                                    ms.[Name] AS SpecialtyName,

	                                    sh.Id AS ShiftId,
	                                    sh.[Name] AS ShiftName,
	                                    sh.StartTime AS ShiftStartTime,
	                                    sh.EndTime AS ShiftEndTime,
	                                    sh.ColorHex AS ShiftColorHex,

                                        ROW_NUMBER() OVER (ORDER BY d.ExecutionDate DESC) AS NumberLine,
                                        COUNT(*) OVER() AS TotalRows
                                    FROM Duties.Duty d
                                    INNER JOIN Duties.DutyDefinition dd ON d.DutyDefinitionId = dd.Id
                                    INNER JOIN Institutions.[Shift] sh ON dd.ShiftId = sh.Id
                                    INNER JOIN MedicalSpecialties.MedicalSpecialty ms ON dd.SpecialtyId = ms.Id
                                    WHERE d.DutyScheduleId = @ScheduleId
                                    AND sh.DeletedOn IS NULL
                                    AND ms.DeletedOn IS NULL
                                )

                                SELECT *
                                FROM Records
                                WHERE NumberLine BETWEEN @FirstResult AND @LastResult
                                ORDER BY NumberLine ASC;
                                ";

            int? total = null;

            using IDbConnection con = CreateConnection();
            var rows = await con.QueryAsync(sql, query);

            var resultItems = new List<GetDutiesItemResult>();

            foreach (var row in rows)
            {
                total ??= (int)row.TotalRows;

                resultItems.Add(new GetDutiesItemResult
                {
                    Id = (Guid)row.Id,
                    ExecutionDate = (DateTime)row.ExecutionDate,
                    DutyDefinitionName = (string)row.Name,
                    DutyDefinitionDay = (DayOfWeek?)row.Day,
                    DutyDefinitionScheduledDate = row.ScheduledDate,
                    DutyDefinitionValue = (decimal)row.Value,
                    SpecialtyName = (string)row.SpecialtyName,
                    Shift = new ShiftDto
                    {
                        Id = (Guid)row.ShiftId,
                        Name = (string)row.ShiftName,
                        StartTime = (TimeSpan)row.ShiftStartTime,
                        EndTime = (TimeSpan)row.ShiftEndTime,
                        ColorHex = row.ShiftColorHex
                    }
                });
            }

            var result = new GetDutiesResult(resultItems)
            {
                Page = query.Page,
                PageSize = query.PageSize,
                TotalCount = total ?? 0
            };

            result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

            return result;
        }
    }

    public class GetDutiesResult : PartialCollection<GetDutiesItemResult>, IRequestResult
    {
        public GetDutiesResult() { }

        public GetDutiesResult(IEnumerable<GetDutiesItemResult> items) : base(items) { }

        public int TotalPages { get; set; }
        public int Page { get; init; }
        public int PageSize { get; init; }
    }

    public record GetDutiesItemResult
    {
        public Guid Id { get; init; }
        public DateTime ExecutionDate { get; init; }
        public string DutyDefinitionName { get; init; }
        public DayOfWeek? DutyDefinitionDay { get; init; }
        public DateTime? DutyDefinitionScheduledDate { get; init; }
        public decimal DutyDefinitionValue { get; init; }
        public string SpecialtyName { get; init; }
        public ShiftDto Shift { get; init; }
    }

    public record GetDutiesQuery(Guid ScheduleId) : PaginationCriteriaRecordModel, IRequest<GetDutiesResult>;
}
