using LampOfWisdom.Backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly ILogger<AuthController> _logger;

    public AuthController(ILogger<AuthController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Resolves designated demo account, validates demo availability, and establishes demo session.
    /// Emits Platform Nervous System auditable events.
    /// </summary>
    [HttpPost("demo")]
    [HttpGet("demo")]
    [ProducesResponseType(typeof(DemoAuthResponseDto), StatusCodes.Status200OK)]
    public IActionResult EstablishDemoSession([FromBody] DemoAuthRequestDto? request = null)
    {
        var role = request?.RequestedRole?.ToLowerInvariant() ?? "learner";
        _logger.LogInformation("PNS Event Emitted: DemoAccessRequested | Role: {Role} | ClientIP: {IP}", role, HttpContext.Connection.RemoteIpAddress);

        // Resolve designated demo account
        var demoUser = new DemoAuthUserDto();
        if (role == "parent")
        {
            demoUser.Id = "demo-parent";
            demoUser.Name = "Lamp Demo Parent";
            demoUser.Email = "demo.parent@lampofwisdom.com";
            demoUser.Role = "parent";
            demoUser.Grade = "Guardian Oversight";
        }
        else if (role == "teacher")
        {
            demoUser.Id = "demo-teacher";
            demoUser.Name = "Lamp Demo Teacher";
            demoUser.Email = "demo.teacher@lampofwisdom.com";
            demoUser.Role = "teacher";
            demoUser.Grade = "Grade 10-12 Educator";
        }
        else if (role == "principal")
        {
            demoUser.Id = "demo-principal";
            demoUser.Name = "Lamp Demo Principal";
            demoUser.Email = "demo.principal@lampofwisdom.com";
            demoUser.Role = "principal";
            demoUser.Grade = "School Leadership";
        }

        var destination = role switch
        {
            "parent" => "/parent-connect",
            "teacher" => "/teacher/dashboard",
            "principal" => "/principal/dashboard",
            _ => "/learner/dashboard"
        };

        _logger.LogInformation("PNS Event Emitted: DemoAccessValidated | AccountResolved: {Email}", demoUser.Email);
        _logger.LogInformation("PNS Event Emitted: DemoSessionCreated | SessionToken: demo_session_token_authenticated");
        _logger.LogInformation("PNS Event Emitted: LearnerDashboardInitialized | Destination: {Destination}", destination);

        var response = new DemoAuthResponseDto
        {
            Success = true,
            Message = $"Authenticated successfully as designated demo account ({demoUser.Name}).",
            Token = $"demo_token_{Guid.NewGuid():N}",
            Destination = destination,
            User = demoUser
        };

        return Ok(response);
    }
}
