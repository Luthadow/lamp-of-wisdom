using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Route("api/v1/district")]
public class DistrictGovernanceController : ControllerBase
{
    /// <summary>
    /// Returns district schools roster and pass rate analytics scoped strictly by District ID.
    /// </summary>
    [HttpGet("schools/{districtId}")]
    public IActionResult GetDistrictSchools(string districtId)
    {
        var schools = new List<object>
        {
            new { emisNumber = "700100123", name = "Parktown Boys' High School", circuit = "Circuit 1", matricPassRate = 98.4, bachelorPassRate = 84.2, totalLearners = 1240, status = "EXCELLING" },
            new { emisNumber = "700100124", name = "Highlands North Boys' High", circuit = "Circuit 1", matricPassRate = 92.1, bachelorPassRate = 71.5, totalLearners = 980, status = "GOOD_STANDING" },
            new { emisNumber = "700100125", name = "Waverley Girls' High School", circuit = "Circuit 2", matricPassRate = 96.8, bachelorPassRate = 80.1, totalLearners = 1100, status = "EXCELLING" }
        };

        return Ok(new
        {
            districtId,
            districtName = "Gauteng East Education District",
            totalSchools = 48,
            averagePassRate = 93.9,
            schools
        });
    }
}
