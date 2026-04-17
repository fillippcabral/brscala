using Conecti.Common.Collections;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.DoctorDuties.QueryHandlers;

public class GetMonthlyDutyDatesByAutenticatorIdQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration),
	IRequestHandler<GetMonthlyDutyDatesByAutenticatorIdQuery, GetMonthlyDutyDatesByAutenticatorIdResult>
{
	public async Task<GetMonthlyDutyDatesByAutenticatorIdResult> HandleAsync(GetMonthlyDutyDatesByAutenticatorIdQuery query)
	{
		const string sql = $@"
							SELECT
								d.Id,
								d.ExecutionDate
							FROM Duties.Duty d
							INNER JOIN Users.[User] u ON d.UserDoctorId = u.Id
							WHERE u.AutenticatorId = @AutenticatorId
							AND MONTH(d.ExecutionDate) = @Month
							AND YEAR(d.ExecutionDate) = @Year
							AND u.DeletedOn IS NULL
							ORDER BY d.ExecutionDate ASC;
							";

		using IDbConnection con = CreateConnection();
		var rows = await con.QueryAsync(sql, query);

		var resultItems = new List<GetMonthlyDutyDatesByAutenticatorIdItemResult>();

		foreach (var row in rows)
		{
			resultItems.Add(new GetMonthlyDutyDatesByAutenticatorIdItemResult
			{
				Id = (Guid)row.Id,
				ExecutionDate = (DateTime)row.ExecutionDate,
			});
		}

		return new GetMonthlyDutyDatesByAutenticatorIdResult(resultItems);
	}
}

    public class GetMonthlyDutyDatesByAutenticatorIdResult : PartialCollection<GetMonthlyDutyDatesByAutenticatorIdItemResult>, IRequestResult
    {
        public GetMonthlyDutyDatesByAutenticatorIdResult() { }
        public GetMonthlyDutyDatesByAutenticatorIdResult(IEnumerable<GetMonthlyDutyDatesByAutenticatorIdItemResult> items) : base(items) { }

    }

    public record GetMonthlyDutyDatesByAutenticatorIdItemResult
    {
        public Guid Id { get; init; }
        public DateTime ExecutionDate { get; init; }
    }

    public record GetMonthlyDutyDatesByAutenticatorIdQuery : IRequest<GetMonthlyDutyDatesByAutenticatorIdResult>
    {
        [BindNever]
        public string? AutenticatorId { get; init; }

    public int Month { get; init; } = DateTime.Today.Month;
    public int Year { get; init; } = DateTime.Today.Year;
}
