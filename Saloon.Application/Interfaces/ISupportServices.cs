using Saloon.Domain.Entities;
using Saloon.Domain.Enums;

namespace Saloon.Application.Interfaces;

/// <summary>Wraps the clock so time-dependent booking rules are testable.</summary>
public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
    /// <summary>Salon-local "now" - all booking rules are evaluated in salon local time.</summary>
    DateTime LocalNow { get; }
    DateOnly Today { get; }
}

public interface ICurrentUser
{
    Guid? UserId { get; }
    Guid? CustomerId { get; }
    string? Email { get; }
    string? Mobile { get; }
    UserRole? Role { get; }
    bool IsAuthenticated { get; }
    bool IsAdmin { get; }
    string? IpAddress { get; }
}

public record TokenPair(string AccessToken, DateTime AccessTokenExpiresAt, string RefreshToken, DateTime RefreshTokenExpiresAt);

public interface IJwtTokenService
{
    TokenPair CreateTokenPair(User user, Guid? customerId);
    string HashToken(string rawToken);
}

public interface IOtpService
{
    /// <summary>Generates, hashes, persists and dispatches a one-time password.</summary>
    Task<DateTime> IssueAsync(User user, OtpChannel channel, string destination, OtpPurpose purpose, CancellationToken ct);

    /// <summary>Validates the supplied code, consuming it on success. Throws on failure.</summary>
    Task VerifyAsync(Guid userId, string code, OtpPurpose purpose, CancellationToken ct);
}

public record GoogleUserInfo(string Subject, string Email, string? Name, string? PictureUrl, bool EmailVerified);

public interface IGoogleTokenValidator
{
    Task<GoogleUserInfo> ValidateAsync(string idToken, CancellationToken ct);
}

public record EmailMessage(string To, string Subject, string HtmlBody);
public record SmsMessage(string ToMobile, string Text);
public record WhatsAppMessage(string ToMobile, string TemplateName, IReadOnlyList<string> Parameters);
public record PushMessage(IReadOnlyList<string> DeviceTokens, string Title, string Body, IDictionary<string, string>? Data = null);

public interface IEmailSender { Task SendAsync(EmailMessage message, CancellationToken ct); }
public interface ISmsSender { Task SendAsync(SmsMessage message, CancellationToken ct); }
public interface IWhatsAppSender { Task SendAsync(WhatsAppMessage message, CancellationToken ct); }
public interface IPushSender { Task SendAsync(PushMessage message, CancellationToken ct); }

/// <summary>Fans a domain event out across every configured channel and writes NotificationLog rows.</summary>
public interface INotificationDispatcher
{
    Task SendBookingConfirmationAsync(Guid appointmentId, CancellationToken ct);
    Task SendCancellationAsync(Guid appointmentId, string? reason, CancellationToken ct);
    Task SendReminderAsync(Guid appointmentId, CancellationToken ct);
    Task BroadcastOfferAsync(Guid promotionId, CancellationToken ct);
}
