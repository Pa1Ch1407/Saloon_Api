using Saloon.Domain.Common;

namespace Saloon.Domain.Entities;

/// <summary>A bookable treatment. Named SalonService so it never clashes with DI "service" naming.</summary>
public class SalonService : BaseEntity
{
    public Guid CategoryId { get; set; }
    public ServiceCategory Category { get; set; } = default!;

    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    /// <summary>Chair time in minutes; drives slot generation.</summary>
    public int DurationMinutes { get; set; }
    /// <summary>Clean-up time appended after the service before the next booking may start.</summary>
    public int BufferMinutes { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsFeatured { get; set; }

    public int TotalBlockMinutes => DurationMinutes + BufferMinutes;

    public ICollection<StylistSkill> StylistSkills { get; set; } = new List<StylistSkill>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
