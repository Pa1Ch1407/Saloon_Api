using System;
using System.Collections.Generic;
using System.Text;

namespace Saloon.Domain.Entities
{
    public class DeviceToken
    {
        public Guid id { get; set; } = Guid.NewGuid();
        public Guid userId {  get; set; }
        public User user { get; set; } = default;
        public string Token { get; set; } = default;
        public string? platform { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
