using Saloon.Domain.Enums;

namespace Saloon.Domain.Entities
{
    public class OtpCode
    {
        public Guid id { get; set; } = Guid.NewGuid();
        public Guid userId { get; set; }
        public User User { get; set; }
        public string CodeHash { get; set; } = default;
        public string Destination { get; set; } = default;
        public DateTime ExpiresAt { get; set; }
        public DateTime Created { get; set; } = DateTime.UtcNow;
        public DateTime? ConsumedAt { get; set; }
        public int AttemptCount { get; set; }
        public bool IsUsable(DateTime utcNow, int maxAttempts)
            => ConsumedAt is null && utcNow < ExpiresAt && AttemptCount < maxAttempts;

        public OtpPurpose Purpose { get; set; }
        public OtpChannel Channel { get; set; }


    }
}
