using Branef.BRPlantao.Domain.DutyAnnouncements;
using Branef.BRPlantao.Domain.DutyAnnouncements.Enums;
using Branef.BRPlantao.Domain.DutyAnnouncements.Events;
using Conecti.Cqrs.Events;
using Conecti.Data;

namespace Branef.BRPlantao.Application.DutyAnnouncements.EventHandlers;

public class DutyAnnoucentmentClosedEventHandler(
    IDutyAnnouncementRepository dutyAnnouncementRepository,
    IUnitOfWorkFactory unitOfWorkFactory) : IEventHandler<DutyAnnoucentmentClosedEvent>
{
    private readonly IDutyAnnouncementRepository _dutyAnnouncementRepository = dutyAnnouncementRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;

    public async Task HandleAsync(DutyAnnoucentmentClosedEvent @event)
    {
        var announcements = await _dutyAnnouncementRepository.FindAsyncBy(
            a => a.DutyId == @event.DutyId
              && a.Status != DutyAnnouncementStatusEnum.Closed
              && a.DeletedOn == null);

        if (announcements.Count == 0)
            return;

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);

        foreach (var announcement in announcements)
        {
            announcement.Close();
            await _dutyAnnouncementRepository.UpdateAsync(announcement);
        }

        unitOfWork.Complete();
    }
}
