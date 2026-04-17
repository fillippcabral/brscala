using Branef.BRPlantao.Application.Reports.QueryHandlers;
using Branef.BRPlantao.Domain.Reports;
using Branef.BRPlantao.Domain.Reports.Enums;
using Branef.BRPlantao.Domain.Reports.Events;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Events;
using Conecti.Data;

namespace Branef.BRPlantao.Application.Reports.CommandHandlers
{
    public class ExportDutyAnnouncementHistoryCommandHandler(
        IExportRequestRepository exportRequestRepository,
        IEventBus eventBus,
        IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<ExportDutyAnnouncementHistoryCommand>
    {
        private readonly IExportRequestRepository _exportRequestRepository = exportRequestRepository;
        private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;
        private readonly IEventBus _eventBus = eventBus;

        public async Task HandleAsync(ExportDutyAnnouncementHistoryCommand command)
        {
            var query = new ExportDutyAnnouncementHistoryQuery
            {
                InstitutionId = command.InstitutionId,
                Month = command.Month,
                Year = command.Year,
                Search = command.Search,
                UserDoctorId = command.UserDoctorId,
                ShiftId = command.ShiftId,
                SectorId = command.SectorId,
            };

            var queryParameters = JsonSerializerUtils.SerializeEntity(query);

            var exportRequest =
                new ExportRequest(command.InstitutionId, nameof(ExportDutyAnnouncementHistoryQuery), queryParameters, command.RequestUserAuthenticatorId, ExportReportTypeEnum.AnnouncementHistory);

            using (var unitOfWork = _unitOfWorkFactory.Get(true))
            {
                await _exportRequestRepository.AddAsync(exportRequest);
                command.Id = exportRequest.Id;
                unitOfWork.Complete();
            }

            await _eventBus.PublishAsync(new ExportRequestCreatedEvent(exportRequest.Id));
        }
    }

    public record ExportDutyAnnouncementHistoryRequest(Guid InstitutionId, int? Month, int? Year, string? Search, string? UserDoctorId, Guid? ShiftId, Guid? SectorId);

    [AuditLog(
    description: "Solicitação de Exportação de Histórico de Anúncios de Plantão Criada",
    entityName: EntityNameConst.EXPORT_REQUEST,
    eventName: EventNameConst.CREATE,
    key: nameof(ExportDutyAnnouncementHistoryCommand),
    keyFields: nameof(Id))]
    public record ExportDutyAnnouncementHistoryCommand : ICommand
    {
        public Guid Id { get; set; }
        public Guid InstitutionId { get; set; }
        public int? Month { get; init; }
        public int? Year { get; init; }
        public string? Search { get; init; }
        public string? UserDoctorId { get; init; }
        public Guid? ShiftId { get; init; }
        public Guid? SectorId { get; init; }
        public string RequestUserAuthenticatorId { get; set; }
    }
}
