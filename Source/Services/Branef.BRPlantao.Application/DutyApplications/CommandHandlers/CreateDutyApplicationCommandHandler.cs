using Branef.BRPlantao.Application.Duties.Services;
using Branef.BRPlantao.Domain.DoctorAffiliations.Repositories;
using Branef.BRPlantao.Domain.DutyAnnouncements;
using Branef.BRPlantao.Domain.DutyAnnouncements.Entities;
using Branef.BRPlantao.Domain.DutySchedules;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using System.Linq.Expressions;

namespace Branef.BRPlantao.Application.DutyApplications.CommandHandlers;

public class CreateDutyApplicationCommandHandler(
    IUnitOfWorkFactory unitOfWorkFactory,
    IUserRepository userRepository,
    IDoctorAffiliationRepository doctorAffiliationRepository,
    IDutyAnnouncementRepository dutyAnnouncementRepository,
    IDutyScheduleRepository dutyScheduleRepository,
    IAssignDutyByDayDoctorService assignDutyByDayDoctorService) : ICommandHandler<CreateDutyApplicationCommand>
{
    public async Task HandleAsync(CreateDutyApplicationCommand command)
    {
        List<Expression<Func<DutyAnnouncement, object>>> includes = [i => i.Applications];

        var dutyAnnouncement = await dutyAnnouncementRepository.GetByAsync(i => i.Id == command.DutyAnnouncement && i.DeletedOn == null, includes)
            ?? throw new NotFoundException("CreateDutyApplication", "Anúncio não encontrado.");

        dutyAnnouncement.EnsureAnnouncementHasNoApplications();

        var duty = await dutyScheduleRepository.GetDutyAsyncBy(i => i.Id == dutyAnnouncement.DutyId)
            ?? throw new NotFoundException("CreateDutyApplication", "Plantão não encontrado nesta escala.");

        var user = await userRepository.GetUserByAutenticatorId(command.UserAutenticatorId)
            ?? throw new NotFoundException("CreateDutyApplication", "Usuário não encontrado.");

        var affiliation = await doctorAffiliationRepository
            .GetByAsync(i => i.UserDoctorId == user.Id && i.Active && i.InstitutionId == dutyAnnouncement.InstitutionId && !i.DeletedOn.HasValue);

        var hasAffiliation = affiliation is not null;

        var application = new DutyApplication(dutyAnnouncement.Id, user.Id, hasAffiliation);
        dutyAnnouncement.AddApplication(application);

        if (application.IsApproved())
        {
            await assignDutyByDayDoctorService.ExecuteAsync(duty.DutyScheduleId, duty.Id, user.Id);
            dutyAnnouncement.Close();
        }

        using IUnitOfWork unitOfWork = unitOfWorkFactory.Get(true);
        await dutyAnnouncementRepository.UpdateAsync(dutyAnnouncement);

        command.Id = application.Id;
        unitOfWork.Complete();
    }
}

[AuditLog(
description: "Profissional pegou plantão anunciado.",
entityName: EntityNameConst.DUTY_APPLICATION,
eventName: EventNameConst.CREATE,
key: nameof(CreateDutyApplicationCommand),
keyFields: nameof(Id))]
public record CreateDutyApplicationCommand : ICommand
{
    public CreateDutyApplicationCommand(Guid dutyAnnouncement, string userAutenticatorId)
    {
        DutyAnnouncement = dutyAnnouncement;
        UserAutenticatorId = userAutenticatorId;
    }

    public Guid DutyAnnouncement { get; set; }
    public string UserAutenticatorId { get; set; }
    public Guid? Id { get; set; }
}