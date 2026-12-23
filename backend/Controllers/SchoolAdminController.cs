using LampOfWisdom.Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

public class StaffEnrollmentDto
{
    public string SchoolId { get; set; } = string.Empty;
    public string TeacherName { get; set; } = string.Empty;
    public string TeacherEmail { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public List<string> Grades { get; set; } = new();
}

[ApiController]
[Authorize(Roles = PlatformRoleCodes.Principal + "," + PlatformRoleCodes.SchoolAdministrator)]
[Route("api/v1/school")]
public class SchoolAdminController : ControllerBase
{
    /// <summary>Staff rosters are unavailable until tenant-scoped persistence is configured.</summary>
    [HttpGet("staff/{schoolId}")]
    public IActionResult GetStaff(string schoolId)
    {
        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Staff rosters are unavailable until tenant-scoped persistence is configured."
        });
    }

    /// <summary>Staff enrollment is unavailable until tenant-scoped persistence is configured.</summary>
    [HttpPost("staff/enroll")]
    public IActionResult EnrollStaff([FromBody] StaffEnrollmentDto request)
    {
        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Staff enrollment is unavailable until tenant-scoped persistence is configured."
        });
    }
}
