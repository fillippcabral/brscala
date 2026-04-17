using Branef.BRPlantao.Domain.DutyAnnouncements;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using System.Linq.Expressions;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.DutyAnnouncements.CommandHandlers;

public class RejectInterestedDoctorCommandHandler(
    IDutyAnnouncementRepository dutyAnnouncementRepository,
    IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<RejectInterestedDoctorCommand>
{
    private readonly IDutyAnnouncementRepository _dutyAnnouncementRepository = dutyAnnouncementRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(RejectInterestedDoctorCommand command)
    {
        var includes = new List<Expression<Func<DutyAnnouncement, object>>>() { a => a.Applications };

        var announcement = await _dutyAnnouncementRepository.GetByAsync(a => a.Id == command.Id && a.DeletedOn == null)
            ?? throw new NotFoundException("RejectInterestedDoctor", "Anúncio não encontrado.");

        if (announcement.Applications is null)
        {
            throw new NotFoundException("RejectInterestedDoctor", "Nenhuma candidatura encontrada para este anúncio.");
        }

        var application = announcement.Applications.FirstOrDefault(app => app.Id == command.DutyApplicationId)
            ?? throw new NotFoundException("RejectInterestedDoctor", "Candidatura não encontrada para este anúncio.");

        announcement.EnsureIsForPublic();
        announcement.EnsureIsPendingApproval();

        command.OldEntityJson = JsonSerializerUtils.SerializeEntity(application);

        application.Decline(command.Justification);
        announcement.RejectInterestedDoctor();

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _dutyAnnouncementRepository.UpdateAsync(announcement);
        unitOfWork.Complete();
    }
}

public record RejectInterestedDoctorRequest(string Justification) : ICommand;

[AuditLog(
description: "Profissional interessado recusado no anúncio de plantão.",
entityName: EntityNameConst.DUTY_ANNOUNCEMENT,
eventName: EventNameConst.UPDATE,
key: nameof(RejectInterestedDoctorCommand),
keyFields: nameof(Id))]
public record RejectInterestedDoctorCommand : ICommand, IAuditableCommand
{
    [JsonIgnore]
    public Guid Id { get; init; }

    public Guid DutyApplicationId { get; init; }
    public string Justification { get; init; }

    [JsonIgnore]
    public string? OldEntityJson { get; set; }
}
