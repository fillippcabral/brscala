using Branef.BRPlantao.Domain.Users.Enums;
using Branef.BRPlantao.SharedKernel.Configurations;
using Branef.BRPlantao.SharedKernel.Constants;
using Branef.BRPlantao.SharedKernel.Enums;
using Branef.BRPlantao.SharedKernel.Services.Notifications;
using Branef.BRPlantao.SharedKernel.Utils;
using Microsoft.Extensions.Options;

namespace Branef.BRPlantao.Domain.Users.Services;

public interface ISendFirstAccessEmailService
{
    Task SendNotification(UserTypeEnum UserType, string email, string userName, string? id, string? password);
}

public class SendFirstAccessEmailService(
    ISendEmailNotificationService sendEmailNotificationService,
    ICompactTokenGenerator compactTokenGenerator,
    IOptions<AppSettings> appSettings) : ISendFirstAccessEmailService
{
    private readonly ISendEmailNotificationService _sendEmailNotificationService = sendEmailNotificationService;
    private readonly ICompactTokenGenerator _compactTokenGenerator = compactTokenGenerator;
    private readonly AppSettings _appSettings = appSettings.Value;

    public async Task SendNotification(UserTypeEnum UserType, string email, string userName, string? id, string? password)
    {
        switch (UserType)
        {
            case UserTypeEnum.BackOffice:
                var backofficeUrl = _appSettings.AppSettingsApplications.BackofficeUrl;
                await SendNotificationEmail(email, userName, password!, backofficeUrl);
                break;
            case UserTypeEnum.Institution:
                var institutionUrl = _appSettings.AppSettingsApplications.InstitutionUrl;
                await SendNotificationEmail(email, userName, password!, institutionUrl);
                break;
            case UserTypeEnum.Doctor:
                var tokenDoctor = _compactTokenGenerator.Generate(email, id, ApplicationTypeEnum.Doctor.ToString());
                var doctorUrl = $"{_appSettings.AppSettingsApplications.DoctorUrl}verificar-usuario?token={tokenDoctor}";
                await SendDoctorEmail(email, userName, doctorUrl);
                break;
            default:
                break;
        }
    }

    private async Task SendNotificationEmail(string email, string userName, string password, string url)
    {
        var parameters = new Dictionary<string, string>
        {
            { "Date", DateTime.Now.ToString("dd/MM/yyyy") },
            { "Time", DateTime.Now.ToString("HH:ss") },
            { "Name", userName},
            { "Password", password},
            { "URL", url},
            { "SupportEmail", GlobalConstants.SupportEmail},
        };

        await _sendEmailNotificationService.SendEmailAsync(
            EmailTemplateKeysConstants.FIRST_ACCESS_EMAIL,
            email,
            userName,
            parameters);

    }

    private async Task SendDoctorEmail(string email, string userName, string url)
    {
        var parameters = new Dictionary<string, string>
        {
            { "Date", DateTime.Now.ToString("dd/MM/yyyy") },
            { "Time", DateTime.Now.ToString("HH:ss") },
            { "Name", userName},
            { "URL", url},
            { "SupportEmail", GlobalConstants.SupportEmail},
        };

        await _sendEmailNotificationService.SendEmailAsync(
            EmailTemplateKeysConstants.DOCTOR_FIRST_ACCESS_DOCTOR_EMAIL,
            email,
            userName,
            parameters);
    }
}