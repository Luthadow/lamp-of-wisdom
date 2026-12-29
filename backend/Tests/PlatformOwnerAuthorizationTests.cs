using System.Security.Claims;
using LampOfWisdom.Backend.Services;

namespace LampOfWisdom.Backend.Tests;

public static class PlatformOwnerAuthorizationTests
{
    public static void RunAllTests()
    {
        var now = DateTimeOffset.Parse("2026-01-01T12:00:00Z");
        Assert(Principal(now.ToUnixTimeSeconds().ToString()).IsVerifiedWithinWindow(now),
            "A current MFA verification must be accepted.");
        Assert(Principal(now.AddHours(-8).ToUnixTimeSeconds().ToString()).IsVerifiedWithinWindow(now),
            "MFA verification at the eight-hour boundary must be accepted.");
        Assert(!Principal(now.AddHours(-8).AddSeconds(-1).ToUnixTimeSeconds().ToString()).IsVerifiedWithinWindow(now),
            "MFA verification older than eight hours must be rejected.");
        Assert(!Principal(now.AddSeconds(1).ToUnixTimeSeconds().ToString()).IsVerifiedWithinWindow(now),
            "Future-dated MFA verification must be rejected.");
        Assert(!Principal("invalid").IsVerifiedWithinWindow(now),
            "Malformed MFA verification claims must be rejected.");
        Assert(!new ClaimsPrincipal(new ClaimsIdentity()).IsVerifiedWithinWindow(now),
            "Missing MFA verification claims must be rejected.");
        Console.WriteLine("All platform-owner authorization tests passed.");
    }

    private static ClaimsPrincipal Principal(string verifiedAt) =>
        new(new ClaimsIdentity(new[] { new Claim("mfa_verified_at", verifiedAt) }));

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}
