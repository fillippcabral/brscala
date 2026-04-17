using Branef.BRPlantao.Domain.DutyAnnouncements;
using Branef.BRPlantao.Domain.DutyAnnouncements.Enums;
using Branef.BRPlantao.Domain.DutyAnnouncements.Services;
using Branef.BRPlantao.Domain.DutySchedules;
using Branef.BRPlantao.Domain.DutySchedules.Entities;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;
using Mapster;
using System.Linq.Expressions;
using System.Text.Json.Serialization;

namespace Branef.BRPlantao.Application.DutyAnnouncements.CommandHandlers;

public class CreateDutyAnnouncementExchangeCommandHandler(
    IUnitOfWorkFactory unitOfWorkFactory,
    IInstitutionRepository institutionRepository,
    IDutyAnnouncementRepository dutyAnnouncementRepository,
    ICreateDutyAnnouncementFactory createDutyAnnouncementFactory,
    IDutyScheduleRepository dutyScheduleRepository,
    IUserRepository userRepository) : ICommandHandler<CreateDutyAnnouncementExchangeCommand>
{
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;
    private readonly IDutyAnnouncementRepository _dutyAnnouncementRepository = dutyAnnouncementRepository;
    private readonly ICreateDutyAnnouncementFactory _createDutyAnnouncementFactory = createDutyAnnouncementFactory;
    private readonly IDutyScheduleRepository _dutyScheduleRepository = dutyScheduleRepository;
    private readonly IUserRepository _userRepository = userRepository;

    public async Task HandleAsync(CreateDutyAnnouncementExchangeCommand command)
    {
        var announcerUserDoctor = await _userRepository.GetUserByAutenticatorId(command.UserAutenticatorId)
            ?? throw new NotFoundException("CreateDutyAnnouncementExchange", "Usuário autenticador não encontrado.");

        var includes = new List<Expression<Func<Institution, object>>>
        {
            i => i.Sectors,
            i => i.Groups
        };

        var institution = await _institutionRepository.GetByAsync(i => i.Id == command.InstitutionId && i.DeletedOn == null, includes)
            ?? throw new NotFoundException("CreateDutyAnnouncementExchange", "Instituição não encontrada.");

        institution.GetSectorByIdOrThrow(command.SectorId);

        var duty = await _institutionRepository.GetEntityAsync<Duty>(d => d.Id == command.DutyId && d.UserDoctorId == announcerUserDoctor.Id)
            ?? throw new NotFoundException("CreateDutyAnnouncementExchange", "Plantão não encontrado.");

        var schedule = await _dutyScheduleRepository.GetAsyncBy(ds => ds.Id == duty.DutyScheduleId)
            ?? throw new NotFoundException("CreateDutyAnnouncementExchange", "Escala do plantão não encontrada.");

        var dutyAnnouncement = await _dutyAnnouncementRepository.GetByAsync(i => i.DutyId == command.DutyId && i.DeletedOn == null);

        if (dutyAnnouncement is not null && !dutyAnnouncement.IsFinished)
            throw new BusinessException("CreateDutyAnnouncementExchange", "Já existe um anúncio para este plantão.");

        var announcementDTO = command.Adapt<CreateDutyAnnouncemenDTO>();
        announcementDTO.AnnouncerUserDoctorId = announcerUserDoctor.Id;
        announcementDTO.IsExchange = true;
        var announcement = await _createDutyAnnouncementFactory.CreateAsync(announcementDTO, institution, duty);

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);

        duty.AnnounceAsExchange();

        await _dutyAnnouncementRepository.AddAsync(announcement);
        await _dutyScheduleRepository.UpdateAsync(schedule);
        command.Id = announcement.Id;
        unitOfWork.Complete();
    }
}

[AuditLog(
description: nameof(Message),
entityName: EntityNameConst.DUTY_ANNOUNCEMENT,
eventName: EventNameConst.CREATE,
key: nameof(CreateDutyAnnouncementExchangeCommand),
keyFields: nameof(Id))]
public class CreateDutyAnnouncementExchangeCommand : ICommand
{
    [JsonIgnore]
    public Guid? Id { get; set; }

    [JsonIgnore]
    public Guid InstitutionId { get; private set; }

    [JsonIgnore]
    public string? UserAutenticatorId { get; set; }

    [JsonIgnore]
    public string Message => $"Troca de plantão {TargetType.GetDescription()} anunciada.";

    public Guid SectorId { get; set; }
    public Guid DutyId { get; set; }
    public DutyAnnouncementTargetTypeEnum TargetType { get; set; }
    public DateTime ClosesOn { get; set; }
    public string Description { get; set; }
    public string? TargetUserDoctorId { get; set; }
    public IEnumerable<Guid>? TargetGroupIds { get; set; } = [];

    public void SetInstitutionId(Guid institutionId) => InstitutionId = institutionId;
    public void SetUserAutenticatorId(string userAutenticatorId) => UserAutenticatorId = userAutenticatorId;
}