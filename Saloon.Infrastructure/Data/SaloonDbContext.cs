using Microsoft.EntityFrameworkCore;
using Saloon.Domain.Entities;

namespace Saloon.Infrastructure.Data
{
    public class SaloonDbContext : DbContext
    {
        public SaloonDbContext(DbContextOptions<SaloonDbContext> options ) : base(options)
        {
        }
        public DbSet<User> users => Set<User>();
        public DbSet<Customer> customers => Set<Customer>();
        public DbSet<RefreshToken> refreshTokens => Set<RefreshToken>();
        public DbSet<OtpCode> otpCodes => Set<OtpCode>();
        //public DbSet<Review> reviews => Set<Review>();
        //public DbSet<NotificationLog> notificationLog => Set<NotificationLog>();
        public DbSet<DeviceToken> deviceTokens => Set<DeviceToken>();
        public DbSet<ContactMessage> contactMessages => Set<ContactMessage>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SaloonDbContext).Assembly);
        }
    }
}