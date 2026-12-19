using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

public class StaffEnrollmentDto
{
    public string SchoolId { get; set; } = "SCH-001";
    public string TeacherName { get; set; } = string.Empty;
    public string TeacherEmail { get; set; } = string.Empty;
    public string Subject { get; set; } = "Mathematics";
    public List<string> Grades { get; set; } = new() { "Grade 10", "Grade 11" };
}

[ApiController]
[Route("api/v1/school")]
public class SchoolAdminController : ControllerBase
{
    private static readonly List<StaffEnrollmentDto> _staffStore = new()
    {
        new StaffEnrollmentDto { SchoolId = "SCH-001", TeacherName = "Dr. M. Khumalo", TeacherEmail = "khumalo@school.ac.za", Subject = "Mathematics", Grades = new List<string> { "Grade 11", "Grade 12" } },
        new StaffEnrollmentDto { SchoolId = "SCH-001", TeacherName = "Mrs. S. Botha", TeacherEmail = "botha@school.ac.za", Subject = "Physical Sciences", Grades = new List<string> { "Grade 10", "Grade 11", "Grade 12" } }
    };

    /// <summary>
    /// Returns teaching staff roster scoped strictly by institutional School ID.
    /// </summary>
    [HttpGet("staff/{schoolId}")]
    public IActionResult GetStaff(string schoolId)
    {
        var staff = _staffStore.Where(s => s.SchoolId.Equals(schoolId, StringComparison.OrdinalIgnoreCase)).ToList();
        return Ok(staff);
    }

    /// <summary>
    /// Enrolls a new teacher staff member for an authorized school principal.
    /// </summary>
    [HttpPost("staff/enroll")]
    public IActionResult EnrollStaff([FromBody] StaffEnrollmentDto request)
    {
        if (string.IsNullOrEmpty(request.TeacherName) || string.IsNullOrEmpty(request.TeacherEmail))
        {
            return BadRequest(new { message = "Teacher Name and Email are required." });
        }

        _staffStore.Add(request);
        return Ok(request);
    }
}
