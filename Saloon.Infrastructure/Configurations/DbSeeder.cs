using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Saloon.Domain.Entities;
using Saloon.Domain.Enums;

namespace Saloon.Infrastructure.Data;

/// <summary>
/// Applies pending migrations and seeds the reference data the app needs to be
/// usable on a fresh database: salon profile, the five service categories, a few
/// services, and one admin user.
/// </summary>
public static class DbSeeder
{
    public static async Task MigrateAndSeedAsync(SaloonDbContext db, string adminEmail, string adminMobile, ILogger logger)
    {
        await db.Database.MigrateAsync();

        if (!await db.SalonProfiles.AnyAsync())
        {
            db.SalonProfiles.Add(new SalonProfile
            {
                Name = "Saloon - Beauty Saloon",
                Story = "Founded in 2015, Saloon brings together award winning stylists and premium products.",
                City = "Hyderabad",
                ContactEmail = adminEmail,
                ContactMobile = adminMobile,
                OpeningTime = new TimeOnly(9, 0),
                ClosingTime = new TimeOnly(20, 0)
            });
        }

        if (!await db.users.AnyAsync(u => u.Role == UserRole.Admin))
        {
            db.users.Add(new User
            {
                Email = adminEmail.ToLowerInvariant(),
                Mobile = adminMobile,
                Role = UserRole.Admin,
                IsEmailVerified = true,
                IsMobileVerified = true
            });
            logger.LogInformation("Seeded admin user {Email}", adminEmail);
        }

        if (!await db.ServiceCategories.AnyAsync())
        {
            var categories = new[]
            {
                new ServiceCategory { Name = "Hair", Type = ServiceCategoryType.Hair, DisplayOrder = 1 },
                new ServiceCategory { Name = "Facial", Type = ServiceCategoryType.Facial, DisplayOrder = 2 },
                new ServiceCategory { Name = "Spa", Type = ServiceCategoryType.Spa, DisplayOrder = 3 },
                new ServiceCategory { Name = "Nails", Type = ServiceCategoryType.Nails, DisplayOrder = 4 },
                new ServiceCategory { Name = "Waxing", Type = ServiceCategoryType.Waxing, DisplayOrder = 5 }
            };

            db.ServiceCategories.AddRange(categories);

            db.Services.AddRange(
                new SalonService { Category = categories[0], Name = "Haircut & Styling", Price = 600m, DurationMinutes = 45, BufferMinutes = 15, IsFeatured = true },
                new SalonService { Category = categories[0], Name = "Global Hair Colour", Price = 2500m, DurationMinutes = 120, BufferMinutes = 15 },
                new SalonService { Category = categories[1], Name = "Hydrating Facial", Price = 1500m, DurationMinutes = 60, BufferMinutes = 15, IsFeatured = true },
                new SalonService { Category = categories[2], Name = "Aroma Body Spa", Price = 3000m, DurationMinutes = 90, BufferMinutes = 15 },
                new SalonService { Category = categories[3], Name = "Gel Manicure", Price = 900m, DurationMinutes = 45, BufferMinutes = 15 },
                new SalonService { Category = categories[4], Name = "Full Arms Waxing", Price = 500m, DurationMinutes = 30, BufferMinutes = 15 });
        }

        await db.SaveChangesAsync();

        // Give every seeded stylist a default Mon-Sat 09:00-20:00 roster.
        var stylistsWithoutHours = await db.Stylists
            .Where(s => !s.WorkingHours.Any())
            .ToListAsync();

        foreach (var stylist in stylistsWithoutHours)
        {
            foreach (var day in Enum.GetValues<DayOfWeek>())
            {
                db.StylistWorkingHours.Add(new StylistWorkingHour
                {
                    StylistId = stylist.id,
                    DayOfWeek = day,
                    StartTime = new TimeOnly(9, 0),
                    EndTime = new TimeOnly(20, 0),
                    BreakStart = new TimeOnly(13, 0),
                    BreakEnd = new TimeOnly(14, 0),
                    IsWorkingDay = day != DayOfWeek.Tuesday
                });
            }
        }

        await db.SaveChangesAsync();
    }
}
