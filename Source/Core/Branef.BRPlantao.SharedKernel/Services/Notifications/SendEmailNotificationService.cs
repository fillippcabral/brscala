using Conecti.Notification;
using Microsoft.Extensions.Logging;

namespace Branef.BRPlantao.SharedKernel.Services.Notifications;

public interface ISendEmailNotificationService
{
    Task<NotificationResult> SendEmailAsync(
        string templateKey, 
        string toAddress, 
        string toName, 
        IDictionary<string, string> toParameters = null, 
        CallbackTypeEnum callbackType = CallbackTypeEnum.Inactive);
}

public class SendEmailNotificationService(
    INotificationFactory notificationFactory,
    ILogger<SendEmailNotificationService> logger) : ISendEmailNotificationService
{
    private readonly INotificationFactory _notificationFactory = notificationFactory;
    private readonly ILogger<SendEmailNotificationService> _logger = logger;

    public async Task<NotificationResult> SendEmailAsync(
        string templateKey,
        string toAddress,
        string toName,
        IDictionary<string, string> toParameters = null,
        CallbackTypeEnum callbackType = CallbackTypeEnum.Inactive)
    {
        try
        {
            var system = _notificationFactory.Create(new NotificationOptions(NotificationType.Smtp, "Smtp"));

            var address = CreateAddress(toAddress, toName, toParameters, out var url);

            var notification = new NotificationMessage
            {
                TemplateName = templateKey,
            };

            notification.To.Add(address);

            var outdata = await system.SendAsync(notification);

            var message = outdata.Success
                ? null
                : BuildErrorMessage(outdata.Errors);

            return new NotificationResult(
                DeliveryId: address.DeliveryId,
                Success: outdata.Success,
                Message: message,
                Url: url);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Erro ao enviar e-mail para {ToAddress} usando template {TemplateName}",
                toAddress, templateKey);

            return new NotificationResult(
                DeliveryId: null,
                Success: false,
                Message: "Ocorreu um erro ao enviar o e-mail.",
                Url: null);
        }
    }

    private static NotificationAddress CreateAddress(
        string toAddress,
        string toName,
        IDictionary<string, string> parameters,
        out string url)
    {
        url = null;

        var address = new NotificationAddress(toAddress, toName);

        if (parameters is null || parameters.Count == 0)
            return address;

        address.Data = new NotificationData();

        foreach (var (key, value) in parameters)
        {
            address.Data.Parameters.Add(key, value);

            if (key.Contains("URL", StringComparison.OrdinalIgnoreCase))
            {
                url = value;
            }
        }

        return address;
    }

    private static string BuildErrorMessage(IEnumerable<NotificationError> errors)
    {
        return string.Join(Environment.NewLine, errors.Select(e => $"{e.Code} - {e.Message}"));
    }
}

public record NotificationResult(
    string DeliveryId = null,
    bool Success = false,
    string Message = null,
    string Url = null);
