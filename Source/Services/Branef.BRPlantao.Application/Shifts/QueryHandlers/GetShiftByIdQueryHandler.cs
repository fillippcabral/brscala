using Branef.BRPlantao.Application.Shifts.Models;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.Shifts.QueryHandlers;

public class GetShiftByIdQueryHandler(IConfiguration configuration)
    : BaseDataAccess(configuration), IRequestHandler<GetShiftByIdQuery, GetShiftByIdResult>
{
    public async Task<GetShiftByIdResult> HandleAsync(GetShiftByIdQuery query)
    {
        if (query.Id == Guid.Empty)
        {
            throw new BusinessException("Shift.InvalidId", "Id do turno é inválido.");
        }

        string sql = @"
                SELECT 
                    s.Id,
                    s.InstitutionId,
                    s.Name,
                    s.ColorHex,
                    s.StartTime,
                    s.EndTime,
                    s.CreatedOn,
                    s.UpdatedOn
                FROM Institutions.Shift s
                WHERE s.DeletedOn IS NULL
                  AND s.Id = @Id";

        using var con = CreateConnection();
        var cmd = new CommandDefinition(sql, new { Id = query.Id }, commandType: CommandType.Text);

        var shift = await con.QuerySingleOrDefaultAsync<GetShiftByIdResult>(cmd).ConfigureAwait(false)
            ?? throw new NotFoundException("Shift.NotFound", "Turno não encontrado.");

        return shift;
    }
}

public record GetShiftByIdQuery(Guid Id) : IRequest<GetShiftByIdResult>;

public record GetShiftByIdResult : ShiftModel, IRequestResult;

