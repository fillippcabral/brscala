using Conecti.Common.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.Sectors.QueryHandlers
{
    public class GetSectorByIdQueryHandler(IConfiguration configuration)
    : BaseDataAccess(configuration), IRequestHandler<GetSectorByIdQuery, GetSectorByIdResult>
    {
        public async Task<GetSectorByIdResult> HandleAsync(GetSectorByIdQuery query)
        {
            if (string.IsNullOrWhiteSpace(query.Id))
            {
                throw new BusinessException("Sector.InvalidId", "Id do setor é inválido.");
            }

            string sql = $@"               
                            SELECT isec.Id, 
                            isec.Name, 
                            isec.InstitutionId, 
                            isec.IsCriticalCare,
                            isec.UpdatedOn,
                            isec.CreatedOn,
                            isp.Name AS CategoryName,
                            isp.Id AS CategoryId
                            FROM Institutions.Sector isec
                            INNER JOIN Institutions.SectorCategory isp on isp.Id = isec.CategoryId
                            WHERE
                             isec.DeletedOn IS NULL
                            AND isec.Id = @Id";

            using var con = CreateConnection();
            var cmd = new CommandDefinition(sql, new { Id = query.Id }, commandType: CommandType.Text);

            var sector = await con.QuerySingleOrDefaultAsync<GetSectorByIdResult>(cmd).ConfigureAwait(false)
                ?? throw new BusinessException("Sector.NotFound", "Setor não encontrado.");

            return sector;
        }
    }

    public record GetSectorByIdQuery : IRequest<GetSectorByIdResult>
    {

        public GetSectorByIdQuery(string? id)
        {
            Id = id;
        }

        public string? Id { get; set; }

    }

    public class GetSectorByIdResult : IRequestResult
    {
        public Guid Id { get; set; }
        public Guid InstitutionId { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public bool IsCriticalCare { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}
