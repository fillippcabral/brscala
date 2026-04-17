using Branef.BRPlantao.Domain.DutyAnnouncements;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.DutyAnnouncements.CommandHandlers;

public class ResumeDutyAnnouncementCommandHandler(
    IDutyAnnouncementRepository dutyAnnouncementRepository,
    IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<ResumeDutyAnnouncementCommand>
{
    private readonly IDutyAnnouncementRepository _dutyAnnouncementRepository = dutyAnnouncementRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(ResumeDutyAnnouncementCommand command)
    {
        var announcement = await _dutyAnnouncementRepository.GetByAsync(a => a.Id == command.Id && a.DeletedOn == null)
            ?? throw new NotFoundException("ResumeDutyAnnouncement", "Anúncio não encontrado.");

        command.OldEntityJson = JsonSerializerUtils.SerializeEntity(announcement);

        announcement.Resume();

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _dutyAnnouncementRepository.UpdateAsync(announcement);
        unitOfWork.Complete();
    }
}

[AuditLog(
description: "Anúncio/Troca de plantão retomado.",
entityName: EntityNameConst.DUTY_ANNOUNCEMENT,
eventName: EventNameConst.UPDATE,
key: nameof(CreateDutyAnnouncementCommand),
keyFields: nameof(Id))]
public record ResumeDutyAnnouncementCommand : ICommand, IAuditableCommand
{
    [JsonIgnore]
    public Guid Id { get; init; }

    [JsonIgnore]
    public string? OldEntityJson { get; set; }
}