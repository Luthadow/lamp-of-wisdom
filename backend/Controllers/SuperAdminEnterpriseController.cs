using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Authorize(Policy = "PlatformOwner")]
[Route("api/v1/admin")]
public class SuperAdminEnterpriseController : ControllerBase
{
    private readonly IPayFastService _payFastService;
    private readonly IHostEnvironment _environment;

    public SuperAdminEnterpriseController(
        IPayFastService payFastService,
        IHostEnvironment environment)
    {
        _payFastService = payFastService;
        _environment = environment;
    }

    /// <summary>
    /// Returns backend-reported health telemetry; unimplemented dependency checks are marked unverified.
    /// </summary>
    [HttpGet("health")]
    [ProducesResponseType(typeof(EnterpriseHealthResponseDto), StatusCodes.Status200OK)]
    public IActionResult GetEnterpriseHealth()
    {
        var preflight = _payFastService.RunPreflightChecks();
        var response = new EnterpriseHealthResponseDto
        {
            OverallStatus = preflight.Success ? "HEALTHY" : "DEGRADED",
            Timestamp = DateTime.UtcNow.ToString("O"),
            Version = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "unknown",
            Environment = _environment.EnvironmentName,
            Subsystems = preflight.Checks
        };
        return Ok(response);
    }

    /// <summary>
    /// Returns explicit verification status for each production dependency.
    /// </summary>
    [HttpPost("preflight")]
    [ProducesResponseType(typeof(PreflightCheckResultDto), StatusCodes.Status200OK)]
    public IActionResult RunPreflightDiagnostics()
    {
        var result = _payFastService.RunPreflightChecks();

        return Ok(result);
    }

    /// <summary>
    /// Returns commercial launch gate status and requirement sign-offs.
    /// </summary>
    [HttpGet("launch-gate")]
    [ProducesResponseType(typeof(LaunchGateDetailsDto), StatusCodes.Status200OK)]
    public IActionResult GetLaunchGate()
    {
        var details = _payFastService.GetLaunchGateDetails();
        return Ok(details);
    }

    /// <summary>
    /// Launch-gate approvals are unavailable until backed by a durable audit workflow.
    /// </summary>
    [HttpPost("launch-gate/signoff")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult SignOffLaunchRequirement([FromQuery] string requirementKey, [FromQuery] bool approved, [FromQuery] string ownerId = "Platform Owner")
    {
        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Launch-gate approvals are disabled until they are backed by a durable audit workflow."
        });
    }

    /// <summary>
    /// Executive actions are unavailable until their operations and audit trail are implemented.
    /// </summary>
    [HttpPost("execute-action")]
    [ProducesResponseType(StatusCodes.Status501NotImplemented)]
    public IActionResult ExecuteExecutiveAction([FromBody] ExecutiveActionRequestDto request)
    {
        return StatusCode(StatusCodes.Status501NotImplemented, new
        {
            message = "Executive actions are unavailable until their operations and audit trail are implemented."
        });
    }

    /// <summary>
    /// Audit-log retrieval is unavailable until durable audit storage is configured.
    /// </summary>
    [HttpGet("audit-logs")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult GetAuditLogs([FromQuery] int limit = 50)
    {
        return StatusCode(StatusCodes.Status503ServiceUnavailable, new
        {
            message = "Audit-log retrieval is unavailable until durable audit storage is configured."
        });
    }
}

public class EnterpriseHealthResponseDto
{
    public string OverallStatus { get; set; } = "UNKNOWN";
    public string Timestamp { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Environment { get; set; } = string.Empty;
    public List<PreflightCheckItemDto> Subsystems { get; set; } = new();
}

public class ExecutiveActionRequestDto
{
    public string ActionName { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;
    public string OwnerId { get; set; } = "Platform Owner";
}

public class ExecutiveActionExecutionResultDto
{
    public string ActionId { get; set; } = string.Empty;
    public string ActionName { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string InitiatingAdministrator { get; set; } = string.Empty;
    public string StartTimestamp { get; set; } = string.Empty;
    public string CompletionTimestamp { get; set; } = string.Empty;
    public string AuditReference { get; set; } = string.Empty;
}

public class SystemAuditLogEntryDto
{
    public string AuditId { get; set; } = string.Empty;
    public string ActorId { get; set; } = string.Empty;
    public string ActorRole { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;
}
