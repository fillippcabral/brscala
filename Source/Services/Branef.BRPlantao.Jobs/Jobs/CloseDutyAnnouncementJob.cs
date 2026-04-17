using Branef.BRPlantao.Domain.DutyAnnouncements;
using Branef.BRPlantao.Jobs.Jobs.Interfaces;
using Branef.BRPlantao.SharedKernel.Providers;
using Conecti.Data;

namespace Branef.BRPlantao.Jobs.Jobs;

public class CloseDutyAnnouncementJob(
    IDutyAnnouncementRepository dutyAnnouncementRepository,
    IUnitOfWorkFactory unitOfWorkFactory,
    IDateTimeProvider dateTimeProvider,
    ILogger<CloseDutyAnnouncementJob> logger) : IJobDefinition
{
    public string Name => "close-duty-announcements";
    public string Cron => "0 * * * *";

    public async Task ExecuteAsync()
    {
        var now = dateTimeProvider.GetNow();

        var expired = await dutyAnnouncementRepository.FindAsyncBy(x =>  x.ClosesOn < now && x.DeletedOn == null);

        if (expired.Count == 0)
        {
            logger.LogInformation("Nenhum anúncio expirado encontrado.");
            return;
        }

        logger.LogInformation("Encerrando {Count} anúncio(s) expirado(s).", expired.Count);

        using var uow = unitOfWorkFactory.Get(true);

        foreach (var announcement in expired)
        {
            announcement.Close();
            await dutyAnnouncementRepository.UpdateAsync(announcement);

            logger.LogInformation("Anúncio {AnnouncementId} encerrado (ClosesOn: {ClosesOn}).", announcement.Id, announcement.ClosesOn);
        }

        uow.Complete();
    }
}
