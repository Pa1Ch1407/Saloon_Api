using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Saloon.Application.Interfaces;
using Saloon.Infrastructure.Authentication;
using Saloon.Infrastructure.BackgroundJobs;
using Saloon.Infrastructure.Data;
using Saloon.Infrastructure.Notifications;
using Saloon.Infrastructure.Services;

namespace Saloon.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<SaloonDbContext>(opt =>
            opt.UseSqlServer(configuration.GetConnectionString("Db"), sql =>
            {
                sql.MigrationsAssembly(typeof(SaloonDbContext).Assembly.FullName);
                sql.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorNumbersToAdd: null);
            }));

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<SaloonDbContext>());

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<GoogleAuthOptions>(configuration.GetSection(GoogleAuthOptions.SectionName));
        services.Configure<SmtpOptions>(configuration.GetSection(SmtpOptions.SectionName));
        services.Configure<TwilioOptions>(configuration.GetSection(TwilioOptions.SectionName));
        services.Configure<PushOptions>(configuration.GetSection(PushOptions.SectionName));
        services.Configure<NotificationOptions>(configuration.GetSection(NotificationOptions.SectionName));
        services.Configure<SalonTimeOptions>(configuration.GetSection(SalonTimeOptions.SectionName));

        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddScoped<IAvailabilityService, AvailabilityService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IOtpService, OtpService>();
        services.AddScoped<IGoogleTokenValidator, GoogleTokenValidator>();

        services.AddHttpClient();
        services.AddScoped<IEmailSender, SmtpEmailSender>();
        services.AddScoped<ISmsSender, TwilioSmsSender>();
        services.AddScoped<IWhatsAppSender, TwilioWhatsAppSender>();
        services.AddScoped<IPushSender, FcmPushSender>();
        services.AddScoped<INotificationDispatcher, NotificationDispatcher>();

        services.AddHostedService<AppointmentReminderService>();

        return services;
    }
}
