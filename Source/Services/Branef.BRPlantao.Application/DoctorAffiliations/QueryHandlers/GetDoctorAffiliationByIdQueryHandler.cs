using Conecti.Common.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.DoctorAffiliations.QueryHandlers;

public class GetDoctorAffiliationByIdQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration),
    IRequestHandler<GetDoctorAffiliationByIdQuery, GetDoctorAffiliationByIdResult>
{
    public async Task<GetDoctorAffiliationByIdResult> HandleAsync(GetDoctorAffiliationByIdQuery query)
    {
        string sql = $@"
                        SELECT
                            da.Id,
                            da.UserDoctorId,
		                    da.Active,
		                    da.CreatedOn AS StartDate
                            FROM DoctorAffiliations.DoctorAffiliation da
                            INNER JOIN Institutions.Institution i ON da.InstitutionId = i.Id
                            WHERE da.Id = @Id
                            AND da.InstitutionId = @InstitutionId
                            AND da.DeletedOn IS NULL
                            AND i.DeletedOn IS NULL;";

        using IDbConnection con = CreateConnection();
        var cmd = new CommandDefinition(sql, new { query.Id, query.InstitutionId }, commandType: CommandType.Text);

        var doctorAffiliation = await con.QuerySingleOrDefaultAsync<GetDoctorAffiliationByIdResult>(cmd).ConfigureAwait(false) 
            ?? throw new BusinessException("DoctorAffiliation.NotFound", "Vínculo de médico com instituição não encontrado.");
        
        return doctorAffiliation;
    }
}

public record GetDoctorAffiliationByIdResult : IRequestResult
{
    public Guid Id { get; init; }
    public string UserDoctorId { get; init; }
    public bool Active { get; init; }
    public DateTime StartDate { get; init; }
}

public record GetDoctorAffiliationByIdQuery(Guid Id, Guid InstitutionId) : IRequest<GetDoctorAffiliationByIdResult>;