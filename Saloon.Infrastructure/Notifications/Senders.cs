using System.Net.Http.Json;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using Saloon.Application.Interfaces;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace Saloon.Infrastructure.Notifications;

/// <summary>Gmail SMTP sender. Use a Google App Password, not the account password.</summary>
public class SmtpEmailSender(
    IOptions<SmtpOptions> smtpOptions,
    IOptions<NotificationOptions> notificationOptions,
    ILogger<SmtpEmailSender> logger) : IEmailSender
{
    public async Task SendAsync(EmailMessage message, CancellationToken ct)
    {
        var settings = notificationOptions.Value;
        if (!settings.Enabled || !settings.EmailEnabled)
        {
            logger.LogInformation("[Email disabled] To {To} | {Subject}", message.To, message.Subject);
            return;
        }

        var options = smtpOptions.Value;
        var mime = new MimeMessage();
        mime.From.Add(new MailboxAddress(options.FromName, options.FromEmail));
        mime.To.Add(MailboxAddress.Parse(message.To));
        mime.Subject = message.Subject;
        mime.Body = new BodyBuilder { HtmlBody = message.HtmlBody }.ToMessageBody();

        using var client = new SmtpClient();
        await client.ConnectAsync(options.Host, options.Port, SecureSocketOptions.StartTls, ct);
        await client.AuthenticateAsync(options.UserName, options.Password, ct);
        await client.SendAsync(mime, ct);
        await client.DisconnectAsync(true, ct);

        logger.LogInformation("Email sent to {To}", message.To);
    }
}

public class TwilioSmsSender(
    IOptions<TwilioOptions> twilioOptions,
    IOptions<NotificationOptions> notificationOptions,
    ILogger<TwilioSmsSender> logger) : ISmsSender
{
    public async Task SendAsync(SmsMessage message, CancellationToken ct)
    {
        var settings = notificationOptions.Value;
        if (!settings.Enabled || !settings.SmsEnabled)
        {
            logger.LogInformation("[SMS disabled] To {To} | {Text}", message.ToMobile, message.Text);
            return;
        }

        var options = twilioOptions.Value;
        TwilioClient.Init(options.AccountSid, options.AuthToken);

        await MessageResource.CreateAsync(
            to: new PhoneNumber(Normalise(message.ToMobile, options.CountryCode)),
            from: new PhoneNumber(options.FromNumber),
            body: message.Text);

        logger.LogInformation("SMS sent to {To}", message.ToMobile);
    }

    internal static string Normalise(string mobile, string countryCode)
        => mobile.StartsWith('+') ? mobile : $"{countryCode}{mobile}";
}

public class TwilioWhatsAppSender(
    IOptions<TwilioOptions> twilioOptions,
    IOptions<NotificationOptions> notificationOptions,
    ILogger<TwilioWhatsAppSender> logger) : IWhatsAppSender
{
    public async Task SendAsync(WhatsAppMessage message, CancellationToken ct)
    {
        var settings = notificationOptions.Value;
        if (!settings.Enabled || !settings.WhatsAppEnabled)
        {
            logger.LogInformation("[WhatsApp disabled] To {To} | {Template}", message.ToMobile, message.TemplateName);
            return;
        }

        var options = twilioOptions.Value;
        TwilioClient.Init(options.AccountSid, options.AuthToken);

        var body = string.Join(" ", message.Parameters);

        await MessageResource.CreateAsync(
            to: new PhoneNumber($"whatsapp:{TwilioSmsSender.Normalise(message.ToMobile, options.CountryCode)}"),
            from: new PhoneNumber(options.WhatsAppFrom),
            body: body);

        logger.LogInformation("WhatsApp message sent to {To}", message.ToMobile);
    }
}

/// <summary>Firebase Cloud Messaging push sender.</summary>
public class FcmPushSender(
    IHttpClientFactory httpClientFactory,
    IOptions<PushOptions> pushOptions,
    IOptions<NotificationOptions> notificationOptions,
    ILogger<FcmPushSender> logger) : IPushSender
{
    public async Task SendAsync(PushMessage message, CancellationToken ct)
    {
        var settings = notificationOptions.Value;
        if (!settings.Enabled || !settings.PushEnabled || message.DeviceTokens.Count == 0)
        {
            logger.LogInformation("[Push disabled or no devices] {Title}", message.Title);
            return;
        }

        var options = pushOptions.Value;
        var client = httpClientFactory.CreateClient(nameof(FcmPushSender));
        client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"key={options.FcmServerKey}");

        var payload = new
        {
            registration_ids = message.DeviceTokens,
            notification = new { title = message.Title, body = message.Body },
            data = message.Data ?? new Dictionary<string, string>()
        };

        var response = await client.PostAsJsonAsync(options.FcmEndpoint, payload, ct);

        if (!response.IsSuccessStatusCode)
        {
            logger.LogWarning("Push send failed with status {Status}", response.StatusCode);
            return;
        }

        logger.LogInformation("Push sent to {Count} device(s)", message.DeviceTokens.Count);
    }
}
