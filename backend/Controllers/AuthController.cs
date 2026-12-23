using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController : ControllerBase
{
    private const string RefreshCookieName = "lamp_refresh";
    private readonly UserManager<LampUser> _userManager;
    private readonly SignInManager<LampUser> _signInManager;
    private readonly LampDbContext _db;
    private readonly IAccessTokenService _accessTokens;
    private readonly JwtAuthOptions _options;
    private readonly IHostEnvironment _environment;
    private static readonly HashSet<string> AllowedOrigins = new(StringComparer.OrdinalIgnoreCase)
    {
        "https://www.lampofwisdom.com",
        "https://lampofwisdom.com",
        "https://lamp-wisdom-frontend-staging.up.railway.app"
    };

    public AuthController(
        UserManager<LampUser> userManager,
        SignInManager<LampUser> signInManager,
        LampDbContext db,
        IAccessTokenService accessTokens,
        JwtAuthOptions options,
        IHostEnvironment environment)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _db = db;
        _accessTokens = accessTokens;
        _options = options;
        _environment = environment;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (!HasTrustedOrigin())
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        if (request.Subjects is null ||
            request.Subjects.Count > 20 ||
            request.Subjects.Any(subject => string.IsNullOrWhiteSpace(subject) || subject.Length > 80))
        {
            ModelState.AddModelError(nameof(request.Subjects), "Each subject must contain 1 to 80 non-whitespace characters.");
            return ValidationProblem(ModelState);
        }

        var user = new LampUser
        {
            UserName = request.Email.Trim(),
            Email = request.Email.Trim(),
            DisplayName = request.Name.Trim(),
            PlatformRole = "learner",
            EmailConfirmed = false,
            Grade = request.Grade?.Trim(),
            School = request.School?.Trim(),
            SubjectsJson = JsonSerializer.Serialize(request.Subjects),
            CreatedAtUtc = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(error.Code, error.Description);
            }

            return ValidationProblem(ModelState);
        }

        await IssueSecurityTokenAsync(user, "email-verification", TimeSpan.FromHours(24));
        return StatusCode(StatusCodes.Status201Created,
            new RegistrationResponse(user.Id, "Registration received. Verify your email before signing in.", true));
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!HasTrustedOrigin())
        {
            return Forbid();
        }

        var email = request.Email.Trim();
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            return Unauthorized(new { message = "Invalid email or password." });
        }

        if (!user.EmailConfirmed)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "Email verification is required before signing in." });
        }

        if (await _userManager.IsLockedOutAsync(user))
        {
            return StatusCode(StatusCodes.Status403Forbidden, new { message = "This account is suspended." });
        }

        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
        if (!result.Succeeded)
        {
            return Unauthorized(new { message = "Invalid email or password." });
        }

        var accessToken = _accessTokens.Issue(user);
        var refreshToken = await CreateRefreshTokenAsync(user);
        SetRefreshCookie(refreshToken);
        return Ok(new LoginResponse(accessToken.Token, accessToken.ExpiresAtUtc, ToUserResponse(user)));
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Refresh()
    {
        if (!HasTrustedOrigin())
        {
            return Forbid();
        }

        if (!Request.Cookies.TryGetValue(RefreshCookieName, out var presentedToken) ||
            string.IsNullOrWhiteSpace(presentedToken))
        {
            return Unauthorized(new { message = "A valid refresh session is required." });
        }

        var tokenHash = HashToken(presentedToken);
        var storedToken = await _db.RefreshTokens
            .AsNoTracking()
            .SingleOrDefaultAsync(token => token.TokenHash == tokenHash);
        var now = DateTime.UtcNow;

        if (storedToken is null || storedToken.RevokedAtUtc is not null || storedToken.ExpiresAtUtc <= now)
        {
            ClearRefreshCookie();
            return Unauthorized(new { message = "The refresh session is invalid or expired." });
        }

        if (storedToken.RevokedAtUtc is not null || storedToken.ExpiresAtUtc <= now)
        {
            ClearRefreshCookie();
            return Unauthorized(new { message = "The refresh session has already been used." });
        }

        storedToken.RevokedAtUtc = now;
        await _db.SaveChangesAsync();

        var user = await _userManager.FindByIdAsync(storedToken.UserId);
        if (user is null || await _userManager.IsLockedOutAsync(user))
        {
            ClearRefreshCookie();
            return Unauthorized(new { message = "The account is unavailable." });
        }

        var accessToken = _accessTokens.Issue(user);
        var rotatedToken = await CreateRefreshTokenAsync(user);
        SetRefreshCookie(rotatedToken);
        return Ok(new LoginResponse(accessToken.Token, accessToken.ExpiresAtUtc, ToUserResponse(user)));
    }

    [AllowAnonymous]
    [HttpPost("email-verification/request")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    public async Task<IActionResult> RequestEmailVerification([FromBody] EmailVerificationRequest request)
    {
        if (!HasTrustedOrigin())
        {
            return Forbid();
        }

        var user = await _userManager.FindByEmailAsync(request.Email.Trim());
        if (user is not null && !user.EmailConfirmed)
        {
            await IssueSecurityTokenAsync(user, "email-verification", TimeSpan.FromHours(24));
        }

        return Accepted(new { message = "If the account requires verification, instructions have been queued." });
    }

    [AllowAnonymous]
    [HttpPost("email-verification/confirm")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ConfirmEmailVerification([FromBody] SecurityTokenRequest request)
    {
        if (!HasTrustedOrigin())
        {
            return Forbid();
        }

        var now = DateTime.UtcNow;
        var tokenHash = HashToken(request.Token);
        var securityToken = await _db.AccountSecurityTokens
            .SingleOrDefaultAsync(token =>
                token.TokenHash == tokenHash &&
                token.Purpose == "email-verification" &&
                token.UsedAtUtc == null &&
                token.ExpiresAtUtc > now);

        if (securityToken is null)
        {
            return BadRequest(new { message = "The verification token is invalid or expired." });
        }

        var user = await _userManager.FindByIdAsync(securityToken.UserId);
        if (user is null)
        {
            return BadRequest(new { message = "The verification token is invalid or expired." });
        }

        securityToken.UsedAtUtc = now;
        user.EmailConfirmed = true;
        await _db.SaveChangesAsync();
        await _userManager.UpdateAsync(user);
        return Ok(new { message = "Email verified successfully." });
    }

    [AllowAnonymous]
    [HttpPost("password-recovery/request")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    public async Task<IActionResult> RequestPasswordRecovery([FromBody] EmailVerificationRequest request)
    {
        if (!HasTrustedOrigin())
        {
            return Forbid();
        }

        var user = await _userManager.FindByEmailAsync(request.Email.Trim());
        if (user is not null)
        {
            await IssueSecurityTokenAsync(user, "password-reset", TimeSpan.FromMinutes(30));
        }

        return Accepted(new { message = "If the account exists, password recovery instructions have been queued." });
    }

    [AllowAnonymous]
    [HttpPost("password-recovery/confirm")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ConfirmPasswordRecovery([FromBody] PasswordRecoveryConfirmRequest request)
    {
        if (!HasTrustedOrigin())
        {
            return Forbid();
        }

        var now = DateTime.UtcNow;
        var tokenHash = HashToken(request.Token);
        var securityToken = await _db.AccountSecurityTokens
            .SingleOrDefaultAsync(token =>
                token.TokenHash == tokenHash &&
                token.Purpose == "password-reset" &&
                token.UsedAtUtc == null &&
                token.ExpiresAtUtc > now);

        if (securityToken is null)
        {
            return BadRequest(new { message = "The recovery token is invalid or expired." });
        }

        var user = await _userManager.FindByIdAsync(securityToken.UserId);
        if (user is null)
        {
            return BadRequest(new { message = "The recovery token is invalid or expired." });
        }

        var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, resetToken, request.NewPassword);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(error.Code, error.Description);
            }
            return ValidationProblem(ModelState);
        }

        securityToken.UsedAtUtc = now;
        var activeRefreshTokens = await _db.RefreshTokens
            .Where(token => token.UserId == user.Id && token.RevokedAtUtc == null)
            .ToListAsync();
        foreach (var refreshToken in activeRefreshTokens)
        {
            refreshToken.RevokedAtUtc = now;
        }
        await _db.SaveChangesAsync();
        return Ok(new { message = "Password reset successfully." });
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        if (Request.Cookies.TryGetValue(RefreshCookieName, out var presentedToken) &&
            !string.IsNullOrWhiteSpace(presentedToken))
        {
            var tokenHash = HashToken(presentedToken);
            var now = DateTime.UtcNow;
            var refreshToken = await _db.RefreshTokens
                .SingleOrDefaultAsync(token => token.TokenHash == tokenHash && token.RevokedAtUtc == null);
            if (refreshToken is not null)
            {
                refreshToken.RevokedAtUtc = now;
                await _db.SaveChangesAsync();
            }
        }

        ClearRefreshCookie();
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(typeof(AuthUserResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> Me()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = userId is null ? null : await _userManager.FindByIdAsync(userId);
        return user is null ? Unauthorized() : Ok(ToUserResponse(user));
    }

    private async Task<string> CreateRefreshTokenAsync(LampUser user)
    {
        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        _db.RefreshTokens.Add(new RefreshTokenEntity
        {
            TokenHash = HashToken(token),
            UserId = user.Id,
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(_options.RefreshTokenDays)
        });
        await _db.SaveChangesAsync();
        return token;
    }

    private async Task IssueSecurityTokenAsync(LampUser user, string purpose, TimeSpan lifetime)
    {
        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
        var now = DateTime.UtcNow;
        var existingTokens = await _db.AccountSecurityTokens
            .Where(item =>
                item.UserId == user.Id &&
                item.Purpose == purpose &&
                item.UsedAtUtc == null)
            .ToListAsync();
        foreach (var existingToken in existingTokens)
        {
            existingToken.UsedAtUtc = now;
        }

        _db.AccountSecurityTokens.Add(new AccountSecurityTokenEntity
        {
            TokenHash = HashToken(token),
            UserId = user.Id,
            Purpose = purpose,
            CreatedAtUtc = now,
            ExpiresAtUtc = now.Add(lifetime)
        });
        _db.OutboxEvents.Add(new OutboxEventEntity
        {
            EventType = purpose == "email-verification"
                ? "account.email-verification.requested"
                : "account.password-reset.requested",
            CorrelationId = Guid.NewGuid().ToString("N"),
            PayloadJson = JsonSerializer.Serialize(new
            {
                userId = user.Id,
                email = user.Email,
                purpose,
                expiresAtUtc = now.Add(lifetime)
            })
        });
        await _db.SaveChangesAsync();
    }

    private void SetRefreshCookie(string token) =>
        Response.Cookies.Append(RefreshCookieName, token, RefreshCookieOptions());

    private CookieOptions RefreshCookieOptions() => new()
    {
        HttpOnly = true,
        Secure = _environment.IsProduction() || HttpContext.Request.IsHttps,
        SameSite = _environment.IsProduction() ? SameSiteMode.None : SameSiteMode.Lax,
        Path = "/api/v1/auth",
        Expires = DateTimeOffset.UtcNow.AddDays(_options.RefreshTokenDays),
        IsEssential = true
    };

    private void ClearRefreshCookie()
    {
        Response.Cookies.Delete(RefreshCookieName, new CookieOptions
        {
            HttpOnly = true,
            Secure = _environment.IsProduction() || HttpContext.Request.IsHttps,
            SameSite = _environment.IsProduction() ? SameSiteMode.None : SameSiteMode.Lax,
            Path = "/api/v1/auth"
        });
    }

    private static string HashToken(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    private bool HasTrustedOrigin()
    {
        var origin = Request.Headers.Origin.ToString();
        return AllowedOrigins.Contains(origin) ||
               (_environment.IsDevelopment() &&
                origin is "http://localhost:5173" or "http://localhost:8080" or "http://127.0.0.1:5173");
    }

    private static AuthUserResponse ToUserResponse(LampUser user) =>
        new(user.Id, user.DisplayName, user.Email ?? string.Empty, user.PlatformRole, user.Grade, user.School);
}

public sealed class RegisterRequest
{
    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(120, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.EmailAddress]
    [System.ComponentModel.DataAnnotations.StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(128, MinimumLength = 12)]
    public string Password { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.StringLength(40)]
    public string? Grade { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(160)]
    public string? School { get; set; }

    [System.ComponentModel.DataAnnotations.MaxLength(20)]
    public List<string> Subjects { get; set; } = new();
}

public sealed class LoginRequest
{
    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.EmailAddress]
    public string Email { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    public string Password { get; set; } = string.Empty;
}

public sealed record AuthUserResponse(
    string Id,
    string Name,
    string Email,
    string Role,
    string? Grade,
    string? School);

public sealed record LoginResponse(
    string AccessToken,
    DateTime ExpiresAtUtc,
    AuthUserResponse User);

public sealed record RegistrationResponse(
    string UserId,
    string Message,
    bool EmailVerificationRequired);

public sealed class EmailVerificationRequest
{
    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.EmailAddress]
    public string Email { get; set; } = string.Empty;
}

public sealed class SecurityTokenRequest
{
    [System.ComponentModel.DataAnnotations.Required]
    public string Token { get; set; } = string.Empty;
}

public sealed class PasswordRecoveryConfirmRequest
{
    [System.ComponentModel.DataAnnotations.Required]
    public string Token { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(128, MinimumLength = 12)]
    public string NewPassword { get; set; } = string.Empty;
}
