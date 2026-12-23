using LampOfWisdom.Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Authorize(Roles = PlatformRoleCodes.DistrictAdministrator)]
[Route("api/v1/district")]
public class DistrictGovernanceController : ControllerBase
{
    /// <summary>District analytics are unavailable until tenant-scoped data and persistence are configured.</summary>
    [HttpGet("schools/{districtId}")]
    public IActionResult GetDistrictSchools(string districtId)
    {
        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "District analytics are unavailable until tenant-scoped data and persistence are configured."
        });
    }
}
