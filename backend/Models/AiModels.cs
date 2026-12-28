using System.Text.Json.Serialization;

namespace LampOfWisdom.Backend.Models;

public class AiModelPricing
{
    public string Provider { get; set; } = "OpenAI";
    public string ModelId { get; set; } = "gpt-4o-mini";
    public decimal InputUsdPer1M { get; set; }
    public decimal OutputUsdPer1M { get; set; }
    public decimal ImageUsdPerRequest { get; set; }
    public decimal AudioUsdPerMinute { get; set; }
    public decimal InputPer1kTokensZAR { get; set; }
    public decimal OutputPer1kTokensZAR { get; set; }
    public decimal ImagePerRequestZAR { get; set; }
    public decimal AudioPerMinuteZAR { get; set; }
    public string PricingSource { get; set; } = "OpenAI Official Pricing";
    public DateTime EffectiveDateUtc { get; set; } = DateTime.UtcNow;
}

public class AiUsageRecordDto
{
    public string RequestId { get; set; } = string.Empty;
    public string? IdempotencyKey { get; set; }
    public string ServiceName { get; set; } = "AI_TUTOR";
    public string LearnerId { get; set; } = string.Empty;
    public string Provider { get; set; } = "OpenAI";
    public string ModelId { get; set; } = "gpt-4o-mini";
    public int InputTokens { get; set; }
    public int OutputTokens { get; set; }
    public decimal CalculatedCostZAR { get; set; } // NUMERIC(12,6) decimal precision
    public string Currency { get; set; } = "ZAR";
    public string PricingSource { get; set; } = "OpenAI Official Pricing";
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
    public bool Success { get; set; }
    public bool IsRetry { get; set; }
    public string ExecutionState { get; set; } = "SUCCEEDED"; // RESERVED, SUBMITTED, SUCCEEDED, FAILED_CONFIRMED, UNKNOWN_OUTCOME, RECONCILIATION_REQUIRED
}

public class AiBudgetReservationDto
{
    public string ReservationId { get; set; } = string.Empty;
    public string LearnerId { get; set; } = string.Empty;
    public string ModelId { get; set; } = string.Empty;
    public decimal EstimatedCostZAR { get; set; } // NUMERIC(12,6) decimal precision
    public string Tier { get; set; } = "plus";
    public string Status { get; set; } = "PENDING"; // PENDING, RECONCILED, RELEASED, EXPIRED
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class AiIdempotencyRecordDto
{
    public string LearnerId { get; set; } = string.Empty;
    public string IdempotencyKey { get; set; } = string.Empty;
    public string RequestPayloadHash { get; set; } = string.Empty;
    public string ResponseBodyJson { get; set; } = string.Empty;
    public string Status { get; set; } = "COMPLETED";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAtUtc { get; set; } = DateTime.UtcNow.AddDays(1);
}

public class AiReconciliationExceptionDto
{
    public string ExceptionId { get; set; } = string.Empty;
    public string RequestId { get; set; } = string.Empty;
    public string LearnerId { get; set; } = string.Empty;
    public string ModelId { get; set; } = string.Empty;
    public string ErrorMessage { get; set; } = string.Empty;
    public string Status { get; set; } = "RECONCILIATION_REQUIRED";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class AiBudgetPolicy
{
    public string Tier { get; set; } = "Plus";
    public decimal AllocatedBudgetZAR { get; set; }
    public decimal WarningThreshold70 { get; set; }
    public decimal WarningThreshold85 { get; set; }
    public decimal HardLimit100 { get; set; }
}

public class AiCompletionRequestDto
{
    public string Prompt { get; set; } = string.Empty;
    public string LearnerId { get; set; } = "learner_dev_01";
    public string? SubjectId { get; set; }
    public string? CanonicalSubjectId { get; set; }
    public int? AcademicYear { get; set; }
    [JsonIgnore]
    public LearnerOfficialSubjectDto? VerifiedSubjectContext { get; set; }
    public string ServiceName { get; set; } = "AI_TUTOR";
    public int MaxTokens { get; set; } = 150;
    public string? Model { get; set; }
    public string? IdempotencyKey { get; set; }
    public string TutorId { get; set; } = "ralph"; // "ralph" (Male) or "melisa" (Female)
    public string? SystemPromptOverride { get; set; }
    [JsonIgnore]
    public string? ResponseSchemaName { get; set; }
    [JsonIgnore]
    public System.Text.Json.JsonElement? ResponseJsonSchema { get; set; }
}

public class AiCompletionResponseDto
{
    public bool Success { get; set; }
    public string? GeneratedText { get; set; }
    public int InputTokens { get; set; }
    public int OutputTokens { get; set; }
    public int TotalTokens { get; set; }
    public string ModelUsed { get; set; } = string.Empty;
    public decimal CostZAR { get; set; } // C# decimal precision
    public string Currency { get; set; } = "ZAR";
    public string PricingSource { get; set; } = "OpenAI Official Pricing";
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
    public string RequestId { get; set; } = string.Empty;
    public string BudgetStatus { get; set; } = "NORMAL";
    public bool IsDuplicate { get; set; }
    public string? Error { get; set; }
}

public class ReservationResultDto
{
    public bool Allowed { get; set; }
    public string? ReservationId { get; set; }
    public decimal EstimatedCostZAR { get; set; }
    public string BudgetStatus { get; set; } = "NORMAL";
    public string Reason { get; set; } = string.Empty;
}

public class PhotoSolverRequestDto
{
    public string ImageDataBase64 { get; set; } = string.Empty;
    public string SubjectContext { get; set; } = "Mathematics";
    public string LearnerId { get; set; } = "learner_001";
    public string Mode { get; set; } = "GUIDED_LEARNING";
    public string? SubjectId { get; set; }
    public string? CanonicalSubjectId { get; set; }
    public int? AcademicYear { get; set; }
    [JsonIgnore]
    public LearnerOfficialSubjectDto? VerifiedSubjectContext { get; set; }
    public string? IdempotencyKey { get; set; }
}

public class PhotoSolverResponseDto
{
    public bool Success { get; set; }
    public string ScanId { get; set; } = string.Empty;
    public string LearnerId { get; set; } = string.Empty;
    public string ExtractedText { get; set; } = string.Empty;
    public List<string> SolutionSteps { get; set; } = new();
    public double? ConfidenceScore { get; set; }
    public decimal CostIncurredZAR { get; set; }
    public string? Error { get; set; }
}

public class AudioTranscriptionRequestDto
{
    public string AudioDataBase64 { get; set; } = string.Empty;
    public string Language { get; set; } = "English";
    public string LearnerId { get; set; } = "learner_001";
}

public class AudioTranscriptionResponseDto
{
    public bool Success { get; set; }
    public string TranscribedText { get; set; } = string.Empty;
    public decimal DurationSeconds { get; set; }
    public decimal CostZAR { get; set; }
    public string? Error { get; set; }
}

public class AudioSynthesisRequestDto
{
    public string Text { get; set; } = string.Empty;
    public string Voice { get; set; } = "onyx"; // onyx/echo for Ralph (Male), nova/shimmer for Melisa (Female)
    public string TutorId { get; set; } = "ralph";
    public string LearnerId { get; set; } = "learner_001";
}

public class AudioSynthesisResponseDto
{
    public bool Success { get; set; }
    public string AudioDataBase64 { get; set; } = string.Empty;
    public string Format { get; set; } = "mp3";
    public decimal CostZAR { get; set; }
    public string? Error { get; set; }
}
