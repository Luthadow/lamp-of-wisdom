using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace LampOfWisdom.Backend.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static string? GetAuthenticatedUserId(this ClaimsPrincipal principal) =>
        principal.FindFirstValue(ClaimTypes.NameIdentifier) ??
        principal.FindFirstValue(JwtRegisteredClaimNames.Sub);

    public static bool HasUserId(this ClaimsPrincipal principal, string userId) =>
        string.Equals(principal.GetAuthenticatedUserId(), userId, StringComparison.Ordinal);
}
