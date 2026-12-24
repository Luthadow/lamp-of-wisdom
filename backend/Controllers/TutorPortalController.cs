using LampOfWisdom.Backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Authorize(Roles = PlatformRoleCodes.Tutor)]
[Route("api/v1/tutor")]
public class TutorPortalController : ControllerBase
{
    /// <summary>Tutor metrics are unavailable until backed by durable assignment and earnings data.</summary>
    [HttpGet("dashboard/{tutorId}")]
    [ProducesResponseType(typeof(TutorDashboardSummaryDto), StatusCodes.Status200OK)]
    public IActionResult GetTutorDashboard(string tutorId)
    {
        return NotAvailable("Tutor dashboard data is unavailable until durable tutor assignments and earnings are configured.");
    }

    /// <summary>
    /// Returns authorised learners assigned to the tutor.
    /// </summary>
    [HttpGet("learners/{tutorId}")]
    [ProducesResponseType(typeof(IEnumerable<TutorAssignedLearnerDto>), StatusCodes.Status200OK)]
    public IActionResult GetAssignedLearners(string tutorId)
    {
        return NotAvailable("Tutor learner assignments are unavailable until durable assignment data is configured.");
    }

    /// <summary>
    /// Legacy classroom route retained for existing clients; new clients must use the persisted classroom workflow.
    /// </summary>
    [HttpPost("classroom/start")]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public IActionResult StartLiveClassroom([FromBody] LiveClassroomStartRequestDto request)
    {
        return NotAvailable(
            "This legacy classroom endpoint is unavailable. Schedule a persisted session with POST /api/v1/classroom/sessions, then start it with POST /api/v1/classroom/sessions/{sessionId}/start.");
    }

    /// <summary>
    /// Executes AI Teaching Studio content generation.
    /// </summary>
    [HttpPost("ai/generate")]
    [ProducesResponseType(typeof(AiTeachingStudioResultDto), StatusCodes.Status200OK)]
    public IActionResult GenerateAiTeachingContent([FromBody] AiTeachingStudioRequestDto request)
    {
        return NotAvailable("Tutor AI generation is unavailable until it is connected to the metered AI service.");
    }

    /// <summary>
    /// Returns tutor wallet ledger entries and payout balances.
    /// </summary>
    [HttpGet("wallet/{tutorId}")]
    [ProducesResponseType(typeof(TutorWalletSummaryDto), StatusCodes.Status200OK)]
    public IActionResult GetTutorWallet(string tutorId)
    {
        return NotAvailable("Tutor wallet data is unavailable until a durable earnings ledger is configured.");
    }

    /// <summary>
    /// Submits Ozow instant payout withdrawal request.
    /// </summary>
    [HttpPost("wallet/payout")]
    [ProducesResponseType(typeof(PayoutResultDto), StatusCodes.Status200OK)]
    public IActionResult RequestPayout([FromBody] PayoutRequestDto request)
    {
        return NotAvailable("Tutor payouts are blocked until a durable ledger and verified payout-provider integration are configured.");
    }

    private ObjectResult NotAvailable(string message) =>
        StatusCode(StatusCodes.Status503ServiceUnavailable, new { message });
}

public class TutorDashboardSummaryDto
{
    public string TutorId { get; set; } = string.Empty;
    public string TutorName { get; set; } = string.Empty;
    public decimal Rating { get; set; }
    public int VerifiedReviewsCount { get; set; }
    public string Classification { get; set; } = string.Empty;
    public decimal HourlyRateZAR { get; set; }
    public decimal TotalConfirmedEarningsZAR { get; set; }
    public decimal AvailableWalletBalanceZAR { get; set; }
    public int AssignedLearnersCount { get; set; }
    public int CompletedClassesCount { get; set; }
    public List<TutorScheduleItemDto> TodaySchedule { get; set; } = new();
    public int UnreadNotificationsCount { get; set; }
}

public class TutorScheduleItemDto
{
    public string ClassId { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Grade { get; set; } = string.Empty;
    public string TimeWindow { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int EnrolledCount { get; set; }
}

public class TutorAssignedLearnerDto
{
    public string LearnerId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Grade { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public decimal MasteryScore { get; set; }
    public decimal AttendanceRate { get; set; }
    public string RecentAssessment { get; set; } = string.Empty;
}

public class LiveClassroomStartRequestDto
{
    public string TutorId { get; set; } = string.Empty;
    public string ClassId { get; set; } = string.Empty;
}

public class LiveClassroomStartResponseDto
{
    public bool Success { get; set; }
    public string RoomName { get; set; } = string.Empty;
    public string WsUrl { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

public class AiTeachingStudioRequestDto
{
    public string ToolType { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Grade { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
}

public class AiTeachingStudioResultDto
{
    public bool Success { get; set; }
    public string ToolType { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Grade { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string GeneratedAtUtc { get; set; } = string.Empty;
}

public class TutorWalletSummaryDto
{
    public string TutorId { get; set; } = string.Empty;
    public decimal PendingEarningsZAR { get; set; }
    public decimal ConfirmedEarningsZAR { get; set; }
    public decimal AvailableBalanceZAR { get; set; }
    public decimal ReservedEarningsZAR { get; set; }
    public string Classification { get; set; } = string.Empty;
    public decimal RatePerLearnerZAR { get; set; }
    public List<TutorLedgerItemDto> LedgerEntries { get; set; } = new();
}

public class TutorLedgerItemDto
{
    public string LedgerReference { get; set; } = string.Empty;
    public string SessionId { get; set; } = string.Empty;
    public string Classification { get; set; } = string.Empty;
    public decimal RateZAR { get; set; }
    public int EligibleLearners { get; set; }
    public decimal GrossZAR { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;
}

public class PayoutRequestDto
{
    public string TutorId { get; set; } = string.Empty;
    public decimal AmountZAR { get; set; }
}

public class PayoutResultDto
{
    public bool Success { get; set; }
    public string PayoutId { get; set; } = string.Empty;
    public decimal AmountZAR { get; set; }
    public string Status { get; set; } = string.Empty;
    public string DestinationMasked { get; set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;
}
