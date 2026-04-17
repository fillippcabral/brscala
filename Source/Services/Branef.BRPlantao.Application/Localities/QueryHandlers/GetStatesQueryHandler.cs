using Conecti.Common.Collections;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.Localities.QueryHandlers;

public class GetStatesQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration), IRequestHandler<GetStatesQuery, GetStatesQueryResponse>
{
    public async Task<GetStatesQueryResponse> HandleAsync(GetStatesQuery query)
    {
        const string sql = @"SELECT * FROM Localities.[State] s WHERE s.DeletedOn IS NULL";

        using var con = CreateConnection();
        var cmd = new CommandDefinition(sql, commandType: CommandType.Text);

        var states = await con.QueryAsync<GetStatesItem>(cmd).ConfigureAwait(false);
        return new GetStatesQueryResponse(states.ToList());
    }
}

public record GetStatesQuery : IRequest<GetStatesQueryResponse>;

public class GetStatesQueryResponse : PartialCollection<GetStatesItem>, IRequestResult
{
    public GetStatesQueryResponse() { }

    public GetStatesQueryResponse(IList<GetStatesItem> items) : base(items)
    {
    }
}

public record GetStatesItem
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Acronym { get; set; }
}