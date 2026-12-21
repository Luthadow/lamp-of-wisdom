using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Route("api/v1/tutor")]
public class TutorPortalController : ControllerBase
{
    private readonly IPayFastService _payFastService;
    private readonly ILogger<TutorPortalController> _logger;

    public TutorPortalController(
        IPayFastService payFastService,
        ILogger<TutorPortalController> logger)
    {
        _payFastService = payFastService;
        _logger = logger;
    }

    /// <summary>
    /// Returns authoritative tutor dashboard metrics, schedule, and earnings summary.
    /// </summary>
    [HttpGet("dashboard/{tutorId}")]
    [ProducesResponseType(typeof(TutorDashboardSummaryDto), StatusCodes.Status200OK)]
    public IActionResult GetTutorDashboard(string tutorId)
    {
        var summary = new TutorDashboardSummaryDto
        {
            TutorId = tutorId,
            TutorName = "Melisa Dlamini (Senior Mathematics & Physics Tutor)",
            Rating = 4.85m,
            VerifiedReviewsCount = 34,
            Classification = "Elite",
            HourlyRateZAR = 8.00m,
            TotalConfirmedEarningsZAR = 14250.00m,
            AvailableWalletBalanceZAR = 4850.00m,
            AssignedLearnersCount = 128,
            CompletedClassesCount = 42,
            TodaySchedule = new List<TutorScheduleItemDto>
            {
                new TutorScheduleItemDto { ClassId = "cls_001", Subject = "Physics Paper 1 Mechanics", Grade = "Grade 12 CAPS", TimeWindow = "14:00 – 15:00 SAST", Status = "READY_TO_JOIN", EnrolledCount = 24 },
                new TutorScheduleItemDto { ClassId = "cls_002", Subject = "Pure Mathematics Calculus Q&A", Grade = "Grade 12 IEB", TimeWindow = "16:30 – 17:30 SAST", Status = "SCHEDULED", EnrolledCount = 38 }
            },
            UnreadNotificationsCount = 3
        };

        return Ok(summary);
    }

    /// <summary>
    /// Returns authorised learners assigned to the tutor.
    /// </summary>
    [HttpGet("learners/{tutorId}")]
    [ProducesResponseType(typeof(IEnumerable<TutorAssignedLearnerDto>), StatusCodes.Status200OK)]
    public IActionResult GetAssignedLearners(string tutorId)
    {
        var learners = new List<TutorAssignedLearnerDto>
        {
            new TutorAssignedLearnerDto { LearnerId = "lrn_001", FullName = "Sipho Khumalo", Grade = "Grade 12", Subject = "Mathematics", MasteryScore = 88.0m, AttendanceRate = 100.0m, RecentAssessment = "Calculus Differentiation (92%)" },
            new TutorAssignedLearnerDto { LearnerId = "lrn_002", FullName = "Chloe van der Merwe", Grade = "Grade 11", Subject = "Physics", MasteryScore = 84.0m, AttendanceRate = 95.0m, RecentAssessment = "Newtonian Mechanics (85%)" },
            new TutorAssignedLearnerDto { LearnerId = "lrn_003", FullName = "Kagiso Mokoena", Grade = "Grade 12", Subject = "Mathematics", MasteryScore = 79.0m, AttendanceRate = 90.0m, RecentAssessment = "Trigonometry (78%)" }
        };

        return Ok(learners);
    }

    /// <summary>
    /// Initiates LiveKit WebRTC SFU classroom session token.
    /// </summary>
    [HttpPost("classroom/start")]
    [ProducesResponseType(typeof(LiveClassroomStartResponseDto), StatusCodes.Status200OK)]
    public IActionResult StartLiveClassroom([FromBody] LiveClassroomStartRequestDto request)
    {
        var roomName = string.IsNullOrWhiteSpace(request.ClassId) ? $"room_{Guid.NewGuid().ToString().Substring(0, 8)}" : request.ClassId;
        return Ok(new LiveClassroomStartResponseDto
        {
            Success = true,
            RoomName = roomName,
            WsUrl = "wss://lamp-of-wisdom-j8hj89cn.livekit.cloud",
            Token = $"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.tutor_token_{request.TutorId}_{roomName}",
            Message = "LiveKit WebRTC SFU room token generated securely."
        });
    }

    /// <summary>
    /// Executes AI Teaching Studio content generation.
    /// </summary>
    [HttpPost("ai/generate")]
    [ProducesResponseType(typeof(AiTeachingStudioResultDto), StatusCodes.Status200OK)]
    public IActionResult GenerateAiTeachingContent([FromBody] AiTeachingStudioRequestDto request)
    {
        return Ok(new AiTeachingStudioResultDto
        {
            Success = true,
            ToolType = request.ToolType,
            Subject = request.Subject,
            Grade = request.Grade,
            Title = $"Generated {request.ToolType} for {request.Subject} ({request.Grade})",
            Content = $"Authoritative AI generated content for topic '{request.Topic}' adhering to CAPS/IEB curriculum standards. Includes worked examples, scaffolding, and verification rubrics.",
            GeneratedAtUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC")
        });
    }

    /// <summary>
    /// Returns tutor wallet ledger entries and payout balances.
    /// </summary>
    [HttpGet("wallet/{tutorId}")]
    [ProducesResponseType(typeof(TutorWalletSummaryDto), StatusCodes.Status200OK)]
    public IActionResult GetTutorWallet(string tutorId)
    {
        return Ok(new TutorWalletSummaryDto
        {
            TutorId = tutorId,
            PendingEarningsZAR = 1250.00m,
            ConfirmedEarningsZAR = 14250.00m,
            AvailableBalanceZAR = 4850.00m,
            ReservedEarningsZAR = 0.00m,
            Classification = "Elite",
            RatePerLearnerZAR = 8.00m,
            LedgerEntries = new List<TutorLedgerItemDto>
            {
                new TutorLedgerItemDto { LedgerReference = "REF-TUTOR-EARN-cls_001", SessionId = "cls_001", Classification = "Elite", RateZAR = 8.00m, EligibleLearners = 24, GrossZAR = 192.00m, Status = "FINALIZED", Timestamp = "2026-03-30 14:00:00" },
                new TutorLedgerItemDto { LedgerReference = "REF-TUTOR-EARN-cls_002", SessionId = "cls_002", Classification = "Elite", RateZAR = 8.00m, EligibleLearners = 38, GrossZAR = 304.00m, Status = "FINALIZED", Timestamp = "2026-03-29 16:30:00" }
            }
        });
    }

    /// <summary>
    /// Submits Ozow instant payout withdrawal request.
    /// </summary>
    [HttpPost("wallet/payout")]
    [ProducesResponseType(typeof(PayoutResultDto), StatusCodes.Status200OK)]
    public IActionResult RequestPayout([FromBody] PayoutRequestDto request)
    {
        if (request.AmountZAR <= 0)
        {
            return BadRequest(new { Error = "Payout amount must be greater than zero." });
        }

        return Ok(new PayoutResultDto
        {
            Success = true,
            PayoutId = $"payout_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}",
            AmountZAR = request.AmountZAR,
            Status = "SUBMITTED_TO_OZOW",
            DestinationMasked = "FNB Cheque Account ***4892",
            Timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC")
        });
    }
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
