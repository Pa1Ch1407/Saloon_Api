using System;
using System.Collections.Generic;
using System.Text;

namespace Saloon.Domain.Common
{
    public class BaseEntity
    {
        public Guid id { get; set; } = Guid.NewGuid();
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedAt { get; set; }
    }
}
