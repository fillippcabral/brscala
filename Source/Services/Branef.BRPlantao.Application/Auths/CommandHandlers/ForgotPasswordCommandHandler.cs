using Branef.BRPlantao.Application.Auths.Requests;
using Branef.BRPlantao.Domain.Users;
using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.Integration.Keycloak.Services;
using Branef.BRPlantao.SharedKernel.Configurations;
using Branef.BRPlantao.SharedKernel.Constants;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Exceptions;
using Branef.BRPlantao.SharedKernel.Services.Notifications;
using Branef.BRPlantao.SharedKernel.Utils;
using Conecti.Common.Exceptions;
using Conecti.Cqrs.Commands;
using Microsoft.Extensions.Options;

namespace Branef.BRPlantao.Application.Auths.CommandHandlers;

public class ForgotPasswordCommandHandler(
        ISearchUserKeycloakByEmailService searchUserKeycloakByEmailService,
        IUserRepository userRepository,
        ISendEmailNotificationService sendEmailNotificationService,
        ICompactTokenGenerator compactTokenGenerator,
        IOptions<AppSettings> appSettings) : ICommandHandler<ForgotChangePasswordCommand>
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly ISearchUserKeycloakByEmailService _searchUserKeycloakByEmailService = searchUserKeycloakByEmailService;
    private readonly ISendEmailNotificationService _sendEmailNotificationService = sendEmailNotificationService;
    private readonly ICompactTokenGenerator _compactTokenGenerator = compactTokenGenerator;
    private readonly AppSettings _appSettings = appSettings.Value;

    public async Task HandleAsync(ForgotChangePasswordCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Email))
            throw new BusinessException("RequestChangePassword", "E-mail é obrigatório.");

        var user = await _userRepository.GetUserByEmail(command.Email)
            ?? throw new NotFoundException("RequestChangePassword", "Usuário não encontrado");

        var query = new SearchUserKeycloakByEmailQuery { Email = command.Email };

        var keycloakUser = await _searchUserKeycloakByEmailService.SearchUserByEmailAsync(query)
            ?? throw new NotFoundException("RequestChangePassword", "Usuário não encontrado no Keycloak.");

        await SendNotification(user.Id, user.Email, user.Name, user.UserType);
    }

    private async Task SendNotification(string id, string email, string userName, UserTypeEnum UserType)
    {
        var url = string.Empty;
        var templateKey = EmailTemplateKeysConstants.REQUEST_CHANGE_PASSWORD_EMAIL;

        switch (UserType)
        {
            case UserTypeEnum.BackOffice:
                var tokenBackOffice = _compactTokenGenerator.Generate(email, id, ApplicationTypeEnum.BackOffice.ToString());
                url = $"{_appSettings.AppSettingsApplications.BackofficeUrl}redefinir-senha?token={tokenBackOffice}";
                break;
            case UserTypeEnum.Institution:
                var tokenInstitution = _compactTokenGenerator.Generate(email, id, ApplicationTypeEnum.Institution.ToString());
                url = $"{_appSettings.AppSettingsApplications.InstitutionUrl}redefinir-senha?token={tokenInstitution}";
                break;
            case UserTypeEnum.Doctor:
                var tokenDoctor = _compactTokenGenerator.Generate(email, id, ApplicationTypeEnum.Doctor.ToString());
                url = $"{_appSettings.AppSettingsApplications.DoctorUrl}redefinir-senha-app?token={tokenDoctor}";
                templateKey = EmailTemplateKeysConstants.DOCTOR_REQUEST_CHANGE_PASSWORD_EMAIL;
                break;
            default:
                break;
        }

        var parameters = new Dictionary<string, string>
        {
            { "Date", DateTime.UtcNow.ToString("dd/MM/yyyy") },
            { "Time", DateTime.UtcNow.ToString("HH:ss") },
            { "Name", userName},
            { "URL", url},
            { "SupportEmail", GlobalConstants.SupportEmail},
        };

        await _sendEmailNotificationService.SendEmailAsync(
            templateKey,
            email,
            userName,
            parameters);
    }
}

public record ForgotChangePasswordRequest(string Email);

public record ForgotChangePasswordCommand : BaseAuthRequest, ICommand
{
    public string Email { get; set; } = string.Empty;
}