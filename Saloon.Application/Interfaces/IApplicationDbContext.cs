using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Saloon.Domain.Entities;

namespace Saloon.Application.Interfaces;

/// <summary>
/// Abstraction the Application layer depends on, so handlers can be unit tested
/// against an in-memory/SQLite context without referencing Infrastructure.
/// </summary>
public interface IApplicationDbContext
{
    DbSet<User> users { get; }
    DbSet<Customer> customers { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<OtpCode> OtpCodes { get; }
    DbSet<ServiceCategory> ServiceCategories { get; }
    DbSet<SalonService> Services { get; }
    DbSet<Stylist> Stylists { get; }
    DbSet<StylistSkill> StylistSkills { get; }
    DbSet<StylistWorkingHour> StylistWorkingHours { get; }
    DbSet<StylistLeave> StylistLeaves { get; }
    DbSet<Appointment> Appointments { get; }
    DbSet<Promotion> Promotions { get; }
    DbSet<Coupon> Coupons { get; }
    DbSet<Review> Reviews { get; }
    DbSet<GalleryItem> GalleryItems { get; }
    DbSet<Certification> Certifications { get; }
    DbSet<SalonProfile> SalonProfiles { get; }
    DbSet<ContactMessage> ContactMessages { get; }
    DbSet<NotificationLog> NotificationLogs { get; }
    DbSet<DeviceToken> DeviceTokens { get; }

    DatabaseFacade Database { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
