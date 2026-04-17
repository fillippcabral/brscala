using System.Text;

namespace Branef.BRPlantao.Application.Reports.Sql;

internal static class AnnouncementHistoryReportSql
{
    private const string SelectColumns = @"
                                da.Id,
                                da.DutyExecutionDate,
                                da.AnnouncementTargetType,
                                sh.Id AS ShiftId,
                                sh.[Name] AS ShiftName,
                                sh.StartTime AS ShiftStartTime,
                                sh.EndTime AS ShiftEndTime,
                                sh.ColorHex AS ShiftColorHex,
                                sec.[Name] AS SectorName,
                                dd.[Value],
                                u.[Name] AS DoctorName,
                                u.Email AS DoctorEmail,
                                u.Id AS DoctorId,
                                ud.CRM AS DoctorCRM,
                                st.Acronym AS DoctorState,
                                responsible.ResponsibleUserName,
                                responsible.ResponsibleUserEmail";

    private const string FromAndJoins = @"
                            FROM Duties.DutyAnnouncement da
                            INNER JOIN Duties.Duty d ON da.DutyId = d.Id
                            INNER JOIN Duties.DutyDefinition dd ON d.DutyDefinitionId = dd.Id
                            INNER JOIN Institutions.[Shift] sh ON dd.ShiftId = sh.Id
                            INNER JOIN Institutions.Sector sec ON dd.SectorId = sec.Id
                            OUTER APPLY (
                                SELECT TOP 1 app.InterestedUserDoctorId
                                FROM Duties.DutyApplication app
                                WHERE app.DutyAnnouncementId = da.Id
                                  AND app.DeletedOn IS NULL
                                ORDER BY app.CreatedOn DESC
                            ) app
                            LEFT JOIN Users.[User] u ON u.Id = COALESCE(app.InterestedUserDoctorId, da.TargetUserDoctorId)
                                AND u.DeletedOn IS NULL
                            LEFT JOIN Users.UserDoctor ud ON ud.Id = u.Id
                            LEFT JOIN Localities.[State] st ON st.Id = ud.StateId
                                AND st.DeletedOn IS NULL
                            OUTER APPLY (
                                SELECT TOP 1 al.UserAutenticatorId
                                FROM AuditLogs.AuditLog al
                                WHERE TRY_CAST(al.EntityId AS uniqueidentifier) = da.Id
                                ORDER BY al.CreatedOn ASC
                            ) al
                            OUTER APPLY (
                                SELECT TOP 1
                                    u.[Name] AS ResponsibleUserName,
                                    u.Email AS ResponsibleUserEmail
                                FROM Users.[User] u
                                WHERE u.AutenticatorId = al.UserAutenticatorId
                                  AND u.DeletedOn IS NULL
                                ORDER BY u.CreatedOn ASC
                            ) responsible";

    private const string BaseWhere = @"
                            WHERE dd.InstitutionId = @InstitutionId
                            AND da.DeletedOn  IS NULL
                            AND sh.DeletedOn  IS NULL
                            AND sec.DeletedOn IS NULL";

    public static string BuildPaginatedQuery(string conditions) => $@"
                        WITH Records AS (
                            SELECT
                                {SelectColumns},
                                ROW_NUMBER() OVER (ORDER BY da.DutyExecutionDate DESC, sh.StartTime) AS NumberLine,
                                COUNT(*) OVER() AS TotalRows
                            {FromAndJoins}
                            {BaseWhere}
                            {conditions}
                        )
                        SELECT *
                        FROM Records
                        WHERE NumberLine BETWEEN @FirstResult AND @LastResult
                        ORDER BY NumberLine ASC;";

    public static string BuildExportQuery(string conditions) => $@"
                        SELECT
                            {SelectColumns}
                        {FromAndJoins}
                        {BaseWhere}
                        {conditions}
                        ORDER BY da.DutyExecutionDate DESC, sh.StartTime;";

    public static string BuildConditions(
        string? search, string? userDoctorId, Guid? shiftId, Guid? sectorId,
        int? month, int? year)
    {
        var sb = new StringBuilder();

        if (month.HasValue)
            sb.Append(" AND MONTH(da.DutyExecutionDate) = @Month");

        if (year.HasValue)
            sb.Append(" AND YEAR(da.DutyExecutionDate) = @Year");

        if (!string.IsNullOrWhiteSpace(search))
            sb.Append(" AND u.[Name] LIKE @SearchFormatted");

        if (!string.IsNullOrEmpty(userDoctorId))
            sb.Append(" AND (app.InterestedUserDoctorId = @UserDoctorId OR da.TargetUserDoctorId = @UserDoctorId)");

        if (shiftId.HasValue)
            sb.Append(" AND sh.Id = @ShiftId");

        if (sectorId.HasValue)
            sb.Append(" AND sec.Id = @SectorId");

        return sb.ToString();
    }
}
