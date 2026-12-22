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

        var accessToken = _accessTokens.Issue(user);
        var refreshToken = await CreateRefreshTokenAsync(user);
        SetRefreshCookie(refreshToken);
        return StatusCode(StatusCodes.Status201Created,
            new LoginResponse(accessToken.Token, accessToken.ExpiresAtUtc, ToUserResponse(user)));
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

        await using var transaction = await _db.Database.BeginTransactionAsync();
        var revoked = await _db.RefreshTokens
            .Where(token => token.TokenHash == tokenHash &&
                            token.RevokedAtUtc == null &&
                            token.ExpiresAtUtc > now)
            .ExecuteUpdateAsync(update => update.SetProperty(token => token.RevokedAtUtc, now));

        if (revoked != 1)
        {
            await transaction.RollbackAsync();
            ClearRefreshCookie();
            return Unauthorized(new { message = "The refresh session has already been used." });
        }

        var user = await _userManager.FindByIdAsync(storedToken.UserId);
        if (user is null || await _userManager.IsLockedOutAsync(user))
        {
            await transaction.CommitAsync();
            ClearRefreshCookie();
            return Unauthorized(new { message = "The account is unavailable." });
        }

        var accessToken = _accessTokens.Issue(user);
        var rotatedToken = await CreateRefreshTokenAsync(user);
        await transaction.CommitAsync();
        SetRefreshCookie(rotatedToken);
        return Ok(new LoginResponse(accessToken.Token, accessToken.ExpiresAtUtc, ToUserResponse(user)));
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
            await _db.RefreshTokens
                .Where(token => token.TokenHash == tokenHash && token.RevokedAtUtc == null)
                .ExecuteUpdateAsync(update => update.SetProperty(token => token.RevokedAtUtc, now));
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
