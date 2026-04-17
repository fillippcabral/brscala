using Branef.BRPlantao.Application.AuditLogs.Sql;
using Branef.BRPlantao.Application.Common;
using Branef.BRPlantao.Domain.Institutions.Enums;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Collections;
using Conecti.Cqrs.Requests;
using Conecti.Data;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace Branef.BRPlantao.Application.AuditLogs
{
    public class GetAuditLogsQueryHandler(
    IConfiguration configuration) : BaseDataAccess(configuration),
    IRequestHandler<GetAuditLogsQuery, GetAuditLogsResult>
    {

        public async Task<GetAuditLogsResult> HandleAsync(GetAuditLogsQuery query)
        {
            string conditions = AuditLogSql.BuildConditions(
                query.StartDate,
                query.EndDate,
                query.InstitutionId,
                query.ManagementType,
                query.EntityName);
            string sql = AuditLogSql.BuildPaginatedQuery(conditions);

            int? total = null;

            using IDbConnection con = CreateConnection();
            var rows = await con.QueryAsync(sql, query);

            var resultItems = new List<GetAuditLogsItemResult>();

            foreach (var row in rows)
            {
                total ??= (int)row.TotalRows;

                resultItems.Add(new GetAuditLogsItemResult
                {
                    Id = (Guid)row.Id,
                    ApplicationType = (string)row.ApplicationType,
                    EntityId = (string)row.EntityId,
                    ParentEntityId = (string)row.ParentEntityId,
                    UserAutenticatorId = (string)row.UserAutenticatorId,
                    UserName = (string)row.UserName,
                    UserEmail = (string)row.UserEmail,
                    EntityName = (string)row.EntityName,
                    EventName = (string)row.EventName,
                    ClientIpAddress = (string)row.ClientIpAddress,
                    KeyName = (string)row.KeyName,
                    Description = (string)row.Description,
                    Message = (string)row.Message,
                    OldValue = JsonSerializerUtils.DeserializeJson(row.OldValue),
                    CurrentValue = JsonSerializerUtils.DeserializeJson(row.CurrentValue),
                    CreatedOn = (DateTime)row.CreatedOn
                });
            }

            var result = new GetAuditLogsResult(resultItems)
            {
                Page = query.Page,
                PageSize = query.PageSize,
                TotalCount = total ?? 0
            };

            result.TotalPages = (int)Math.Ceiling((double)result.TotalCount / result.PageSize);

            return result;
        }

    }

    public class GetAuditLogsResult : PartialCollection<GetAuditLogsItemResult>, IRequestResult
    {
        public GetAuditLogsResult() { }
        public GetAuditLogsResult(IEnumerable<GetAuditLogsItemResult> items) : base(items) { }

        public int TotalPages { get; set; }
        public int Page { get; init; }
        public int PageSize { get; init; }
        
    }

    public record GetAuditLogsItemResult()
    {
        public Guid Id { get; init; }
        public string ApplicationType { get; init; }
        public string EntityId { get; init; }
        public string ParentEntityId { get; init; }
        public string UserAutenticatorId { get; init; }
        public string UserName { get; init; }
        public string UserEmail { get; init; }
        public string EntityName { get; init; }
        public string EventName { get; init; }
        public string ClientIpAddress { get; init; }
        public string KeyName { get; init; }
        public string Description { get; init; }
        public string Message { get; init; }
        public object? OldValue { get; init; }
        public object? CurrentValue { get; init; }
        public DateTime CreatedOn { get; init; }
    }

    public record GetAuditLogsQuery : PaginationCriteriaRecordModel, IRequest<GetAuditLogsResult>
    {
        public Guid? InstitutionId { get; init; }
        public ManagementTypeEnum? ManagementType { get; init; }
        public string? EntityName { get => _entityName; init => _entityName = value?.Trim(); }
        public DateTime? StartDate { get => _startDate; init => _startDate = value?.Date; }
        public DateTime? EndDate { get => _endDate; init => _endDate = value?.Date.AddDays(1); }

        #region backing fields

        private DateTime? _startDate;
        private DateTime? _endDate;
        private string? _entityName;

        #endregion
    }
}