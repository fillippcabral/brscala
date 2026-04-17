using Branef.BRPlantao.Domain.Institutions.Enums;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace Branef.BRPlantao.Application.Sectors.QueryHandlers
{
    public class GetSectorsCategoriesQueryHandler(IConfiguration configuration)
    : BaseDataAccess(configuration), IRequestHandler<GetSectorsCategoriesQuery, GetSectorsCategoriesResult>
    {
        public async Task<GetSectorsCategoriesResult> HandleAsync(GetSectorsCategoriesQuery query)
        {

            using var con = CreateConnection();

            const string sql = @"SELECT Id, Name, MedicalComplexity 
                                 FROM Institutions.SectorCategory ORDER BY Name";

            var items = await con.QueryAsync<GetSectorsCategoriesItem>(sql);

            return new GetSectorsCategoriesResult(items);

        }

    }

    public record GetSectorsCategoriesQuery : IRequest<GetSectorsCategoriesResult>
    {
        public GetSectorsCategoriesQuery()
        {

        }
    }

    public class GetSectorsCategoriesResult : List<GetSectorsCategoriesItem>, IRequestResult
    {
        public GetSectorsCategoriesResult() { }


        public GetSectorsCategoriesResult(IEnumerable<GetSectorsCategoriesItem> items)
            : base(items)
        {
        }
    }

    public record GetSectorsCategoriesItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public MedicalComplexityEnum MedicalComplexity { get; set; }

    }
}
