using Microsoft.Extensions.Options;
using Saloon.Application.Interfaces;

namespace Saloon.Infrastructure.Services;

public class SalonTimeOptions
{
    public const string SectionName = "SalonTime";
    /// <summary>IANA or Windows id. Defaults to Indian Standard Time.</summary>
    public string TimeZoneId { get; set; } = "India Standard Time";
}

public class DateTimeProvider(IOptions<SalonTimeOptions> options) : IDateTimeProvider
{
    private readonly TimeZoneInfo _zone = ResolveZone(options.Value.TimeZoneId);

    public DateTime UtcNow => DateTime.UtcNow;
    public DateTime LocalNow => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, _zone);
    public DateOnly Today => DateOnly.FromDateTime(LocalNow);

    private static TimeZoneInfo ResolveZone(string id)
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(id);
        }
        catch (TimeZoneNotFoundException)
        {
            // Linux containers use IANA ids; fall back so the app still starts.
            return TimeZoneInfo.FindSystemTimeZoneById("Asia/Kolkata");
        }
    }
}
