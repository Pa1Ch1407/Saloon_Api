namespace Saloon.Domain.Entities;

public class StylistSkill
{
    public Guid StylistId { get; set; }
    public Stylist Stylist { get; set; } = default!;
    public Guid ServiceId { get; set; }
    public SalonService Service { get; set; } = default!;

    /// <summary>1 = trainee, 5 = master. Ranks candidates during auto-assignment.</summary>
    public int ProficiencyLevel { get; set; } = 3;
}
