using Saloon.Domain.Enums;

namespace Saloon.Application.DTOs;

public record OtpRequestedDto(string Destination, OtpChannel Channel, DateTime ExpiresAt, int ResendAfterSeconds);

public record AuthResultDto(
    Guid UserId,
    Guid? CustomerId,
    string Name,
    string? Email,
    string? Mobile,
    UserRole Role,
    string AccessToken,
    DateTime AccessTokenExpiresAt,
    string RefreshToken,
    DateTime RefreshTokenExpiresAt);

public record CustomerProfileDto(
    Guid CustomerId,
    Guid UserId,
    string Name,
    string? Email,
    string? Mobile,
    DateTime? DateOfBirth,
    string? Gender,
    string? ImageUrl);
