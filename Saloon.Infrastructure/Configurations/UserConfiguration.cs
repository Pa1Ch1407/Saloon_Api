using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Saloon.Domain.Entities;

namespace Saloon.Infrastructure.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");
            builder.HasKey(x => x.id);
            builder.Property(x => x.Email).HasMaxLength(300);
            builder.Property(x => x.Mobile).HasMaxLength(10);
            builder.Property(x=>x.IsActive).IsRequired();
            builder.Property(x=>x.CreateAt).IsRequired();
            builder.HasIndex(x=>x.Email).IsUnique();
            builder.HasIndex(x => x.Mobile).IsUnique();
        }
    }
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customers");
            builder.HasKey(x => x.id);
            builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
            builder.Property(x => x.Gender).HasMaxLength(20);
            builder.Property(x => x.IsActive).IsRequired();
            builder.Property(x => x.CreatedAt).IsRequired();
            builder.HasOne(x => x.user).WithOne().HasForeignKey<Customer>(x => x.userId).OnDelete(DeleteBehavior.Cascade);
            builder.HasIndex(x => x.userId).IsUnique();
        }
    }
    public class OtpCodeConfiguration : IEntityTypeConfiguration<OtpCode>
    {
        public void Configure(EntityTypeBuilder<OtpCode> builder)
        {
            builder.ToTable("OtpCodes");
            builder.HasKey(o => o.id);
            builder.Property(o=>o.CodeHash).IsRequired().HasMaxLength(128);
            builder.Property(o => o.Destination).IsRequired().HasMaxLength(300);
            builder.Property(o => o.Purpose).HasConversion<int>();
            builder.Property(o => o.Channel).HasConversion<int>();

            builder.HasIndex(o => new { o.userId, o.Purpose, o.ExpiresAt });

            builder.HasOne(o => o.User).WithMany(u => u.OtpCodes)
                .HasForeignKey(o => o.userId).OnDelete(DeleteBehavior.Cascade);
        }
    }
    public class DeviceTokenConfiguration : IEntityTypeConfiguration<DeviceToken>
    {
        public void Configure(EntityTypeBuilder<DeviceToken> builder)
        {
            builder.ToTable("DeviceTokens");
            builder.HasKey(d => d.id);
            builder.Property(d => d.Token).IsRequired().HasMaxLength(500);
            builder.Property(d => d.platform).HasMaxLength(20);
            builder.HasIndex(d => d.Token).IsUnique();

            builder.HasOne(d => d.user).WithMany()
                .HasForeignKey(d => d.userId).OnDelete(DeleteBehavior.Cascade);
        }
    }
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.ToTable("RefreshTokens");
            builder.HasKey(r => r.id);
            builder.Property(r => r.TokenHash).IsRequired().HasMaxLength(128);
            builder.Property(r => r.ReplacedByTokenHash).HasMaxLength(128);
            builder.Property(r => r.CreatedbyIp).HasMaxLength(64);

            builder.HasIndex(r => r.TokenHash).IsUnique();
            builder.HasIndex(r => new { r.userId, r.ExipresAt });

            builder.HasOne(r => r.user).WithMany(u => u.RefreshTokens)
                .HasForeignKey(r => r.userId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
