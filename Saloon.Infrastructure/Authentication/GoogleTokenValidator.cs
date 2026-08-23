using Google.Apis.Auth;
using Microsoft.Extensions.Options;
using Saloon.Application.Common;
using Saloon.Application.Interfaces;
using System.Threading;
using System.Threading.Tasks;

namespace Saloon.Infrastructure.Authentication;

public class GoogleAuthOptions
{
    public const string SectionName = "GoogleAuth";
    public string ClientId { get; set; } = default!;
}

public class GoogleTokenValidator(IOptions<GoogleAuthOptions> options) : IGoogleTokenValidator
{
    public async Task<GoogleUserInfo> ValidateAsync(string idToken, CancellationToken ct)
    {
        try
        {
            var settings = new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = new[] { options.Value.ClientId }
            };

            var payload = await GoogleJsonWebSignature.ValidateAsync(idToken, settings);

            if (string.IsNullOrWhiteSpace(payload.Email))
                throw new AuthenticationFailedException("Your Google account did not return an email address.");

            return new GoogleUserInfo(payload.Subject, payload.Email, payload.Name, payload.Picture, payload.EmailVerified);
        }
        catch (InvalidJwtException ex)
        {
            throw new AuthenticationFailedException($"Google sign-in failed: {ex.Message}");
        }
    }
}
