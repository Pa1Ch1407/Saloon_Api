using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Saloon.Application.Common;
using Saloon.Application.Interfaces;
using Saloon.Domain.Common;
using Saloon.Domain.Entities;
using Saloon.Domain.Enums;

namespace Saloon.Infrastructure.Authentication;

public class OtpService(
    IApplicationDbContext db,
    IEmailSender emailSender,
    ISmsSender smsSender,
    IDateTimeProvider clock,
    ILogger<OtpService> logger) : IOtpService
{
    public async Task<DateTime> IssueAsync(
        User user, OtpChannel channel, string destination, OtpPurpose purpose, CancellationToken ct)
    {
        var code = GenerateCode();
        var expiresAt = clock.UtcNow.AddMinutes(BusinessRules.OtpValidityMinutes);

        // Invalidate any earlier codes for the same purpose so only the newest one works.
        var previous = await db.OtpCodes
            .Where(o => o.userId == user.id && o.Purpose == purpose && o.ConsumedAt == null)
            .ToListAsync(ct);

        foreach (var old in previous) old.ConsumedAt = clock.UtcNow;

        db.OtpCodes.Add(new OtpCode
        {
            userId = user.id,
            CodeHash = Hash(code),
            Purpose = purpose,
            Channel = channel,
            Destination = destination,
            ExpiresAt = expiresAt,
            Created = clock.UtcNow
        });

        await db.SaveChangesAsync(ct);

        var text = $"Your Saloon verification code is {code}. It expires in {BusinessRules.OtpValidityMinutes} minutes. Never share this code.";

        if (channel == OtpChannel.Email)
        {
            await emailSender.SendAsync(new EmailMessage(destination, "Your Saloon login code",
                $"<p>Hi,</p><p>Your one time password is <strong>{code}</strong>.</p>" +
                $"<p>It expires in {BusinessRules.OtpValidityMinutes} minutes. If you did not request this, please ignore this email.</p>"), ct);
        }
        else
        {
            await smsSender.SendAsync(new SmsMessage(destination, text), ct);
        }

        logger.LogInformation("Issued {Purpose} OTP to user {UserId} via {Channel}", purpose, user.id, channel);
        return expiresAt;
    }

    public async Task VerifyAsync(Guid userId, string code, OtpPurpose purpose, CancellationToken ct)
    {
        var otp = await db.OtpCodes
            .Where(o => o.userId == userId && o.Purpose == purpose && o.ConsumedAt == null)
            .OrderByDescending(o => o.Created)
            .FirstOrDefaultAsync(ct)
            ?? throw new AuthenticationFailedException("No active OTP found. Please request a new one.");

        if (!otp.IsUsable(clock.UtcNow, BusinessRules.OtpMaxVerifyAttempts))
        {
            otp.ConsumedAt = clock.UtcNow;
            await db.SaveChangesAsync(ct);
            throw new AuthenticationFailedException("This OTP has expired or has been tried too many times. Please request a new one.");
        }

        otp.AttemptCount++;

        // Fixed-time comparison so a wrong code cannot be discovered by timing.
        var matches = CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(otp.CodeHash), Encoding.UTF8.GetBytes(Hash(code)));

        if (!matches)
        {
            await db.SaveChangesAsync(ct);
            var left = BusinessRules.OtpMaxVerifyAttempts - otp.AttemptCount;
            throw new AuthenticationFailedException(
                left > 0 ? $"Incorrect OTP. {left} attempt(s) remaining." : "Incorrect OTP. Please request a new one.");
        }

        otp.ConsumedAt = clock.UtcNow;
        await db.SaveChangesAsync(ct);
    }

    private static string GenerateCode()
    {
        var max = (int)Math.Pow(10, BusinessRules.OtpLength);
        return RandomNumberGenerator.GetInt32(0, max).ToString(new string('0', BusinessRules.OtpLength));
    }

    private static string Hash(string code)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(code)));
}
