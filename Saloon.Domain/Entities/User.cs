using Saloon.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Saloon.Domain.Entities
{
    public class User
    {
        public Guid id { get; set; } = Guid.NewGuid();
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public DateTime CreateAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdateAt { get; set; }
        public bool IsActive { get; set; } = true;
        public UserRole Role { get; set; } = UserRole.Customer;
        public bool IsEmailVerified { get; set; }
        public bool IsMobileVerified { get; set; }
        public string? GoogleSubjectId { get; set; }
        public DateTime? LastLoginAt { get; set; }

        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
        public ICollection<OtpCode> OtpCodes { get; set; } = new List<OtpCode>();
    }
}
