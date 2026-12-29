using System.ComponentModel.DataAnnotations;

namespace LampOfWisdom.Backend.Models;

/// <summary>Request to invite an officially enrolled learner to tutor in one subject context.</summary>
public sealed record CreateTutorLearnerInvitationRequest
{
    [Required, StringLength(450)]
    public required string LearnerId { get; init; }

    [Required, StringLength(180)]
    public required string SubjectId { get; init; }

    [Range(2000, 2100)]
    public required int AcademicYear { get; init; }
}

/// <summary>A pending or completed tutor invitation for an official subject enrolment.</summary>
public sealed record TutorLearnerInvitationResponse(
    Guid InvitationId,
    string TutorId,
    string LearnerId,
    string SubjectId,
    string SubjectName,
    string Curriculum,
    string CurriculumVersion,
    int Grade,
    int AcademicYear,
    string Status,
    Guid? AssignmentId,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset ExpiresAtUtc);

/// <summary>A persisted active or historical tutor–learner academic assignment.</summary>
public sealed record TutorLearnerAssignmentResponse(
    Guid AssignmentId,
    string TutorId,
    string LearnerId,
    string SubjectId,
    string Curriculum,
    int Grade,
    int AcademicYear,
    string Status,
    DateTimeOffset EffectiveAtUtc);

/// <summary>A tutor assignment joined to its learner and official subject display data.</summary>
public sealed record TutorLearnerRosterResponse(
    Guid AssignmentId,
    string LearnerId,
    string LearnerName,
    string SubjectId,
    string SubjectName,
    string Curriculum,
    int Grade,
    int AcademicYear,
    string Status,
    DateTimeOffset EffectiveAtUtc);

/// <summary>A curriculum subject the authenticated tutor is currently approved to teach.</summary>
public sealed record TutorClassroomSubjectResponse(
    string SubjectId,
    string SubjectName,
    string Curriculum,
    string CurriculumVersion,
    int Grade,
    int AcademicYear);

/// <summary>A persisted participant admission grant; this is not proof of attendance.</summary>
public sealed record ClassroomParticipantResponse(
    Guid ParticipantId,
    string UserId,
    string DisplayName,
    string Role,
    DateTimeOffset FirstAdmittedAtUtc,
    DateTimeOffset LastTokenIssuedAtUtc,
    DateTimeOffset? LastTokenExpiresAtUtc,
    int TokenIssuanceCount,
    DateTimeOffset? RevokedAtUtc,
    string? RevocationReason);

/// <summary>Server-event evidence for a participant; no browser or admission-only signal is included.</summary>
public sealed record ClassroomAttendanceParticipantResponse(
    Guid ParticipantId,
    string UserId,
    string DisplayName,
    string Role,
    long VerifiedConnectedSeconds,
    int VerifiedConnectedMinutes,
    int? RequiredTutorMinutes,
    bool? MeetsTutorAttendanceThreshold,
    DateTimeOffset? RevokedAtUtc);

/// <summary>Attendance derived only from authenticated LiveKit participant events.</summary>
public sealed record ClassroomAttendanceResponse(
    Guid SessionId,
    string SessionStatus,
    int DurationMinutes,
    IReadOnlyList<ClassroomAttendanceParticipantResponse> Participants);

/// <summary>Request to schedule a classroom for a curriculum-authorized subject.</summary>
public sealed record CreateClassroomSessionRequest
{
    [Required, StringLength(180, MinimumLength = 3)]
    public required string Title { get; init; }

    [Required, StringLength(180)]
    public required string SubjectId { get; init; }

    [Range(2000, 2100)]
    public required int AcademicYear { get; init; }

    public required DateTimeOffset StartsAtUtc { get; init; }

    [Range(15, 180)]
    public required int DurationMinutes { get; init; }

    [Range(1, 400)]
    public required int MaxLearners { get; init; }
}

/// <summary>A durable classroom session and its verified academic context.</summary>
public sealed record ClassroomSessionResponse(
    Guid SessionId,
    string TutorId,
    string SubjectId,
    string SubjectName,
    string Curriculum,
    string CurriculumVersion,
    int Grade,
    int AcademicYear,
    string Title,
    string Status,
    DateTimeOffset StartsAtUtc,
    int DurationMinutes,
    int MaxLearners,
    int AdmittedLearnerCount,
    DateTimeOffset? StartedAtUtc,
    DateTimeOffset? EndedAtUtc);

public sealed record SaveClassroomLessonPlanRequest
{
    [Required, StringLength(180, MinimumLength = 2)]
    public required string Topic { get; init; }

    [StringLength(180)]
    public string Subtopic { get; init; } = string.Empty;

    [Required, StringLength(80, MinimumLength = 2)]
    public required string TeachingLanguage { get; init; }

    [Required, MinLength(1), MaxLength(10)]
    public required IReadOnlyList<string> LearningObjectives { get; init; }

    [StringLength(4000)]
    public string PreparationInstructions { get; init; } = string.Empty;
}

public sealed record SubmitClassroomLessonQuestionRequest
{
    [Required]
    public required Guid QuestionId { get; init; }

    [Required, StringLength(2000, MinimumLength = 3)]
    public required string QuestionText { get; init; }
}

public sealed record ClassroomLessonQuestionResponse(
    Guid QuestionId,
    string LearnerId,
    string QuestionText,
    DateTimeOffset CreatedAtUtc);

public sealed record ClassroomLessonPlanResponse(
    string Topic,
    string Subtopic,
    string TeachingLanguage,
    IReadOnlyList<string> LearningObjectives,
    string PreparationInstructions,
    string Status,
    DateTimeOffset UpdatedAtUtc,
    DateTimeOffset? PublishedAtUtc);

public sealed record ClassroomLessonWorkspaceResponse(
    Guid SessionId,
    string Title,
    string SubjectId,
    string CanonicalSubjectId,
    string Curriculum,
    string CurriculumVersion,
    int Grade,
    int AcademicYear,
    string SessionStatus,
    DateTimeOffset StartsAtUtc,
    int DurationMinutes,
    ClassroomLessonPlanResponse? LessonPlan,
    IReadOnlyList<ClassroomLessonQuestionResponse> Questions);

/// <summary>A short-lived, server-authorized LiveKit connection grant.</summary>
public sealed record LiveKitAdmissionResponse(
    Guid SessionId,
    string RoomName,
    string WsUrl,
    string Token,
    string Role,
    DateTimeOffset ExpiresAtUtc,
    string ParticipantIdentity);

/// <summary>A request to change a tutor–learner assignment's status.</summary>
public sealed record UpdateTutorLearnerAssignmentRequest
{
    [Required]
    public required string Status { get; init; }

    [StringLength(500)]
    public string? Reason { get; init; }
}
