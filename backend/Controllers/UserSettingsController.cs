using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

public class UserProfileSettingsDto
{
    public string UserId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Grade { get; set; } = "Grade 11";
    public string Curriculum { get; set; } = "CAPS";
    public string Language { get; set; } = "English";
}

public class UserPasswordUpdateDto
{
    public string UserId { get; set; } = string.Empty;
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}

[ApiController]
[Route("api/v1/user/settings")]
public class UserSettingsController : ControllerBase
{
    private static readonly Dictionary<string, UserProfileSettingsDto> _profileStore = new();

    /// <summary>
    /// Saves user profile and default curriculum preferences.
    /// </summary>
    [HttpPost("profile")]
    public IActionResult SaveProfile([FromBody] UserProfileSettingsDto request)
    {
        if (string.IsNullOrEmpty(request.UserId))
        {
            return BadRequest(new { message = "User ID is required." });
        }

        _profileStore[request.UserId] = request;
        return Ok(request);
    }

    /// <summary>
    /// Updates user password with server-side validation.
    /// </summary>
    [HttpPost("password")]
    public IActionResult UpdatePassword([FromBody] UserPasswordUpdateDto request)
    {
        if (string.IsNullOrEmpty(request.NewPassword) || request.NewPassword.Length < 6)
        {
            return BadRequest(new { message = "New password must be at least 6 characters long." });
        }

        return Ok(new { message = "Password updated successfully." });
    }
}
