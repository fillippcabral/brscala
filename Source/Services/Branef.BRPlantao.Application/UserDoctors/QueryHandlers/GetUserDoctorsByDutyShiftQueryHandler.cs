using Branef.BRPlantao.Application.UserDoctors.DTOs;
using Conecti.Common.Collections;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.UserDoctors.QueryHandlers
{
    public class GetUserDoctorsByDutyShiftQueryHandler(
        IConfiguration configuration) : BaseDataAccess(configuration),
        IRequestHandler<GetUserDoctorsByDutyShiftQuery, GetUserDoctorsByDutyShiftResult>
    {
        public async Task<GetUserDoctorsByDutyShiftResult> HandleAsync(GetUserDoctorsByDutyShiftQuery query)
        {
            const string sql = $@"
                                WITH DutyCTE AS (
                                    SELECT 
                                        d.ExecutionDate, 
                                        dd.ShiftId,
                                        d.UserDoctorId AS ExcludedId
                                    FROM Duties.Duty d
                                    INNER JOIN Duties.DutyDefinition dd ON d.DutyDefinitionId = dd.Id
                                    WHERE d.Id = @DutyId
                                )

                                SELECT DISTINCT
                                    u.Id,
                                    u.ProfilePictureUrl,
                                    u.[Name],
                                    ud.CRM
                                FROM Duties.Duty d
                                INNER JOIN Duties.DutyDefinition dd ON d.DutyDefinitionId = dd.Id
                                INNER JOIN Users.[User] u ON d.UserDoctorId = u.Id
                                INNER JOIN Users.UserDoctor ud ON u.Id = ud.Id
                                INNER JOIN DutyCTE dCTE ON 
                                    d.ExecutionDate = dCTE.ExecutionDate 
                                    AND dd.ShiftId = dCTE.ShiftId
                                WHERE 
                                    u.Id <> dCTE.ExcludedId
                                    AND u.DeletedOn IS NULL;
                                ";

            var result = new GetUserDoctorsByDutyShiftResult();

            using IDbConnection con = CreateConnection();
            using var multi = await con.QueryMultipleAsync(sql, query);

            var rows = await multi.ReadAsync();

            foreach (var row in rows)
            {
                result.Itens.Add(new GetUserDoctorsByDutyShiftItemResult
                {
                    UserDoctor = new UserDoctorDto
                    {
                        Id = (string)row.Id,
                        ProfilePictureUrl = row.ProfilePictureUrl,
                        Name = (string)row.Name,
                        CRM = (string)row.CRM
                    }
                });
            }

            return result;
        }
    }

    public class GetUserDoctorsByDutyShiftResult : PartialCollection<GetUserDoctorsByDutyShiftItemResult>, IRequestResult
    {
        public GetUserDoctorsByDutyShiftResult() { }
        public GetUserDoctorsByDutyShiftResult(IEnumerable<GetUserDoctorsByDutyShiftItemResult> items) : base(items) { }
    }

    public record GetUserDoctorsByDutyShiftItemResult
    {
        public UserDoctorDto UserDoctor { get; init; }
    }

    public record GetUserDoctorsByDutyShiftQuery(Guid DutyId) : IRequest<GetUserDoctorsByDutyShiftResult>;
}
