using Branef.BRPlantao.Domain.Reports;
using Branef.BRPlantao.Domain.Reports.Enums;
using Branef.BRPlantao.Domain.Reports.Events;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Events;
using Conecti.Data;

namespace Branef.BRPlantao.Application.AuditLogs.CommandHandlers
{
    public class ExportAuditLogsCommandHandler(
        IExportRequestRepository exportRequestRepository,
        IEventBus eventBus,
        IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<ExportAuditLogsCommand>
    {
        private readonly IExportRequestRepository _exportRequestRepository = exportRequestRepository;
        private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;
        private readonly IEventBus _eventBus = eventBus;

        public async Task HandleAsync(ExportAuditLogsCommand command)
        {
            var query = new ExportAuditLogsQuery
            {
                EndDate = command.EndDate,
                StartDate = command.StartDate,
            };

            var queryParameters = JsonSerializerUtils.SerializeEntity(query);

            var exportRequest =
                new ExportRequest(command.InstitutionId, nameof(ExportAuditLogsQuery), queryParameters, command.RequestUserAuthenticatorId, ExportReportTypeEnum.AuditLogs);

            using (var unitOfWork = _unitOfWorkFactory.Get(true))
            {
                await _exportRequestRepository.AddAsync(exportRequest);
                command.Id = exportRequest.Id;
                unitOfWork.Complete();
            }

            await _eventBus.PublishAsync(new ExportRequestCreatedEvent(exportRequest.Id));
        }
    }

    public record ExportAuditLogsRequest(Guid? InstitutionId, DateTime? StartDate, DateTime? EndDate);

    [AuditLog(
    description: "Solicitação de Exportação de Logs de Auditoria Criada",
    entityName: EntityNameConst.EXPORT_REQUEST,
    eventName: EventNameConst.CREATE,
    key: nameof(ExportAuditLogsCommand),
    keyFields: nameof(Id))]
    public record ExportAuditLogsCommand : ICommand
    {
        public Guid Id { get; set; }
        public Guid? InstitutionId { get; set; }
        public DateTime? StartDate { get; init; }
        public DateTime? EndDate { get; init; }

        public string RequestUserAuthenticatorId { get; set; }

    }
}
