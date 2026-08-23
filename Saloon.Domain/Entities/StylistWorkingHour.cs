namespace Saloon.Domain.Entities;

public class StylistWorkingHour
{
    public Guid id { get; set; } = Guid.NewGuid();
    public Guid StylistId { get; set; }
    public Stylist Stylist { get; set; } = default!;

    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public TimeOnly? BreakStart { get; set; }
    public TimeOnly? BreakEnd { get; set; }
    public bool IsWorkingDay { get; set; } = true;

    public bool CoversBreak(TimeOnly start, TimeOnly end)
        => BreakStart is { } bs && BreakEnd is { } be && start < be && end > bs;
}
