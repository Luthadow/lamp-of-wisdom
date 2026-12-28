namespace LampOfWisdom.Backend.Data;

public sealed class AssessmentPaperEntity
{
    public Guid PaperId { get; set; } = Guid.NewGuid();
    public Guid InstitutionId { get; set; }
    public string CreatedByUserId { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public Guid LearningMapId { get; set; }
    public string MapContentFingerprint { get; set; } = string.Empty;
    public string OutcomeIdsJson { get; set; } = "[]";
    public string CurriculumVersion { get; set; } = string.Empty;
    public int AcademicYear { get; set; }
    public string Title { get; set; } = string.Empty;
    public string QuestionsJson { get; set; } = "[]";
    public string MemorandumJson { get; set; } = "[]";
    public string Status { get; set; } = "DRAFT";
    public int TotalMarks { get; set; }
    public int DurationMinutes { get; set; }
    public string AssessmentType { get; set; } = "PRACTICE";
    public int? MemorandumMinimumScorePercentage { get; set; }
    public int MemorandumReleaseDelayMinutes { get; set; }
    public string? ModerationNotes { get; set; }
    public string? ApprovedByUserId { get; set; }
    public DateTime? ApprovedAtUtc { get; set; }
    public DateTime? PublishedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public sealed class AssessmentAttemptEntity
{
    public Guid AttemptId { get; set; } = Guid.NewGuid();
    public Guid PaperId { get; set; }
    public string LearnerId { get; set; } = string.Empty;
    public string AnswersJson { get; set; } = "{}";
    public string MarkingJson { get; set; } = "{}";
    public string AiMarkingProposalsJson { get; set; } = "{}";
    public int? Score { get; set; }
    public string Status { get; set; } = "IN_PROGRESS";
    public DateTime StartedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? SubmittedAtUtc { get; set; }
    public string? MarkedByUserId { get; set; }
    public DateTime? MarkedAtUtc { get; set; }
}
