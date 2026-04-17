using Branef.BRPlantao.Application.Common;
using Branef.BRPlantao.Domain.DutyAnnouncements.Enums;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Collections;
using Conecti.Common.Data;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.DutyApplications.QueryHandlers;

public class GetPendingDutyApplicationsByDoctorQueryHandler(
    IConfiguration configuration) : BaseDataAccess(configuration),
    IRequestHandler<GetPendingDutyApplicationsByDoctorQuery, GetPendingDutyApplicationsByDoctorResult>
{
    public async Task<GetPendingDutyApplicationsByDoctorResult> HandleAsync(GetPendingDutyApplicationsByDoctorQuery query)
    {
        if (string.IsNullOrWhiteSpace(query.UserDoctorAutenticatorId))
            throw new BusinessException("GetPendingDutyApplicationsByDoctor",
                "Necessário informar o UserDoctorAutenticatorId para buscar as candidaturas.");

        var orderBy = BuildOrder(query);

        string sql = $@"
                        WITH Records AS (

                            SELECT DISTINCT
                                   dapp.Id,
                                   dapp.[Status],
                                   da.Id AS DutyAnnouncementId,
                                   dd.[Value] AS DutyDefinitionValue,
                                   da.DutyExecutionDate,
                                   i.[Name] AS InstitutionName,
                                   ms.[Name] AS SpecialtyName,
                                   dd.[Name] AS DutyName,
                                   sh.Id AS ShiftId,
                                   sh.[Name] AS ShiftName,
                                   sh.StartTime AS ShiftStartTime,
                                   sh.EndTime AS ShiftEndTime,
                                   sh.ColorHex AS ShiftColorHex,
                                   sec.Id AS SectorId,
                                   sec.[Name] AS SectorName,
                                   ROW_NUMBER() OVER ({orderBy}) AS NumberLine,
                                   COUNT(*) OVER() AS TotalRows
                            FROM Duties.DutyApplication dapp WITH (NOLOCK)
                            INNER JOIN Duties.DutyAnnouncement da WITH (NOLOCK) ON da.Id = dapp.DutyAnnouncementId
                            INNER JOIN Duties.Duty d WITH (NOLOCK) ON d.Id = da.DutyId
                            INNER JOIN Duties.DutyDefinition dd WITH (NOLOCK) ON dd.Id = d.DutyDefinitionId
                            INNER JOIN Institutions.Institution i WITH (NOLOCK) ON i.Id = da.InstitutionId
                            INNER JOIN Institutions.[Shift] sh WITH (NOLOCK) ON sh.Id = dd.ShiftId
                            INNER JOIN Institutions.Sector sec WITH (NOLOCK) ON sec.Id = da.SectorId AND sec.DeletedOn IS NULL
                            INNER JOIN Users.[User] authUser WITH (NOLOCK) ON authUser.AutenticatorId = @UserDoctorAutenticatorId
                            LEFT JOIN MedicalSpecialties.MedicalSpecialty ms WITH (NOLOCK) ON ms.Id = dd.SpecialtyId AND ms.DeletedOn IS NULL
                            WHERE dapp.DeletedOn IS NULL
                              AND authUser.DeletedOn IS NULL
                              AND i.DeletedOn IS NULL
                              AND sh.DeletedOn IS NULL
                              AND dapp.InterestedUserDoctorId = authUser.Id
                              AND dapp.[Status] = 'PendingInstitutionApproval'
                        )

                        SELECT *
                        FROM Records
                        WHERE NumberLine BETWEEN @FirstResult AND @LastResult
                        ORDER BY NumberLine ASC;"
                        ;


        int? total = null;

        using IDbConnection con = CreateConnection();
        var rows = await con.QueryAsync(sql, query);

        var resultItems = new List<GetPendingDutyApplicationsByDoctorResultItem>();

        foreach (var row in rows)
        {
            total ??= (int)row.TotalRows;

            resultItems.Add(new GetPendingDutyApplicationsByDoctorResultItem
            {
                Id = (Guid)row.Id,
                DutyAnnouncementId = (Guid)row.DutyAnnouncementId,
                InstitutionName = (string)row.InstitutionName,
                SpecialtyName = row.SpecialtyName,
                DutyExecutionDate = (DateTime)row.DutyExecutionDate,
                DutyDefinitionValue = (decimal)row.DutyDefinitionValue,
                Status = Enum.Parse<DutyApplicationStatusEnum>((string)row.Status),
                ShiftId = (Guid)row.ShiftId,
                ShiftName = (string)row.ShiftName,
                DutyName = row.DutyName,
                ShiftStartTime = (TimeSpan)row.ShiftStartTime,
                ShiftEndTime = (TimeSpan)row.ShiftEndTime,
                ShiftColorHex = (string)row.ShiftColorHex,
                SectorId = (Guid)row.SectorId,
                SectorName = (string)row.SectorName,
            });
        }

        var result = new GetPendingDutyApplicationsByDoctorResult(resultItems)
        {
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = total ?? 0,
        };

        result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

        return result;
    }

    private static string BuildOrder(GetPendingDutyApplicationsByDoctorQuery query)
    {
        string column = query.OrderBy switch
        {
            GetDutyApplicationByDoctorOrderBy.DutyExecutionDate => "da.DutyExecutionDate",
            GetDutyApplicationByDoctorOrderBy.InstitutionName => "i.[Name]",
            GetDutyApplicationByDoctorOrderBy.DutyDefinitionValue => "dd.[Value]",
            _ => "da.DutyExecutionDate"
        };

        string direction = query.OrderByDirection == SortDirection.Asc
            ? "ASC"
            : "DESC";

        return $"ORDER BY {column} {direction}";
    }
}

public enum GetDutyApplicationByDoctorOrderBy
{
    DutyExecutionDate = 1,
    InstitutionName = 2,
    DutyDefinitionValue = 3
}

public record GetPendingDutyApplicationsByDoctorQuery : PaginationCriteriaRecordModel, IRequest<GetPendingDutyApplicationsByDoctorResult>
{
    [BindNever]
    public string? UserDoctorAutenticatorId { get; init; }

    public SortDirection? OrderByDirection { get; init; } = SortDirection.Desc;
    public GetDutyApplicationByDoctorOrderBy? OrderBy { get; init; } = GetDutyApplicationByDoctorOrderBy.DutyExecutionDate;
}

public class GetPendingDutyApplicationsByDoctorResult : PartialCollection<GetPendingDutyApplicationsByDoctorResultItem>, IRequestResult
{
    public GetPendingDutyApplicationsByDoctorResult() { }
    public GetPendingDutyApplicationsByDoctorResult(IEnumerable<GetPendingDutyApplicationsByDoctorResultItem> items) : base(items) { }

    public int TotalPages { get; set; }
    public int Page { get; init; }
    public int PageSize { get; init; }
}

public record GetPendingDutyApplicationsByDoctorResultItem
{
    public Guid Id { get; init; }
    public Guid DutyAnnouncementId { get; init; }
    public string InstitutionName { get; init; }
    public DateTime DutyExecutionDate { get; init; }
    public decimal DutyDefinitionValue { get; init; }
    public DutyApplicationStatusEnum Status { get; init; }
    public string DutyApplicationStatusDescription => Status.GetDescription();
    public string? DutyName { get; set; }
    public string? SpecialtyName { get; set; }
    public Guid ShiftId { get; init; }
    public string ShiftName { get; init; }
    public TimeSpan ShiftStartTime { get; init; }
    public TimeSpan ShiftEndTime { get; init; }
    public string? ShiftColorHex { get; init; }
    public Guid SectorId { get; init; }
    public string SectorName { get; init; }
}
