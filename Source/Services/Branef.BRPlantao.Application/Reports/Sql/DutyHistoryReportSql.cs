using System.Text;

namespace Branef.BRPlantao.Application.Reports.Sql;

internal static class DutyHistoryReportSql
{
    private const string SelectColumns = @"
                                d.Id,
                                d.ExecutionDate,
                                u.[Name] AS DoctorName,
                                u.Email AS DoctorEmail,
                                u.Id AS DoctorId,
                                sh.Id AS ShiftId,
                                sh.[Name] AS ShiftName,
                                sh.StartTime AS ShiftStartTime,
                                sh.EndTime AS ShiftEndTime,
                                sh.ColorHex AS ShiftColorHex,
                                ms.[Name] AS SpecialtyName,
                                sec.[Name] AS SectorName,
                                dd.[Value]";

    private const string FromAndJoins = @"
                            FROM Duties.Duty d
                            INNER JOIN Duties.DutyDefinition dd  ON d.DutyDefinitionId = dd.Id
                            INNER JOIN Institutions.[Shift] sh  ON dd.ShiftId  = sh.Id
                            INNER JOIN Institutions.Sector sec ON dd.SectorId = sec.Id
                            INNER JOIN MedicalSpecialties.MedicalSpecialty ms  ON dd.SpecialtyId = ms.Id
                            INNER JOIN Users.[User] u   ON d.UserDoctorId = u.Id";

    private const string BaseWhere = @"
                            WHERE dd.InstitutionId = @InstitutionId
                            AND d.UserDoctorId IS NOT NULL
                            AND u.DeletedOn IS NULL
                            AND sh.DeletedOn IS NULL
                            AND sec.DeletedOn IS NULL
                            AND ms.DeletedOn IS NULL";

    public static string BuildPaginatedQuery(string conditions) => $@"
                        WITH Records AS (
                            SELECT
                                {SelectColumns},
                                ROW_NUMBER() OVER (ORDER BY d.ExecutionDate DESC, sh.StartTime) AS NumberLine,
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
                        ORDER BY d.ExecutionDate DESC, sh.StartTime;";

    public static string BuildConditions(
        string? search, string? userDoctorId, Guid? shiftId, int? specialtyId, Guid? sectorId,
        int? month, int? year)
    {
        var sb = new StringBuilder();

        if (month.HasValue)
            sb.Append(" AND MONTH(d.ExecutionDate) = @Month");

        if (year.HasValue)
            sb.Append(" AND YEAR(d.ExecutionDate) = @Year");

        if (!string.IsNullOrWhiteSpace(search))
            sb.Append(" AND u.[Name] LIKE @SearchFormatted");

        if (!string.IsNullOrEmpty(userDoctorId))
            sb.Append(" AND d.UserDoctorId = @UserDoctorId");

        if (shiftId.HasValue)
            sb.Append(" AND sh.Id = @ShiftId");

        if (specialtyId.HasValue)
            sb.Append(" AND ms.Id = @SpecialtyId");

        if (sectorId.HasValue)
            sb.Append(" AND sec.Id = @SectorId");

        return sb.ToString();
    }
}
