using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using LampOfWisdom.Backend.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Route("api/v1/classroom")]
public class ClassroomController : ControllerBase
{
    private readonly ILiveKitService _liveKitService;

    public ClassroomController(ILiveKitService liveKitService)
    {
        _liveKitService = liveKitService;
    }

    /// <summary>
    /// Classroom admission is unavailable until sessions and tutor assignments are durably authorized.
    /// </summary>
    [HttpPost("admit")]
    [Authorize(Roles = PlatformRoleCodes.Tutor)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult AdmitParticipant([FromBody] ClassroomAdmitRequestDto request)
    {
        if (!User.HasUserId(request.UserId))
        {
            return Forbid();
        }

        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Classroom admission is unavailable until durable session and tutor authorization is configured."
        });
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
    /// Queries active classroom sessions for the platform owner.
    /// </summary>
    [HttpGet("sessions")]
    [Authorize(Policy = "PlatformOwner")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GetActiveSessions()
    {
        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Classroom session listings are unavailable until session records are stored durably."
        });
    }
}
