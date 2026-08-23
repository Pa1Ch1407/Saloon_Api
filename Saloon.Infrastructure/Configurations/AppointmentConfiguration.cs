using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Saloon.Domain.Entities;

namespace Saloon.Infrastructure.Configurations;
public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("Appointments");
        builder.HasKey(a => a.id);
        builder.Property(a => a.BookingReference).IsRequired().HasMaxLength(20);
        builder.Property(a => a.WalkInName).HasMaxLength(100);
        builder.Property(a => a.WalkInMobile).HasMaxLength(15);
        builder.Property(a => a.Notes).HasMaxLength(500);
        builder.Property(a => a.CancellationReason).HasMaxLength(300);
        builder.Property(a => a.Status).HasConversion<int>();
        builder.Property(a => a.Source).HasConversion<int>();
        builder.Property(a => a.Price).HasPrecision(18, 2);
        builder.Property(a => a.DiscountAmount).HasPrecision(18, 2);
        builder.Property(a => a.FinalAmount).HasPrecision(18, 2);
        builder.Ignore(a => a.StartOn);

        builder.HasIndex(a => a.BookingReference).IsUnique();

        // Primary defence against double booking at the database level: one stylist
        // cannot have two live bookings starting at the same moment. The filter keeps
        // cancelled/no-show rows out of the constraint so slots can be reused.
        builder.HasIndex(a => new { a.StylistId, a.AppointmentDate, a.StartTime })
            .IsUnique()
            .HasDatabaseName("UX_Appointments_Stylist_Slot")
            .HasFilter("[Status] IN (1,2,3)");

        builder.HasIndex(a => new { a.AppointmentDate, a.Status });
        builder.HasIndex(a => new { a.CustomerId, a.AppointmentDate });

        builder.HasOne(a => a.Customer).WithMany(c => c.Appointments)
            .HasForeignKey(a => a.CustomerId).OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(a => a.Service).WithMany(s => s.Appointments)
            .HasForeignKey(a => a.ServiceId).OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Stylist).WithMany(s => s.Appointments)
            .HasForeignKey(a => a.StylistId).OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Coupon).WithMany()
            .HasForeignKey(a => a.CouponId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class PromotionConfiguration : IEntityTypeConfiguration<Promotion>
{
    public void Configure(EntityTypeBuilder<Promotion> builder)
    {
        builder.ToTable("Promotions");
        builder.HasKey(p => p.id);
        builder.Property(p => p.Title).IsRequired().HasMaxLength(150);
        builder.Property(p => p.Description).HasMaxLength(1000);
        builder.Property(p => p.BannerImageUrl).HasMaxLength(500);
        builder.Property(p => p.DiscountType).HasConversion<int>();
        builder.Property(p => p.DiscountValue).HasPrecision(18, 2);
        builder.HasIndex(p => new { p.IsActive, p.StartsOn, p.EndsOn });
    }
}

public class CouponConfiguration : IEntityTypeConfiguration<Coupon>
{
    public void Configure(EntityTypeBuilder<Coupon> builder)
    {
        builder.ToTable("Coupons");
        builder.HasKey(c => c.id);
        builder.Property(c => c.Code).IsRequired().HasMaxLength(30);
        builder.Property(c => c.DiscountType).HasConversion<int>();
        builder.Property(c => c.DiscountValue).HasPrecision(18, 2);
        builder.Property(c => c.MaxDiscountAmount).HasPrecision(18, 2);
        builder.Property(c => c.MinOrderAmount).HasPrecision(18, 2);

        builder.HasIndex(c => c.Code).IsUnique();

        builder.HasOne(c => c.Promotion).WithMany(p => p.Coupons)
            .HasForeignKey(c => c.PromotionId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("Reviews");
        builder.HasKey(r => r.id);
        builder.Property(r => r.Comment).HasMaxLength(1000);
        builder.ToTable(t => t.HasCheckConstraint("CK_Reviews_Rating", "[Rating] BETWEEN 1 AND 5"));

        builder.HasIndex(r => r.AppointmentId).IsUnique().HasFilter("[AppointmentId] IS NOT NULL");

        builder.HasOne(r => r.Customer).WithMany(c => c.Reviews)
            .HasForeignKey(r => r.CustomerId).OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.Appointment).WithMany()
            .HasForeignKey(r => r.AppointmentId).OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(r => r.Stylist).WithMany()
            .HasForeignKey(r => r.StylistId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class NotificationLogConfiguration : IEntityTypeConfiguration<NotificationLog>
{
    public void Configure(EntityTypeBuilder<NotificationLog> builder)
    {
        builder.ToTable("NotificationLogs");
        builder.HasKey(n => n.id);
        builder.Property(n => n.Destination).IsRequired().HasMaxLength(300);
        builder.Property(n => n.Subject).HasMaxLength(300);
        builder.Property(n => n.Body).IsRequired().HasMaxLength(4000);
        builder.Property(n => n.FailureReason).HasMaxLength(1000);
        builder.Property(n => n.Channel).HasConversion<int>();
        builder.Property(n => n.Type).HasConversion<int>();
        builder.Property(n => n.Status).HasConversion<int>();

        builder.HasIndex(n => new { n.Status, n.CreatedAt });
        builder.HasIndex(n => n.AppointmentId);
    }
}
