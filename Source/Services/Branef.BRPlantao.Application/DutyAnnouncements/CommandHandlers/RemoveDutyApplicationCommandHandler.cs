using Branef.BRPlantao.Domain.DutyAnnouncements;
using Branef.BRPlantao.Domain.DutyAnnouncements.Enums;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Application.DutyAnnouncements.CommandHandlers;

public class RemoveDutyApplicationCommandHandler(
    IUnitOfWorkFactory unitOfWorkFactory,
    IUserRepository userRepository,
    IDutyAnnouncementRepository dutyAnnouncementRepository) : ICommandHandler<RemoveDutyApplicationCommand>
{
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;
    private readonly IDutyAnnouncementRepository _dutyAnnouncementRepository = dutyAnnouncementRepository;
    private readonly IUserRepository _userRepository = userRepository;

    public async Task HandleAsync(RemoveDutyApplicationCommand command)
    {
        var includes = new List<Expression<Func<DutyAnnouncement, object>>>
        {
            i => i.Applications
        };

        var dutyAnnouncement = await _dutyAnnouncementRepository
            .GetByAsync(i => i.Id == command.DutyAnnouncement && i.DeletedOn == null, includes)
            ?? throw new NotFoundException("RemoveDutyApplication", "Anúncio não encontrado.");

        dutyAnnouncement.EnsureAnnouncementHasPendingApplication();

        var user = await _userRepository.GetUserByAutenticatorId(command.UserAutenticatorId)
            ?? throw new NotFoundException("RemoveDutyApplication", "Usuário não encontrado.");

        var application = dutyAnnouncement.Applications!
            .FirstOrDefault(i => i.Id == command.Id && i.Status == DutyApplicationStatusEnum.PendingInstitutionApproval && i.InterestedUserDoctorId == user.Id && !i.DeletedOn.HasValue)
            ?? throw new NotFoundException("RemoveDutyApplication", "Candidatura não encontrada.");

        application.Delete();

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _dutyAnnouncementRepository.UpdateAsync(dutyAnnouncement);
        unitOfWork.Complete();
    }
}

[AuditLog(
description: "Profissional removeu interesse no plantão anunciado.",
entityName: EntityNameConst.DUTY_APPLICATION,
eventName: EventNameConst.DELETE,
key: nameof(RemoveDutyApplicationCommand),
keyFields: nameof(Id))]
public record RemoveDutyApplicationCommand(Guid Id, Guid DutyAnnouncement, string UserAutenticatorId) : ICommand;