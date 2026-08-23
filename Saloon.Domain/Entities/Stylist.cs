using Saloon.Domain.Common;

namespace Saloon.Domain.Entities;

public class Stylist : BaseEntity
{
    /// <summary>Optional - set when the stylist also signs in to the app.</summary>
    public Guid? userId { get; set; }
    public User? user { get; set; }

    public string Name { get; set; } = default!;
    public string? Bio { get; set; }
    public string? ImageUrl { get; set; }
    public string? Designation { get; set; }
    public int YearsOfExperience { get; set; }
    /// <summary>Shown on the public About Us page.</summary>
    public bool ShowOnWebsite { get; set; } = true;

    public ICollection<StylistSkill> Skills { get; set; } = new List<StylistSkill>();
    public ICollection<StylistWorkingHour> WorkingHours { get; set; } = new List<StylistWorkingHour>();
    public ICollection<StylistLeave> Leaves { get; set; } = new List<StylistLeave>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<Certification> Certifications { get; set; } = new List<Certification>();
}
