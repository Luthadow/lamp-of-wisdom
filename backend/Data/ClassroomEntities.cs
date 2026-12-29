namespace LampOfWisdom.Backend.Data;

public static class TutorLearnerInvitationStatuses
{
    public const string Pending = "PENDING";
    public const string Accepted = "ACCEPTED";
    public const string Declined = "DECLINED";
    public const string Expired = "EXPIRED";
    public const string Revoked = "REVOKED";
}

public static class TutorLearnerAssignmentStatuses
{
    public const string Active = "ACTIVE";
    public const string Suspended = "SUSPENDED";
    public const string Completed = "COMPLETED";
    public const string Revoked = "REVOKED";
}

public static class ClassroomSessionStatuses
{
    public const string Scheduled = "SCHEDULED";
    public const string Live = "LIVE";
    public const string Ended = "ENDED";
    public const string Cancelled = "CANCELLED";
}

public static class ClassroomRoomProvisioningStatuses
{
    public const string Pending = "PENDING";
    public const string Ready = "READY";
    public const string CleanupPending = "CLEANUP_PENDING";
    public const string Closed = "CLOSED";
}

public sealed class TutorLearnerInvitationEntity
{
    public Guid InvitationId { get; set; } = Guid.NewGuid();
    public string TutorId { get; set; } = string.Empty;
    public string LearnerId { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public string Curriculum { get; set; } = string.Empty;
    public string CurriculumVersion { get; set; } = string.Empty;
    public int Grade { get; set; }
    public int AcademicYear { get; set; }
    public string Status { get; set; } = TutorLearnerInvitationStatuses.Pending;
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset ExpiresAtUtc { get; set; }
    public DateTimeOffset? RespondedAtUtc { get; set; }
    public int Revision { get; set; } = 1;
}

public sealed class TutorLearnerAssignmentEntity
{
    public Guid AssignmentId { get; set; } = Guid.NewGuid();
    public Guid InvitationId { get; set; }
    public string TutorId { get; set; } = string.Empty;
    public string LearnerId { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public string Curriculum { get; set; } = string.Empty;
    public string CurriculumVersion { get; set; } = string.Empty;
    public int Grade { get; set; }
    public int AcademicYear { get; set; }
    public string Status { get; set; } = TutorLearnerAssignmentStatuses.Active;
    public DateTimeOffset EffectiveAtUtc { get; set; }
    public DateTimeOffset? ExpiresAtUtc { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
    public int Revision { get; set; } = 1;
}

public sealed class ClassroomSessionEntity
{
    public Guid SessionId { get; set; } = Guid.NewGuid();
    public string TutorId { get; set; } = string.Empty;
    public string SubjectId { get; set; } = string.Empty;
    public string Curriculum { get; set; } = string.Empty;
    public string CurriculumVersion { get; set; } = string.Empty;
    public int Grade { get; set; }
    public int AcademicYear { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = ClassroomSessionStatuses.Scheduled;
    public string RoomName { get; set; } = string.Empty;
    public DateTimeOffset StartsAtUtc { get; set; }
    public int DurationMinutes { get; set; }
    public int MaxLearners { get; set; }
    public int AdmittedLearnerCount { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset? StartedAtUtc { get; set; }
    public DateTimeOffset? EndedAtUtc { get; set; }
    public DateTimeOffset? TutorDisconnectedAtUtc { get; set; }
    public int Revision { get; set; } = 1;
}

public static class ClassroomLessonPlanStatuses
{
    public const string Draft = "DRAFT";
    public const string Published = "PUBLISHED";
}

public sealed class ClassroomLessonPlanEntity
{
    public Guid SessionId { get; set; }
    public string Topic { get; set; } = string.Empty;
    public string Subtopic { get; set; } = string.Empty;
    public string TeachingLanguage { get; set; } = string.Empty;
    public string LearningObjectivesJson { get; set; } = "[]";
    public string PreparationInstructions { get; set; } = string.Empty;
    public string Status { get; set; } = ClassroomLessonPlanStatuses.Draft;
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
    public DateTimeOffset? PublishedAtUtc { get; set; }
    public int Revision { get; set; } = 1;
}

public sealed class ClassroomLessonQuestionEntity
{
    public Guid QuestionId { get; set; } = Guid.NewGuid();
    public Guid SessionId { get; set; }
    public string LearnerId { get; set; } = string.Empty;
    public string QuestionText { get; set; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; set; }
}

public sealed class ClassroomRoomProvisioningEntity
{
    public Guid SessionId { get; set; }
    public string RoomName { get; set; } = string.Empty;
    public int MaxParticipants { get; set; }
    public int EmptyTimeoutSeconds { get; set; }
    public string Status { get; set; } = ClassroomRoomProvisioningStatuses.Pending;
    public int AttemptCount { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
    public DateTimeOffset NextAttemptAtUtc { get; set; }
    public DateTimeOffset? LastAttemptAtUtc { get; set; }
    public DateTimeOffset? ProvisionedAtUtc { get; set; }
    public string? RoomSid { get; set; }
    public string? LastError { get; set; }
}

public sealed class ClassroomParticipantEntity
{
    public Guid ParticipantId { get; set; } = Guid.NewGuid();
    public Guid SessionId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTimeOffset FirstAdmittedAtUtc { get; set; }
    public DateTimeOffset LastTokenIssuedAtUtc { get; set; }
    public DateTimeOffset? LastTokenExpiresAtUtc { get; set; }
    public int TokenIssuanceCount { get; set; } = 1;
    public DateTimeOffset? RevokedAtUtc { get; set; }
    public string? RevocationReason { get; set; }
}

public sealed class LiveKitWebhookEventEntity
{
    public string EventId { get; set; } = string.Empty;
    public Guid SessionId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string RoomName { get; set; } = string.Empty;
    public string? RoomSid { get; set; }
    public string? ParticipantIdentity { get; set; }
    public string? ParticipantSid { get; set; }
    public string? ParticipantRole { get; set; }
    public DateTimeOffset EventCreatedAtUtc { get; set; }
    public DateTimeOffset ReceivedAtUtc { get; set; }
    public string PayloadSha256 { get; set; } = string.Empty;
    public bool CountsTowardAttendance { get; set; }
    public string? IgnoredReason { get; set; }
}
