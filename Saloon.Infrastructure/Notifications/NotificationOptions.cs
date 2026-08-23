namespace Saloon.Infrastructure.Notifications;

public class SmtpOptions
{
    public const string SectionName = "Smtp";
    public string Host { get; set; } = "smtp.gmail.com";
    public int Port { get; set; } = 587;
    public string UserName { get; set; } = default!;
    /// <summary>Gmail app password (not the account password). Store in user-secrets.</summary>
    public string Password { get; set; } = default!;
    public string FromEmail { get; set; } = default!;
    public string FromName { get; set; } = "Saloon - Beauty Saloon";
}

public class TwilioOptions
{
    public const string SectionName = "Twilio";
    public string AccountSid { get; set; } = default!;
    public string AuthToken { get; set; } = default!;
    public string FromNumber { get; set; } = default!;
    /// <summary>e.g. whatsapp:+14155238886</summary>
    public string WhatsAppFrom { get; set; } = default!;
    public string CountryCode { get; set; } = "+91";
}

public class PushOptions
{
    public const string SectionName = "Push";
    public string FcmServerKey { get; set; } = default!;
    public string FcmEndpoint { get; set; } = "https://fcm.googleapis.com/fcm/send";
}

/// <summary>Set false in Development to log messages instead of actually sending them.</summary>
public class NotificationOptions
{
    public const string SectionName = "Notifications";
    public bool Enabled { get; set; } = true;
    public bool EmailEnabled { get; set; } = true;
    public bool SmsEnabled { get; set; } = true;
    public bool WhatsAppEnabled { get; set; } = true;
    public bool PushEnabled { get; set; } = true;
    /// <summary>How many hours before the appointment the reminder goes out.</summary>
    public int ReminderLeadHours { get; set; } = 24;
}
