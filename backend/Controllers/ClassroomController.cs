using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Route("api/v1/classroom")]
public class ClassroomController : ControllerBase
{
    private readonly IClassroomOrchestratorService _orchestratorService;
    private readonly ILiveKitService _liveKitService;
    private readonly ILogger<ClassroomController> _logger;

    public ClassroomController(
        IClassroomOrchestratorService orchestratorService,
        ILiveKitService liveKitService,
        ILogger<ClassroomController> logger)
    {
        _orchestratorService = orchestratorService;
        _liveKitService = liveKitService;
        _logger = logger;
    }

    /// <summary>
    /// Admits a participant into a live classroom session and issues a cryptographically signed LiveKit WebRTC JWT token.
    /// </summary>
    [HttpPost("admit")]
    [ProducesResponseType(typeof(LiveKitAdmissionResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(LiveKitAdmissionResult), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(LiveKitAdmissionResult), StatusCodes.Status409Conflict)]
    public IActionResult AdmitParticipant([FromBody] ClassroomAdmitRequestDto request)
    {
        var result = _orchestratorService.AdmitParticipant(request);
        if (!result.Success)
        {
            if (result.Error != null && result.Error.Contains("capacity limit"))
            {
                return StatusCode(StatusCodes.Status409Conflict, result);
            }
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Returns sanitized LiveKit configuration summary (No raw secrets exposed).
    /// </summary>
    [HttpGet("livekit/config")]
    [ProducesResponseType(typeof(LiveKitRedactedSummary), StatusCodes.Status200OK)]
    public IActionResult GetLiveKitConfig()
    {
        var summary = _liveKitService.GetRedactedSummary();
        return Ok(summary);
    }

    /// <summary>
    /// Queries active classroom sessions.
    /// </summary>
    [HttpGet("sessions")]
    [ProducesResponseType(typeof(IEnumerable<ClassroomSessionRecord>), StatusCodes.Status200OK)]
    public IActionResult GetActiveSessions()
    {
        var sessions = _orchestratorService.GetActiveSessions();
        return Ok(sessions);
    }
}
