using Saloon.Domain.Common;
using Saloon.Domain.Enums;

namespace Saloon.Domain.Entities;

public class ServiceCategory : BaseEntity
{
    public string Name { get; set; } = default!;
    public ServiceCategoryType Type { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public int DisplayOrder { get; set; }

    public ICollection<SalonService> Services { get; set; } = new List<SalonService>();
}
