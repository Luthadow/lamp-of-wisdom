using System.Security.Claims;
using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Services;
using Microsoft.EntityFrameworkCore;

namespace LampOfWisdom.Backend.Extensions;

public sealed class ActiveRoleAssignmentMiddleware
{
    private readonly RequestDelegate _next;

    public ActiveRoleAssignmentMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IRoleAssignmentService roleAssignments)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                context.User.FindFirstValue("sub");
            var assignmentClaim = context.User.FindFirstValue("role_assignment_id");
            var roleClaim = context.User.FindFirstValue("role");
            var sessionClaim = context.User.FindFirstValue("session_id");
            DateTime? mfaVerifiedAtUtc = long.TryParse(context.User.FindFirstValue("mfa_verified_at"), out var mfaTimestamp)
                ? DateTimeOffset.FromUnixTimeSeconds(mfaTimestamp).UtcDateTime
                : null;
            if (string.IsNullOrWhiteSpace(userId) ||
                !Guid.TryParse(assignmentClaim, out var assignmentId) ||
                !Guid.TryParse(sessionClaim, out var sessionId) ||
                string.IsNullOrWhiteSpace(roleClaim) ||
                !await SessionIsActiveAsync(context, userId, sessionId) ||
                !await roleAssignments.IsAssignmentCurrentAsync(
                    userId,
                    assignmentId,
                    roleClaim,
                    mfaVerifiedAtUtc,
                    context.RequestAborted))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new { message = "The active workspace is no longer authorised." });
                return;
            }
        }

        await _next(context);
    }

    private static async Task<bool> SessionIsActiveAsync(HttpContext context, string userId, Guid sessionId)
    {
        var db = context.RequestServices.GetRequiredService<LampDbContext>();
        var now = DateTime.UtcNow;
        return await db.UserSessions.AsNoTracking().AnyAsync(session =>
            session.SessionId == sessionId &&
            session.UserId == userId &&
            session.Status == IdentityStatusCodes.Active &&
            session.RevokedAtUtc == null &&
            session.ExpiresAtUtc > now,
            context.RequestAborted);
    }
}
