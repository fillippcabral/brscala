using Branef.BRPlantao.Domain.DutyAnnouncements;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;

namespace Branef.BRPlantao.Application.DutyAnnouncements.CommandHandlers;

public class RemoveDutyAnnouncementCommandHandler(
    IDutyAnnouncementRepository dutyAnnouncementRepository,
    IUnitOfWorkFactory unitOfWorkFactory) : ICommandHandler<RemoveDutyAnnouncementCommand>
{
    private readonly IDutyAnnouncementRepository _dutyAnnouncementRepository = dutyAnnouncementRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(RemoveDutyAnnouncementCommand command)
    {
        var announcement = await _dutyAnnouncementRepository.GetByAsync(a => a.Id == command.Id && a.DeletedOn == null)
            ?? throw new NotFoundException("RemoveDutyAnnouncement", "Anúncio não encontrado.");

        announcement.Delete();

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _dutyAnnouncementRepository.UpdateAsync(announcement);
        unitOfWork.Complete();
    }
}

[AuditLog(
description: "Anúncio/Troca de plantão removido.",
entityName: EntityNameConst.DUTY_ANNOUNCEMENT,
eventName: EventNameConst.DELETE,
key: nameof(CreateDutyAnnouncementCommand),
keyFields: nameof(Id))]
public record RemoveDutyAnnouncementCommand(Guid Id) : ICommand;