using Branef.BRPlantao.Domain.Institutions.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace Branef.BRPlantao.Application.Groups.QueryHandlers;

public class GetGroupByIdQueryHandler(IConfiguration configuration)
: BaseDataAccess(configuration), IRequestHandler<GetGroupByIdQuery, GetGroupByIdResult>
{
    public async Task<GetGroupByIdResult> HandleAsync(GetGroupByIdQuery query)
    {
        if (string.IsNullOrWhiteSpace(query.Id))
        {
            throw new BusinessException("Group.InvalidId", "Id do grupo é inválido.");
        }

        var sql = @"
                    SELECT 
                    g.Id, 
                    g.Name, 
                    g.Description, 
                    g.InstitutionId, 
                    g.SpecialtyId, 
                    ms.Name AS SpecialtyName,
                    g.SectorId,
                    s.[Name] AS SectorName,
                    g.[Type], 
                    g.UpdatedOn, 
                    g.CreatedOn, 
                    s.[Name] AS SectorName
                FROM Institutions.[Group] g
                LEFT JOIN Institutions.Sector s ON s.Id = g.SectorId
                LEFT JOIN MedicalSpecialties.MedicalSpecialty ms ON ms.Id = g.SpecialtyId
                WHERE g.DeletedOn IS NULL 
                AND g.Id = @Id;

                  SELECT 
                      gm.Id, 
                      gm.GroupId, 
                      gm.DoctorAffiliationId, 
                      gm.BindingDate, 
                      u.Name AS DoctorName, 
                      u.Email AS DoctorEmail, 
                      u.Phone AS DoctorPhone
                  FROM Institutions.GroupMember gm
                  INNER JOIN DoctorAffiliations.DoctorAffiliation da ON da.Id = gm.DoctorAffiliationId
                  INNER JOIN Users.[User] u ON u.Id = da.UserDoctorId
                  WHERE gm.GroupId = @Id
                  AND gm.DeletedOn IS NULL
                  ORDER BY u.Name ASC;";

        using var con = CreateConnection();

        using var multi = await con.QueryMultipleAsync(sql, new { Id = query.Id });

        var result = await multi.ReadFirstOrDefaultAsync<GetGroupByIdResult>();

        if (result == null)
            throw new NotFoundException("Group.NotFound", "Grupo não encontrado.");

        result.Members = (await multi.ReadAsync<GroupMemberItemResult>()).ToList();

        return result;
    }
}

public record GetGroupByIdQuery : IRequest<GetGroupByIdResult>
{
    public GetGroupByIdQuery(string? id)
    {
        Id = id;
    }

    public string? Id { get; set; }
}

public record GetGroupByIdResult : IRequestResult
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public Guid InstitutionId { get; set; }
    public int? SpecialtyId { get; set; }
    public string? SpecialtyName { get; set; }
    public Guid? SectorId { get; set; }
    public string SectorName { get; set; }
    public GroupTypeEnum Type { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime UpdatedOn { get; set; }
    public DateTime? DeletedOn { get; set; }
    public List<GroupMemberItemResult> Members { get; set; }
}

public class GroupMemberItemResult
{
    public Guid Id { get; set; }
    public Guid GroupId { get; set; }
    public Guid DoctorAffiliationId { get; set; }
    public DateTime BindingDate { get; set; }
    public string DoctorName { get; set; }
    public string DoctorEmail { get; set; }
    public string? DoctorPhone { get; set; }
}




