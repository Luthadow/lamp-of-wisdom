using System.Security.Claims;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

public class UserProfileSettingsDto
{
    public string? UserId { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(120, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(40)]
    public string Grade { get; set; } = "Grade 11";

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(80)]
    public string Curriculum { get; set; } = "CAPS";

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(80)]
    public string Language { get; set; } = "English";
}

public class UserPasswordUpdateDto
{
    public string? UserId { get; set; }

    [System.ComponentModel.DataAnnotations.Required]
    public string CurrentPassword { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required]
    [System.ComponentModel.DataAnnotations.StringLength(128, MinimumLength = 12)]
    public string NewPassword { get; set; } = string.Empty;
}

[ApiController]
[Authorize]
[Route("api/v1/user/settings")]
public class UserSettingsController : ControllerBase
{
    private readonly UserManager<LampUser> _userManager;
    private readonly IEmailOutbox _emailOutbox;

    public UserSettingsController(
        UserManager<LampUser> userManager,
        IEmailOutbox emailOutbox)
    {
        _userManager = userManager;
        _emailOutbox = emailOutbox;
    }

    [HttpPost("profile")]
    public async Task<IActionResult> SaveProfile([FromBody] UserProfileSettingsDto request)
    {
        if (!IsRequestedUser(request.UserId))
        {
            return Forbid();
        }

        var user = await GetCurrentUserAsync();
        if (user is null)
        {
            return Unauthorized();
        }

        user.DisplayName = request.Name.Trim();
        user.Grade = request.Grade.Trim();
        user.Curriculum = request.Curriculum.Trim();
        user.PreferredLanguage = request.Language.Trim();

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(error.Code, error.Description);
            }

            return ValidationProblem(ModelState);
        }

        return Ok(new UserProfileSettingsDto
        {
            UserId = user.Id,
            Name = user.DisplayName,
            Grade = user.Grade ?? string.Empty,
            Curriculum = user.Curriculum,
            Language = user.PreferredLanguage
        });
    }

    [HttpPost("password")]
    public async Task<IActionResult> UpdatePassword([FromBody] UserPasswordUpdateDto request)
    {
        if (!IsRequestedUser(request.UserId))
        {
            return Forbid();
        }

        var user = await GetCurrentUserAsync();
        if (user is null)
        {
            return Unauthorized();
        }

        await _emailOutbox.EnqueueAsync(new EmailEnqueueRequest(
            EmailOutboxService.IdempotencyKey("security.password-changed", Guid.NewGuid().ToString("N")),
            EmailSenderKeys.Security,
            "security.password-changed",
            "SECURITY",
            new EmailTemplateData(
                user.Email ?? string.Empty,
                string.IsNullOrWhiteSpace(user.DisplayName)
                    ? "there"
                    : user.DisplayName.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries)[0])),
            HttpContext.RequestAborted);

        var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(error.Code, error.Description);
            }

            return ValidationProblem(ModelState);
        }

        return NoContent();
    }

    private bool IsRequestedUser(string? requestedUserId)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return !string.IsNullOrWhiteSpace(currentUserId) &&
            (string.IsNullOrWhiteSpace(requestedUserId) ||
             string.Equals(currentUserId, requestedUserId, StringComparison.Ordinal));
    }

    private async Task<LampUser?> GetCurrentUserAsync()
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return string.IsNullOrWhiteSpace(currentUserId)
            ? null
            : await _userManager.FindByIdAsync(currentUserId);
    }
}
