using System;
using System.Collections.Generic;
using System.Text;

namespace Saloon.Domain.Entities
{
    public class Customer
    {
        public Guid id { get; set; }
        public Guid userId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime? DateOfbirth { get; set; }
        public string? Gender { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt {  get; set; }
        public DateTime? ModidfiedAt { get; set; }
        public User user { get; set; } = null!;
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
