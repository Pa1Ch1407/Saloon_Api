using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Saloon.Application.Interfaces;
using Saloon.Domain.Entities;
using Saloon.Domain.Enums;

namespace Saloon.Infrastructure.Notifications;

/// <summary>
/// Fans a single business event out to email, SMS, WhatsApp and push, writing a
/// NotificationLog row per channel. A failure on one channel never breaks the
/// booking that triggered it.
/// </summary>
public class NotificationDispatcher(
    IApplicationDbContext db,
    IEmailSender emailSender,
    ISmsSender smsSender,
    IWhatsAppSender whatsAppSender,
    IPushSender pushSender,
    IDateTimeProvider clock,
    ILogger<NotificationDispatcher> logger) : INotificationDispatcher
{
    private record Recipient(Guid? UserId, string Name, string? Email, string? Mobile);

    public async Task SendBookingConfirmationAsync(Guid appointmentId, CancellationToken ct)
    {
        var (appointment, recipient) = await LoadAsync(appointmentId, ct);
        if (appointment is null) return;

        var when = $"{appointment.AppointmentDate:dd MMM yyyy} at {appointment.StartTime:hh\\:mm tt}";
        var text = $"Hi {recipient!.Name}, your {appointment.Service.Name} appointment with {appointment.Stylist.Name} is confirmed for {when}. Ref: {appointment.BookingReference}.";

        await FanOutAsync(appointment, recipient, NotificationType.BookingConfirmation,
            subject: $"Appointment confirmed - {appointment.BookingReference}",
            html: $"<h3>See you soon!</h3><p>{text}</p><p>Amount payable: <strong>{appointment.FinalAmount:0.00}</strong></p>",
            text: text,
            pushTitle: "Appointment confirmed",
            ct: ct);
    }

    public async Task SendCancellationAsync(Guid appointmentId, string? reason, CancellationToken ct)
    {
        var (appointment, recipient) = await LoadAsync(appointmentId, ct);
        if (appointment is null) return;

        var when = $"{appointment.AppointmentDate:dd MMM yyyy} at {appointment.StartTime:hh\\:mm tt}";
        var suffix = string.IsNullOrWhiteSpace(reason) ? "" : $" Reason: {reason}.";
        var text = $"Hi {recipient!.Name}, your {appointment.Service.Name} appointment on {when} (Ref: {appointment.BookingReference}) has been cancelled.{suffix}";

        await FanOutAsync(appointment, recipient, NotificationType.CancellationConfirmation,
            subject: $"Appointment cancelled - {appointment.BookingReference}",
            html: $"<h3>Appointment cancelled</h3><p>{text}</p><p>We hope to see you again soon.</p>",
            text: text,
            pushTitle: "Appointment cancelled",
            ct: ct);
    }

    public async Task SendReminderAsync(Guid appointmentId, CancellationToken ct)
    {
        var (appointment, recipient) = await LoadAsync(appointmentId, ct);
        if (appointment is null) return;

        var text = $"Reminder: {appointment.Service.Name} with {appointment.Stylist.Name} on {appointment.AppointmentDate:dd MMM} at {appointment.StartTime:hh\\:mm tt}. Ref: {appointment.BookingReference}.";

        await FanOutAsync(appointment, recipient!, NotificationType.AppointmentReminder,
            subject: "Your appointment is coming up",
            html: $"<h3>See you tomorrow</h3><p>{text}</p>",
            text: text,
            pushTitle: "Appointment reminder",
            ct: ct);
    }

    public async Task BroadcastOfferAsync(Guid promotionId, CancellationToken ct)
    {
        var promotion = await db.Promotions.AsNoTracking().FirstOrDefaultAsync(p => p.id == promotionId, ct);
        if (promotion is null) return;

        var tokens = await db.DeviceTokens.AsNoTracking()
            .Where(d => d.IsActive).Select(d => d.Token).ToListAsync(ct);

        await SafeSendAsync(NotificationChannel.Push, "broadcast", promotion.Title, promotion.Description ?? "",
            NotificationType.NewOffer, null, null,
            () => pushSender.SendAsync(new PushMessage(tokens, promotion.Title, promotion.Description ?? "New offer at Saloon!"), ct),
            ct);

        logger.LogInformation("Broadcast promotion {PromotionId} to {Count} devices", promotionId, tokens.Count);
    }

    // ---------- helpers ----------

    private async Task<(Appointment? Appointment, Recipient? Recipient)> LoadAsync(Guid appointmentId, CancellationToken ct)
    {
        var appointment = await db.Appointments.AsNoTracking()
            .Include(a => a.Service)
            .Include(a => a.Stylist)
            .Include(a => a.Customer).ThenInclude(c => c!.user)
            .FirstOrDefaultAsync(a => a.id == appointmentId, ct);

        if (appointment is null)
        {
            logger.LogWarning("Notification skipped - appointment {AppointmentId} not found", appointmentId);
            return (null, null);
        }

        var recipient = appointment.Customer is { } customer
            ? new Recipient(customer.userId, customer.Name, customer.user.Email, customer.user.Mobile)
            : new Recipient(null, appointment.WalkInName ?? "Guest", null, appointment.WalkInMobile);

        return (appointment, recipient);
    }

    private async Task FanOutAsync(
        Appointment appointment, Recipient recipient, NotificationType type,
        string subject, string html, string text, string pushTitle, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(recipient.Email))
        {
            await SafeSendAsync(NotificationChannel.Email, recipient.Email, subject, html, type,
                recipient.UserId, appointment.id,
                () => emailSender.SendAsync(new EmailMessage(recipient.Email, subject, html), ct), ct);
        }

        if (!string.IsNullOrWhiteSpace(recipient.Mobile))
        {
            await SafeSendAsync(NotificationChannel.Sms, recipient.Mobile, null, text, type,
                recipient.UserId, appointment.id,
                () => smsSender.SendAsync(new SmsMessage(recipient.Mobile, text), ct), ct);

            await SafeSendAsync(NotificationChannel.WhatsApp, recipient.Mobile, null, text, type,
                recipient.UserId, appointment.id,
                () => whatsAppSender.SendAsync(new WhatsAppMessage(recipient.Mobile, type.ToString(), [text]), ct), ct);
        }

        if (recipient.UserId is { } userId)
        {
            var tokens = await db.DeviceTokens.AsNoTracking()
                .Where(d => d.userId == userId && d.IsActive).Select(d => d.Token).ToListAsync(ct);

            if (tokens.Count > 0)
            {
                await SafeSendAsync(NotificationChannel.Push, "device", pushTitle, text, type,
                    userId, appointment.id,
                    () => pushSender.SendAsync(new PushMessage(tokens, pushTitle, text,
                        new Dictionary<string, string> { ["appointmentId"] = appointment.id.ToString() }), ct), ct);
            }
        }
    }

    private async Task SafeSendAsync(
        NotificationChannel channel, string destination, string? subject, string body,
        NotificationType type, Guid? userId, Guid? appointmentId, Func<Task> send, CancellationToken ct)
    {
        var log = new NotificationLog
        {
            userId = userId,
            AppointmentId = appointmentId,
            Channel = channel,
            Type = type,
            Destination = destination,
            Subject = subject,
            Body = body.Length > 3900 ? body[..3900] : body,
            CreatedAt = clock.UtcNow
        };

        try
        {
            await send();
            log.Status = NotificationStatus.Sent;
            log.SentAt = clock.UtcNow;
        }
        catch (Exception ex)
        {
            // Never let a failed notification roll back the business transaction.
            log.Status = NotificationStatus.Failed;
            log.FailureReason = ex.Message.Length > 900 ? ex.Message[..900] : ex.Message;
            logger.LogError(ex, "{Channel} notification to {Destination} failed", channel, destination);
        }

        db.NotificationLogs.Add(log);
        await db.SaveChangesAsync(ct);
    }
}
