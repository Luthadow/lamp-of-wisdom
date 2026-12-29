using System.Globalization;
using System.Security.Claims;

namespace LampOfWisdom.Backend.Services;

public static class PlatformOwnerMfaAuthorization
{
    public static bool IsVerifiedWithinWindow(this ClaimsPrincipal principal, DateTimeOffset now)
    {
        var claimValue = principal.FindFirst("mfa_verified_at")?.Value;
        if (!long.TryParse(claimValue, NumberStyles.None, CultureInfo.InvariantCulture, out var verifiedAtUnixSeconds))
        {
            return false;
        }

        return verifiedAtUnixSeconds >= now.AddHours(-8).ToUnixTimeSeconds() &&
               verifiedAtUnixSeconds <= now.ToUnixTimeSeconds();
    }
}
