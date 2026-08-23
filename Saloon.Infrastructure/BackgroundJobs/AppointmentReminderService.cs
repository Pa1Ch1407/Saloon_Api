using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Saloon.Application.Interfaces;
using Saloon.Domain.Entities;
using Saloon.Domain.Enums;
using Saloon.Infrastructure.Notifications;

namespace Saloon.Infrastructure.BackgroundJobs;

/// <summary>
/// Hosted service that sends appointment reminders. Runs hourly and relies on
/// NotificationLog to guarantee a customer is only reminded once per booking.
/// </summary>
public class AppointmentReminderService(
    IServiceScopeFactory scopeFactory,
    IOptions<NotificationOptions> options,
    ILogger<AppointmentReminderService> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromHours(1);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await SendDueRemindersAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Reminder sweep failed");
            }

            if (!await timer.WaitForNextTickAsync(stoppingToken)) break;
        }
    }

    private async Task SendDueRemindersAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();
        var dispatcher = scope.ServiceProvider.GetRequiredService<INotificationDispatcher>();
        var clock = scope.ServiceProvider.GetRequiredService<IDateTimeProvider>();

        var windowEnd = clock.LocalNow.AddHours(options.Value.ReminderLeadHours);
        var today = clock.Today;
        var endDate = DateOnly.FromDateTime(windowEnd);

        var candidates = await db.Appointments.AsNoTracking()
            .Where(a => a.AppointmentDate >= today
                        && a.AppointmentDate <= endDate
                        && Appointment.BlockingStatuses.Contains(a.Status))
            .Select(a => new { a.id, a.AppointmentDate, a.StartTime })
            .ToListAsync(ct);

        var due = candidates
            .Where(a => a.AppointmentDate.ToDateTime(a.StartTime) <= windowEnd
                        && a.AppointmentDate.ToDateTime(a.StartTime) > clock.LocalNow)
            .Select(a => a.id)
            .ToList();

        if (due.Count == 0) return;

        var alreadySent = await db.NotificationLogs.AsNoTracking()
            .Where(n => n.Type == NotificationType.AppointmentReminder
                        && n.Status == NotificationStatus.Sent
                        && n.AppointmentId != null
                        && due.Contains(n.AppointmentId.Value))
            .Select(n => n.AppointmentId!.Value)
            .Distinct()
            .ToListAsync(ct);

        foreach (var appointmentId in due.Except(alreadySent))
            await dispatcher.SendReminderAsync(appointmentId, ct);

        logger.LogInformation("Reminder sweep processed {Count} appointment(s)", due.Count - alreadySent.Count);
    }
}
