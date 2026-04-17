using Branef.BRPlantao.Domain.DutyAnnouncements.Enums;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace Branef.BRPlantao.Application.DutyAnnouncements.QueryHandlers;

public class GetDutyApplicationsByAnnouncementIdQueryHandler(IConfiguration configuration)
    : BaseDataAccess(configuration), IRequestHandler<GetDutyApplicationsByAnnouncementIdQuery, GetDutyApplicationsByAnnouncementIdResult>
{
    public async Task<GetDutyApplicationsByAnnouncementIdResult> HandleAsync(GetDutyApplicationsByAnnouncementIdQuery query)
    {
        if (query.DutyAnnouncementId == Guid.Empty)
        {
            throw new BusinessException("GetDutyApplicationsByAnnouncementId", "Necessário informar o Id do anúncio.");
        }

        string sql = @"
            SELECT app.Id,
                   app.DutyAnnouncementId,
                   app.Status,
                   app.InterestedUserDoctorId,
                   u.[Name] AS InterestedUserDoctorName,
                   u.Email AS InterestedUserDoctorEmail,
                   u.Phone AS InterestedUserDoctorPhone,
                   app.Justification,
                   app.AppliedOn,
                   app.CreatedOn,
                   app.UpdatedOn
            FROM Duties.DutyApplication app WITH (NOLOCK)
            LEFT JOIN Users.[User] u WITH (NOLOCK) ON u.Id = app.InterestedUserDoctorId
            WHERE app.DutyAnnouncementId = @DutyAnnouncementId
            ORDER BY app.AppliedOn DESC;";

        using var con = CreateConnection();
        var rows = await con.QueryAsync(sql, new { query.DutyAnnouncementId });

        var result = new GetDutyApplicationsByAnnouncementIdResult();

        foreach (var row in rows)
        {
            result.Items.Add(new GetDutyApplicationsByAnnouncementIdItem
            {
                Id = (Guid)row.Id,
                DutyAnnouncementId = (Guid)row.DutyAnnouncementId,
                Status = Enum.Parse<DutyApplicationStatusEnum>((string)row.Status),
                InterestedUserDoctorId = (string)row.InterestedUserDoctorId,
                InterestedUserDoctorName = row.InterestedUserDoctorName as string,
                InterestedUserDoctorEmail = row.InterestedUserDoctorEmail as string,
                InterestedUserDoctorPhone = row.InterestedUserDoctorPhone as string,
                Justification = row.Justification as string,
                AppliedOn = (DateTime)row.AppliedOn,
                CreatedOn = (DateTime)row.CreatedOn,
                UpdatedOn = row.UpdatedOn as DateTime?
            });
        }

        return result;
    }
}

public record GetDutyApplicationsByAnnouncementIdQuery : IRequest<GetDutyApplicationsByAnnouncementIdResult>
{
    public Guid DutyAnnouncementId { get; set; }
}

public record GetDutyApplicationsByAnnouncementIdResult : IRequestResult
{
    public List<GetDutyApplicationsByAnnouncementIdItem> Items { get; set; } = [];
}

public record GetDutyApplicationsByAnnouncementIdItem
{
    public Guid Id { get; set; }
    public Guid DutyAnnouncementId { get; set; }
    public DutyApplicationStatusEnum Status { get; set; }
    public string StatusDescription => Status.GetDescription();
    public string InterestedUserDoctorId { get; set; } = string.Empty;
    public string? InterestedUserDoctorName { get; set; }
    public string? InterestedUserDoctorEmail { get; set; }
    public string? InterestedUserDoctorPhone { get; set; }
    public string? Justification { get; set; }
    public DateTime AppliedOn { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? UpdatedOn { get; set; }
}
