namespace LampOfWisdom.Backend.Models;

public sealed class PaperGenerationRequestDto
{
    public Guid InstitutionId { get; set; }
    public string SubjectId { get; set; } = string.Empty;
    public Guid LearningMapId { get; set; }
    public List<Guid> OutcomeIds { get; set; } = [];
    public int AcademicYear { get; set; }
    public string Title { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public int TotalMarks { get; set; }
    public string Difficulty { get; set; } = "standard";
    public string AssessmentType { get; set; } = "PRACTICE";
    public int? MemorandumMinimumScorePercentage { get; set; }
    public int MemorandumReleaseDelayMinutes { get; set; }
}

public sealed class PaperModerationRequestDto
{
    public Guid PaperId { get; set; }
    public string Notes { get; set; } = string.Empty;
}

public sealed class SubmitAssessmentAttemptRequestDto
{
    public Dictionary<string, string> Answers { get; set; } = new(StringComparer.Ordinal);
}

public sealed class ReviewAssessmentAttemptRequestDto
{
    public List<AssessmentQuestionReviewDto> Questions { get; set; } = [];
}

public sealed class AssessmentQuestionReviewDto
{
    public string QuestionId { get; set; } = string.Empty;
    public List<AssessmentCriterionScoreDto> Criteria { get; set; } = [];
    public string Feedback { get; set; } = string.Empty;
}

public sealed record AssessmentAiMarkingProposalDto(
    string QuestionId,
    string Provider,
    string Model,
    DateTime GeneratedAtUtc,
    decimal Confidence,
    string Rationale,
    int ProposedMarks,
    IReadOnlyList<AssessmentCriterionScoreResultDto> Criteria);

public sealed class AssessmentCriterionScoreDto
{
    public string CriterionId { get; set; } = string.Empty;
    public int MarksAwarded { get; set; }
    public string Feedback { get; set; } = string.Empty;
}

public sealed record AssessmentRubricCriterionDto(
    string CriterionId,
    string Description,
    int Marks);

public sealed record AssessmentCriterionScoreResultDto(
    string CriterionId,
    int MarksAwarded,
    string Feedback);

public sealed record AssessmentQuestionDto(
    string QuestionId,
    Guid OutcomeId,
    string QuestionType,
    string Prompt,
    IReadOnlyList<string> Options,
    int Marks,
    string Stimulus = "",
    IReadOnlyList<AssessmentRubricCriterionDto>? Rubric = null);

public sealed record AssessmentQuestionMarkDto(
    string QuestionId,
    string ExpectedAnswer,
    string Explanation,
    int Marks,
    IReadOnlyList<AssessmentRubricCriterionDto>? Rubric = null);

public sealed record AssessmentQuestionMarkingResultDto(
    string QuestionId,
    string LearnerAnswer,
    bool? IsCorrect = null,
    int MarksAwarded = 0,
    int MarksAvailable = 0,
    string MarkingStatus = "AUTO_MARKED",
    string Feedback = "",
    IReadOnlyList<AssessmentCriterionScoreResultDto>? RubricScores = null);

public sealed record AssessmentPaperDto(
    Guid PaperId,
    Guid InstitutionId,
    string SubjectId,
    Guid LearningMapId,
    string CurriculumVersion,
    int AcademicYear,
    string Title,
    string CreatedByUserId,
    string Status,
    int TotalMarks,
    int DurationMinutes,
    string AssessmentType,
    IReadOnlyList<AssessmentQuestionDto> Questions,
    DateTime CreatedAtUtc,
    DateTime? PublishedAtUtc);

public sealed record AssessmentAttemptDto(
    Guid AttemptId,
    Guid PaperId,
    string Status,
    int? Score,
    int TotalMarks,
    DateTime StartedAtUtc,
    DateTime? SubmittedAtUtc);

public sealed record AssessmentAttemptDetailsDto(
    AssessmentAttemptDto Attempt,
    IReadOnlyDictionary<string, string> Answers,
    IReadOnlyList<AssessmentQuestionMarkingResultDto> Marking);

public sealed record AssessmentAttemptReviewDto(
    string LearnerId,
    AssessmentAttemptDetailsDto Details,
    IReadOnlyList<AssessmentAiMarkingProposalDto>? AiProposals = null);

public sealed record AssessmentAttemptResultDto(
    AssessmentAttemptDto Attempt,
    IReadOnlyList<AssessmentQuestionMarkingResultDto> Marking,
    bool MemorandumUnlocked);

public sealed record AssessmentDocumentDto(
    string FileName,
    string ContentType,
    byte[] Content,
    string Sha256);

public sealed record AssessmentMemorandumDto(
    Guid PaperId,
    string Title,
    int TotalMarks,
    IReadOnlyList<AssessmentQuestionMarkDto> Questions);

public sealed record AssessmentInstitutionOptionDto(Guid InstitutionId, string Name);

public sealed record AssessmentOutcomeOptionDto(Guid OutcomeId, string OutcomeCode, string Description);

public sealed record AssessmentMapOptionDto(
    Guid LearningMapId,
    string SubjectId,
    string SubjectName,
    int Grade,
    string CurriculumVersion,
    string Title,
    string SourceDocument,
    IReadOnlyList<AssessmentOutcomeOptionDto> Outcomes);

public sealed class GeneratedAssessmentPayload
{
    public List<GeneratedAssessmentQuestion> Questions { get; set; } = [];
}

public sealed class GeneratedAssessmentQuestion
{
    public string QuestionId { get; set; } = string.Empty;
    public Guid OutcomeId { get; set; }
    public string QuestionType { get; set; } = string.Empty;
    public string Prompt { get; set; } = string.Empty;
    public string Stimulus { get; set; } = string.Empty;
    public List<string> Options { get; set; } = [];
    public string CorrectAnswer { get; set; } = string.Empty;
    public string Explanation { get; set; } = string.Empty;
    public int Marks { get; set; }
    public List<AssessmentRubricCriterionDto> Rubric { get; set; } = [];
}

public sealed class GeneratedAssessmentMarkingPayload
{
    public decimal Confidence { get; set; }
    public string Rationale { get; set; } = string.Empty;
    public List<GeneratedAssessmentCriterionMark> Criteria { get; set; } = [];
}

public sealed class GeneratedAssessmentCriterionMark
{
    public string CriterionId { get; set; } = string.Empty;
    public int MarksAwarded { get; set; }
    public string Feedback { get; set; } = string.Empty;
}
