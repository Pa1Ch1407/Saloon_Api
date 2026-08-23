using Saloon.Domain.Enums;

namespace Saloon.Application.DTOs;

public record ServiceCategoryDto(Guid Id, string Name, ServiceCategoryType Type, string? Description, string? ImageUrl, int DisplayOrder);

public record ServiceDto(
    Guid Id,
    Guid CategoryId,
    string CategoryName,
    string Name,
    string? Description,
    decimal Price,
    int DurationMinutes,
    int BufferMinutes,
    string? ImageUrl,
    bool IsFeatured,
    bool IsActive);

public record StylistSkillDto(Guid ServiceId, string ServiceName, int ProficiencyLevel);

public record WorkingHourDto(DayOfWeek DayOfWeek, TimeOnly StartTime, TimeOnly EndTime, TimeOnly? BreakStart, TimeOnly? BreakEnd, bool IsWorkingDay);

public record StylistDto(
    Guid Id,
    string Name,
    string? Designation,
    string? Bio,
    string? ImageUrl,
    int YearsOfExperience,
    bool IsActive,
    IReadOnlyList<StylistSkillDto> Skills,
    IReadOnlyList<WorkingHourDto> WorkingHours);

public record LeaveDto(Guid Id, Guid StylistId, DateOnly FromDate, DateOnly ToDate, string? Reason, bool IsApproved);

public record PromotionDto(Guid Id, string Title, string? Description, string? BannerImageUrl, DiscountType DiscountType, decimal DiscountValue, DateTime StartsOn, DateTime EndsOn, bool ShowOnBanner, bool IsActive);

public record CouponDto(Guid Id, string Code, DiscountType DiscountType, decimal DiscountValue, decimal? MaxDiscountAmount, decimal MinOrderAmount, DateTime ValidFrom, DateTime ValidTo, int? UsageLimit, int TimesUsed, bool IsActive);

public record ReviewDto(Guid Id, string CustomerName, string? CustomerImageUrl, string? StylistName, int Rating, string? Comment, DateTime CreatedAt);

public record GalleryItemDto(Guid Id, string Title, string? Description, GalleryMediaType MediaType, string MediaUrl, string? AfterMediaUrl, string? ServiceName);

public record TeamMemberDto(Guid Id, string Name, string? Designation, string? Bio, string? ImageUrl, int YearsOfExperience, IReadOnlyList<string> Certifications);

public record HomePageDto(
    IReadOnlyList<PromotionDto> Banners,
    IReadOnlyList<ServiceDto> FeaturedServices,
    IReadOnlyList<ReviewDto> FeaturedReviews);

public record AboutUsDto(
    string SalonName,
    string? Story,
    string? AddressLine1,
    string? AddressLine2,
    string? City,
    string? Pincode,
    string? ContactEmail,
    string? ContactMobile,
    string? MapEmbedUrl,
    TimeOnly OpeningTime,
    TimeOnly ClosingTime,
    IReadOnlyList<TeamMemberDto> Team,
    IReadOnlyList<string> Achievements);
