using Branef.BRPlantao.Domain.DoctorAffiliations.Events;
using Branef.BRPlantao.Domain.DutyAnnouncements;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Cqrs.Commands;
using Conecti.Cqrs.Events;
using Conecti.Data;
using System.Linq.Expressions;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.DutyAnnouncements.CommandHandlers;

public class AcceptInterestedDoctorCommandHandler(
    IDutyAnnouncementRepository dutyAnnouncementRepository,
    IUnitOfWorkFactory unitOfWorkFactory,
    IEventBus eventBus) : ICommandHandler<AcceptInterestedDoctorCommand>
{
    private readonly IDutyAnnouncementRepository _dutyAnnouncementRepository = dutyAnnouncementRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;
    private readonly IEventBus _eventBus = eventBus;

    public async Task HandleAsync(AcceptInterestedDoctorCommand command)
    {
        var includes = new List<Expression<Func<DutyAnnouncement, object>>>() { a => a.Applications };

        var announcement = await _dutyAnnouncementRepository.GetByAsync(a => a.Id == command.Id && a.DeletedOn == null, includes)
            ?? throw new NotFoundException("AcceptInterestedDoctor", "Anúncio não encontrado.");

        if (announcement.Applications is null)
        {
            throw new NotFoundException("AcceptInterestedDoctor", "Nenhuma candidatura encontrada para este anúncio.");
        }

        var application = announcement.Applications.FirstOrDefault(app => app.Id == command.DutyApplicationId)
            ?? throw new NotFoundException("AcceptInterestedDoctor", "Candidatura não encontrada para este anúncio.");

        announcement.EnsureIsForPublic();
        announcement.EnsureIsPendingApproval();

        command.OldEntityJson = JsonSerializerUtils.SerializeEntity(application);

        application.Accept();
        announcement.Close();

        if (command.ShouldAffiliateDoctor)
        {
            await _eventBus.PublishAsync(new DoctorAffiliationCreatedEvent(announcement.InstitutionId, application.InterestedUserDoctorId, null));
        }

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _dutyAnnouncementRepository.UpdateAsync(announcement);
        unitOfWork.Complete();
    }
}

public record AcceptInterestedDoctorRequest(bool ShouldAffiliateDoctor);

[AuditLog(
description: "Profissional interessado aceito no anúncio de plantão.",
entityName: EntityNameConst.DUTY_APPLICATION,
eventName: EventNameConst.UPDATE,
key: nameof(AcceptInterestedDoctorCommand),
keyFields: nameof(Id))]
public record AcceptInterestedDoctorCommand : ICommand, IAuditableCommand
{
    [JsonIgnore]
    public Guid Id { get; init; }

    public Guid DutyApplicationId { get; init; }
    public bool ShouldAffiliateDoctor { get; init; }

    [JsonIgnore]
    public string? OldEntityJson { get; set; }
}