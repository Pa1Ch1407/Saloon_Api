using Microsoft.EntityFrameworkCore;
using Saloon.Domain.Entities;
using Saloon.Application.Interfaces;

namespace Saloon.Infrastructure.Data
{
    public class SaloonDbContext : DbContext, IApplicationDbContext
    {
        public SaloonDbContext(DbContextOptions<SaloonDbContext> options ) : base(options)
        {
        }
        public DbSet<User> users => Set<User>();
        public DbSet<Customer> customers => Set<Customer>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<OtpCode> OtpCodes => Set<OtpCode>();
        public DbSet<ServiceCategory> ServiceCategories => Set<ServiceCategory>();
        public DbSet<SalonService> Services => Set<SalonService>();
        public DbSet<Stylist> Stylists => Set<Stylist>();
        public DbSet<StylistSkill> StylistSkills => Set<StylistSkill>();
        public DbSet<StylistWorkingHour> StylistWorkingHours => Set<StylistWorkingHour>();
        public DbSet<StylistLeave> StylistLeaves => Set<StylistLeave>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<Promotion> Promotions => Set<Promotion>();
        public DbSet<Coupon> Coupons => Set<Coupon>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<GalleryItem> GalleryItems => Set<GalleryItem>();
        public DbSet<Certification> Certifications => Set<Certification>();
        public DbSet<SalonProfile> SalonProfiles => Set<SalonProfile>();
        public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
        public DbSet<NotificationLog> NotificationLogs => Set<NotificationLog>();
        public DbSet<DeviceToken> DeviceTokens => Set<DeviceToken>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SaloonDbContext).Assembly);
        }
    }
}