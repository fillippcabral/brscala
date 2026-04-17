using Branef.BRPlantao.Domain.DoctorAffiliations;
using Branef.BRPlantao.Domain.DoctorAffiliations.Repositories;
using Branef.BRPlantao.Domain.Institutions;
using Branef.BRPlantao.Domain.Institutions.Enums;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.SharedKernel.Attributes;
using Branef.BRPlantao.SharedKernel.Constants;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Services.Notifications;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Commands;
using Conecti.Data;

namespace Branef.BRPlantao.Application.DoctorAffiliations.CommandHandlers;

public class SendAffiliationInviteCommandHandler(
    IInstitutionRepository institutionRepository,
    IUserRepository userRepository,
    IUnitOfWorkFactory unitOfWorkFactory,
    ISendEmailNotificationService sendEmailNotificationService,
    IAffiliationInviteRepository affiliationRepository) : ICommandHandler<SendAffiliationInviteCommand>
{
    private readonly IInstitutionRepository _institutionRepository = institutionRepository;
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IAffiliationInviteRepository _affiliationInviteRepository = affiliationRepository;
    private readonly IUnitOfWorkFactory _unitOfWorkFactory = unitOfWorkFactory;
    private readonly ISendEmailNotificationService _sendEmailNotificationService = sendEmailNotificationService;

    public async Task HandleAsync(SendAffiliationInviteCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Email))
        {
            throw new BusinessException(nameof(command), "E-mail do médico é obrigatório.");
        }

        var institution = await _institutionRepository.GetByAsync(i => i.Id == command.InstitutionId)
            ?? throw new NotFoundException(nameof(command), "Instituição não encontrada.");

        var invite = await _affiliationInviteRepository.GetByAsync(da => da.UserEmail == command.Email && da.InstitutionId == command.InstitutionId);

        if (invite is not null && invite.Status == DoctorAffiliationStatusEnum.Accepted)
        {
            throw new BusinessException(nameof(command), "Profissional já aceitou convite de afiliação nesta instituição.");
        }

        if (invite is not null && invite.Status == DoctorAffiliationStatusEnum.Pending)
        {
            throw new BusinessException(nameof(command), "Profissional já possui um convite de afiliação nesta instituição.");
        }

        var userDoctor = await _userRepository.GetUserByEmail(command.Email);
        var userDoctorId = userDoctor?.Id ?? null;

        var affiliationInvite = new AffiliationInvite(institution.Id, command.Email, userDoctorId);

        using IUnitOfWork unitOfWork = _unitOfWorkFactory.Get(true);
        await _affiliationInviteRepository.AddAsync(affiliationInvite);
        unitOfWork.Complete();

        await SendInvite(command.Email, institution.Name);
        command.Id = affiliationInvite.Id;
    }

    private async Task SendInvite(string email, string institutioName)
    {
        var parameters = new Dictionary<string, string>
        {
            { "Date", DateTime.UtcNow.ToString("dd/MM/yyyy") },
            { "Time", DateTime.UtcNow.ToString("HH:ss") },
            { "InstitutionName", institutioName },
            { "GoogleSignInURL", institutioName },
            { "AppleSignInURL", institutioName },
            { "SupportEmail", GlobalConstants.SupportEmail},
        };

        await _sendEmailNotificationService.SendEmailAsync(
            EmailTemplateKeysConstants.DOCTOR_INSTITUTION_INVITE_EMAIL,
            email,
            email,
            parameters);
    }
}

public record SendAffiliationInviteRequest(string Email);

[AuditLog(
description: "Convite de afiliação de profissional rejeitado.",
entityName: EntityNameConst.AFFILIATION_INVITE,
eventName: EventNameConst.UPDATE,
key: nameof(SendAffiliationInviteCommand),
keyFields: nameof(Id))]
public class SendAffiliationInviteCommand : ICommand
{
    public Guid? Id { get; set; }
    public Guid InstitutionId { get; set; }
    public string Email { get; set; } = string.Empty;
}