using Branef.BRPlantao.Domain.Institutions.Enums;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.Institutions.QueryHandlers;

public class GetInstitutionByIdQueryHandler(IConfiguration configuration) : BaseDataAccess(configuration), IRequestHandler<GetInstitutionByIdQuery, GetInstitutionByIdResult>
{
    public async Task<GetInstitutionByIdResult> HandleAsync(GetInstitutionByIdQuery query)
    {
        if (string.IsNullOrWhiteSpace(query.Id))
        {
            throw new BusinessException("GetInstitutionById", "Id da instituição inválida.");
        }

        const string sql = @"SELECT 
                                i.Id,
                                i.[Name],
                                i.ManagementType,
                                i.Active,
                                COALESCE(pi.CNPJ, hi.CNPJ, ui.CNPJ, NULL) AS CNPJ,
                                i.StateId,
                                s.[Name] AS StateName,
                                i.CityId,
                                c.[Name] AS CityName,
                                pub.PublicBond,
                                ui.ParentInstitutionId,
                                i.Zipcode,
                                i.Street,
                                i.Neighborhood,
                                i.Complement,
                                i.[Number],
                                i.CreatedOn,
                                i.UpdatedOn
                            FROM Institutions.Institution i WITH (NOLOCK)
                            LEFT JOIN Institutions.PrivateInstitution pi ON pi.Id = i.Id
                            LEFT JOIN Institutions.HeadInstitution hi ON hi.Id = i.Id
                            LEFT JOIN Institutions.UnitInstitution ui ON ui.Id = i.Id
                            LEFT JOIN Institutions.PublicInstitution pub ON pub.Id = i.Id
                            LEFT JOIN Localities.City c ON c.Id = i.CityId
                            LEFT JOIN Localities.[State] s ON s.Id = i.StateId
                            WHERE i.DeletedOn IS NULL AND i.Id = @Id";

        using var con = CreateConnection();
        var cmd = new CommandDefinition(sql, new { Id = query.Id }, commandType: CommandType.Text);

        var institution = await con.QuerySingleOrDefaultAsync<GetInstitutionByIdResult>(cmd).ConfigureAwait(false) 
            ?? throw new BusinessException("Institution.NotFound", "Instituição não encontrada.");

        return institution;
    }
}

public record GetInstitutionByIdResult : IRequestResult
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ManagementTypeEnum ManagementType { get; set; }
    public string? ManagementTypeDescription => ManagementType.GetDescription();
    public bool Active { get; set; }
    public string? CNPJ { get; set; }
    public int? StateId { get; set; }
    public string? StateName { get; set; }
    public int? CityId { get; set; }
    public string? CityName { get; set; }
    public PublicBondEnum? PublicBond { get; set; }
    public Guid? ParentInstitutionId { get; set; }
    public string? Zipcode { get; set; }
    public string? Street { get; set; }
    public string? Neighborhood { get; set; }
    public string? Complement { get; set; }
    public int? Number { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime UpdatedOn { get; set; }
}

public record GetInstitutionByIdQuery : IRequest<GetInstitutionByIdResult>
{
    public GetInstitutionByIdQuery(string? id)
    {
        Id = id;
    }

    public string? Id { get; set; }
}