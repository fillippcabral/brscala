using Conecti.Common.Collections;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.Localities.QueryHandlers;

public class GetCitiesQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration), IRequestHandler<GetCitiesQuery, GetCitiesQueryResponse>
{
    public async Task<GetCitiesQueryResponse> HandleAsync(GetCitiesQuery query)
    {
        const string sql = @"SELECT * FROM Localities.[City] c WHERE c.StateId = @StateId AND c.DeletedOn IS NULL";

        using var con = CreateConnection();
        var cmd = new CommandDefinition(sql, new { query.StateId }, commandType: CommandType.Text);

        var cities = await con.QueryAsync<GetCitiesItem>(cmd).ConfigureAwait(false);
        return new GetCitiesQueryResponse(cities.ToList());
    }
}

public record GetCitiesQuery(int StateId) : IRequest<GetCitiesQueryResponse>;

public class GetCitiesQueryResponse : PartialCollection<GetCitiesItem>, IRequestResult
{
    public GetCitiesQueryResponse() { }

    public GetCitiesQueryResponse(IList<GetCitiesItem> items) : base(items)
    {
    }
}

public record GetCitiesItem
{
    public int Id { get; set; }
    public int StateId { get; set; }
    public string Name { get; set; }
}