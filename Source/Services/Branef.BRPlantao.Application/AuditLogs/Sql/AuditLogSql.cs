using System.Text;
using Branef.BRPlantao.Domain.Institutions.Enums;

namespace Branef.BRPlantao.Application.AuditLogs.Sql;

internal static class AuditLogSql
{
    private const string SelectColumns = @"
                        au.Id,
                        au.ApplicationType,
                        au.EntityId,
                        au.ParentEntityId,
                        au.UserAutenticatorId,
                        u.[Name] AS UserName,
                        u.Email AS UserEmail,
                        au.EntityName,
                        au.EventName,
                        au.ClientIpAddress,
                        au.KeyName,
                        au.[Description],
                        au.[Message],
                        au.OldValue,
                        au.CurrentValue,
                        au.CreatedOn";

    public static string BuildPaginatedQuery(string conditions) => $@"
                WITH Records AS (
                        SELECT 
                        {SelectColumns},
                        ROW_NUMBER() OVER (ORDER BY au.CreatedOn DESC) AS NumberLine,
                        COUNT(*) OVER() AS TotalRows
                     FROM AuditLogs.AuditLog au
                     OUTER APPLY (
                            SELECT TOP 1 [Name], Email
                            FROM Users.[User]
                            WHERE AutenticatorId = au.UserAutenticatorId
                        ) u
                    WHERE 1=1
                    {conditions}
                )
                SELECT *
                FROM Records
                WHERE NumberLine BETWEEN @FirstResult AND @LastResult
                ORDER BY NumberLine ASC;";

    public static string BuildExportQuery(string conditions) => $@"
                SELECT
                    {SelectColumns}
                FROM AuditLogs.AuditLog au
                OUTER APPLY (
                    SELECT TOP 1 [Name], Email
                    FROM Users.[User]
                    WHERE AutenticatorId = au.UserAutenticatorId
                ) u
                WHERE 1=1
                {conditions}
                ORDER BY au.CreatedOn DESC;";

    public static string BuildConditions(DateTime? startDate, DateTime? endDate, Guid? institutionId, ManagementTypeEnum? managementType, string? entityName)
    {
        var sb = new StringBuilder();

        if (startDate.HasValue)
            sb.Append(" AND au.CreatedOn >= @StartDate");

        if (endDate.HasValue)
            sb.Append(" AND au.CreatedOn < @EndDate");

        if (institutionId.HasValue)
            sb.Append(" AND au.InstitutionId = @InstitutionId");

        if (managementType.HasValue)
            sb.Append(" AND au.ManagementType = @ManagementType");

        if (!string.IsNullOrWhiteSpace(entityName))
            sb.Append(" AND au.EntityName LIKE '%' + @EntityName + '%'");

        return sb.ToString();
    }
}
