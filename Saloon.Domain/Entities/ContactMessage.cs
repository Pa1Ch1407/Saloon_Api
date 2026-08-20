using Saloon.Domain.Common;

namespace Saloon.Domain.Entities
{
    public class ContactMessage : BaseEntity
    {
        public string Name { get; set; } = default;
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public string Message { get; set; } = default;
        public bool IsHandled { get; set; }
    }
}
