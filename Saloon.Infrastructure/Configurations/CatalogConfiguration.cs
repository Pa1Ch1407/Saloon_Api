using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Saloon.Domain.Entities;

namespace Saloon.Infrastructure.Configurations
{
    public class ServiceCategoryConfiguration : IEntityTypeConfiguration<ServiceCategory>
    {
        public void Configure(EntityTypeBuilder<ServiceCategory> builder)
        {
            builder.ToTable("ServiceCategories");
            builder.HasKey(c => c.id);
            builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
            builder.Property(c => c.Description).HasMaxLength(500);
            builder.Property(c => c.Type).HasConversion<int>();
            builder.HasIndex(c => c.Name).IsUnique();
        }
    }
    public class SalonServiceConfiguration : IEntityTypeConfiguration<SalonService>
    {
        public void Configure(EntityTypeBuilder<SalonService> builder)
        {
            builder.ToTable("Services");
            builder.HasKey(s => s.id);

            builder.Property(s => s.Name).IsRequired().HasMaxLength(150);
            builder.Property(s => s.Description).HasMaxLength(1000);
            builder.Property(s => s.Price).HasPrecision(18, 2);
            builder.Ignore(s => s.TotalBlockMinutes);

            builder.HasOne(s => s.Category).WithMany(c => c.Services)
                .HasForeignKey(s => s.CategoryId).OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(s => new { s.CategoryId, s.Name }).IsUnique();
        }
    }
    public class StylistConfiguration : IEntityTypeConfiguration<Stylist>
    {
        public void Configure(EntityTypeBuilder<Stylist> builder)
        {
            builder.ToTable("Stylists");
            builder.HasKey(s => s.id);

            builder.Property(s => s.Name).IsRequired().HasMaxLength(100);
            builder.Property(s => s.Designation).HasMaxLength(100);
            builder.Property(s => s.Bio).HasMaxLength(1000);

            builder.HasOne(s => s.user).WithMany()
                .HasForeignKey(s => s.userId).OnDelete(DeleteBehavior.SetNull);
        }
    }
    public class StylistSkillConfiguration : IEntityTypeConfiguration<StylistSkill>
    {
        public void Configure(EntityTypeBuilder<StylistSkill> builder)
        {
            builder.ToTable("StylistSkills");
            builder.HasKey(s => new { s.StylistId, s.ServiceId });

            builder.HasOne(s => s.Stylist).WithMany(s => s.Skills)
                .HasForeignKey(s => s.StylistId).OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(s => s.Service).WithMany(s => s.StylistSkills)
                .HasForeignKey(s => s.ServiceId).OnDelete(DeleteBehavior.Cascade);
        }
    }
    public class StylistWorkingHourConfiguration : IEntityTypeConfiguration<StylistWorkingHour>
    {
        public void Configure(EntityTypeBuilder<StylistWorkingHour> builder)
        {
            builder.ToTable("StylistWorkingHours");
            builder.HasKey(w => w.id);
            builder.Property(w => w.DayOfWeek).HasConversion<int>();

            builder.HasIndex(w => new { w.StylistId, w.DayOfWeek }).IsUnique();

            builder.HasOne(w => w.Stylist).WithMany(s => s.WorkingHours)
                .HasForeignKey(w => w.StylistId).OnDelete(DeleteBehavior.Cascade);
        }
    }
    public class StylistLeaveConfiguration : IEntityTypeConfiguration<StylistLeave>
    {
        public void Configure(EntityTypeBuilder<StylistLeave> builder)
        {
            builder.ToTable("StylistLeaves");
            builder.HasKey(l => l.id);
            builder.Property(l => l.Reason).HasMaxLength(300);
            builder.HasIndex(l => new { l.StylistId, l.FromDate, l.ToDate });

            builder.HasOne(l => l.Stylist).WithMany(s => s.Leaves)
                .HasForeignKey(l => l.StylistId).OnDelete(DeleteBehavior.Cascade);
        }
    }
    public class CertificationConfiguration : IEntityTypeConfiguration<Certification>
    {
        public void Configure(EntityTypeBuilder<Certification> builder)
        {
            builder.ToTable("Certifications");
            builder.HasKey(c => c.id);
            builder.Property(c => c.Title).IsRequired().HasMaxLength(200);
            builder.Property(c => c.IssuedBy).HasMaxLength(200);

            builder.HasOne(c => c.Stylist).WithMany(s => s.Certifications)
                .HasForeignKey(c => c.StylistId).OnDelete(DeleteBehavior.Cascade);
        }
    }
    public class SalonProfileConfiguration : IEntityTypeConfiguration<SalonProfile>
    {
        public void Configure(EntityTypeBuilder<SalonProfile> builder)
        {
            builder.ToTable("SalonProfiles");
            builder.HasKey(p => p.id);
            builder.Property(p => p.Name).IsRequired().HasMaxLength(150);
            builder.Property(p => p.Story).HasMaxLength(4000);
            builder.Property(p => p.AddressLine1).HasMaxLength(200);
            builder.Property(p => p.AddressLine2).HasMaxLength(200);
            builder.Property(p => p.City).HasMaxLength(100);
            builder.Property(p => p.Pincode).HasMaxLength(10);
            builder.Property(p => p.ContactEmail).HasMaxLength(300);
            builder.Property(p => p.ContactMobile).HasMaxLength(15);
        }
    }
    public class ContactMessageConfiguration : IEntityTypeConfiguration<ContactMessage>
    {
        public void Configure(EntityTypeBuilder<ContactMessage> builder)
        {
            builder.ToTable("ContactMessages");
            builder.HasKey(m => m.id);
            builder.Property(m => m.Name).IsRequired().HasMaxLength(100);
            builder.Property(m => m.Email).HasMaxLength(300);
            builder.Property(m => m.Mobile).HasMaxLength(15);
            builder.Property(m => m.Message).IsRequired().HasMaxLength(2000);
        }
    }
    public class GalleryItemConfiguration : IEntityTypeConfiguration<GalleryItem>
    {
        public void Configure(EntityTypeBuilder<GalleryItem> builder)
        {
            builder.ToTable("GalleryItems");
            builder.HasKey(g => g.id);
            builder.Property(g => g.Title).IsRequired().HasMaxLength(200);
            builder.Property(g => g.Description).HasMaxLength(1000);
            builder.Property(g => g.MediaUrl).IsRequired().HasMaxLength(500);
            builder.Property(g => g.AfterMediaUrl).HasMaxLength(500);
            builder.Property(g => g.MediaType).HasConversion<int>();

            builder.HasOne(g => g.Service).WithMany()
                .HasForeignKey(g => g.ServiceId).OnDelete(DeleteBehavior.SetNull);
        }
    }
}
