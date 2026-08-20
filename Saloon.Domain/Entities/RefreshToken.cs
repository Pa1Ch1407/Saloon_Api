using System;
using System.Collections.Generic;
using System.Text;

namespace Saloon.Domain.Entities
{
    public class RefreshToken
    {
        public Guid id { get; set; } = Guid.NewGuid();
        public Guid userId { get; set; }
        public User user { get; set; } = default;
        public string TokenHash { get; set; } = default;
        public DateTime ExipresAt { get; set; }
        public DateTime CreateAt { get; set; } = DateTime.UtcNow;
        public DateTime? RevokedAt { get; set; }
        public string? ReplacedByTokenHash { get; set; }
        public string? CreatedbyIp { get; set; }
        public bool IsExpired(DateTime utcNow) => utcNow >= ExipresAt;
        public bool IsUsable(DateTime utcNow) => RevokedAt is null && !IsExpired(utcNow);



    }
}
