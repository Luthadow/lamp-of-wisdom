using LampOfWisdom.Backend.Extensions;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LampOfWisdom.Backend.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/classroom")]
public sealed class ClassroomController : ControllerBase
{
    private readonly IClassroomWorkflowService _classrooms;
    private readonly ILiveKitService _liveKitService;

    public ClassroomController(
        IClassroomWorkflowService classrooms,
        ILiveKitService liveKitService)
    {
        _classrooms = classrooms;
        _liveKitService = liveKitService;
    }

    /// <summary>Returns a redacted summary of the configured LiveKit service.</summary>
    [HttpGet("livekit/config")]
    [ProducesResponseType(typeof(LiveKitRedactedSummary), StatusCodes.Status200OK)]
    public IActionResult GetLiveKitConfig() => Ok(_liveKitService.GetRedactedSummary());

    /// <summary>Returns pending and historical invitations created by the authenticated tutor.</summary>
    [HttpGet("invitations/mine")]
    [Authorize(Roles = PlatformRoleCodes.Tutor)]
    [ProducesResponseType(typeof(IReadOnlyList<TutorLearnerInvitationResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetTutorInvitations(CancellationToken cancellationToken) =>
        ExecuteAsync(
            () => _classrooms.GetTutorInvitationsAsync(
                User.GetAuthenticatedUserId()!,
                cancellationToken),
            Ok);

    /// <summary>Creates a tutor–learner invitation after validating both official records.</summary>
    [HttpPost("invitations")]
    [Authorize(Roles = PlatformRoleCodes.Tutor)]
    [ProducesResponseType(typeof(TutorLearnerInvitationResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> CreateInvitation(
        [FromBody] CreateTutorLearnerInvitationRequest request,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            () => _classrooms.CreateInvitationAsync(
                User.GetAuthenticatedUserId()!,
                request,
                cancellationToken),
            response => CreatedAtAction(
                nameof(GetInvitation),
                new { invitationId = response.InvitationId },
                response));

    /// <summary>Returns a learner's unexpired pending invitations.</summary>
    [HttpGet("invitations/pending")]
    [Authorize(Roles = PlatformRoleCodes.Learner)]
    [ProducesResponseType(typeof(IReadOnlyList<TutorLearnerInvitationResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetPendingInvitations(CancellationToken cancellationToken) =>
        ExecuteAsync(
            () => _classrooms.GetPendingInvitationsAsync(
                User.GetAuthenticatedUserId()!,
                cancellationToken),
            Ok);

    /// <summary>Returns an invitation only to its tutor, recipient, or a platform owner.</summary>
    [HttpGet("invitations/{invitationId:guid}")]
    [ProducesResponseType(typeof(TutorLearnerInvitationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetInvitation(Guid invitationId, CancellationToken cancellationToken) =>
        ExecuteAsync(
            () => _classrooms.GetInvitationForUserAsync(
                User.GetAuthenticatedUserId()!,
                User.IsInRole(PlatformRoleCodes.PlatformOwner),
                invitationId,
                cancellationToken),
            Ok);

    /// <summary>Accepts a pending invitation and creates the active academic assignment.</summary>
    [HttpPost("invitations/{invitationId:guid}/accept")]
    [Authorize(Roles = PlatformRoleCodes.Learner)]
    [ProducesResponseType(typeof(TutorLearnerInvitationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public Task<IActionResult> AcceptInvitation(Guid invitationId, CancellationToken cancellationToken) =>
        ExecuteAsync(
            () => _classrooms.RespondToInvitationAsync(
                User.GetAuthenticatedUserId()!,
                invitationId,
                accept: true,
                cancellationToken),
            Ok);

    /// <summary>Declines a pending tutor invitation.</summary>
    [HttpPost("invitations/{invitationId:guid}/decline")]
    [Authorize(Roles = PlatformRoleCodes.Learner)]
    [ProducesResponseType(typeof(TutorLearnerInvitationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> DeclineInvitation(Guid invitationId, CancellationToken cancellationToken) =>
        ExecuteAsync(
            () => _classrooms.RespondToInvitationAsync(
                User.GetAuthenticatedUserId()!,
                invitationId,
                accept: false,
                cancellationToken),
            Ok);

    /// <summary>Revokes an invitation that has not yet been accepted.</summary>
    [HttpDelete("invitations/{invitationId:guid}")]
    [Authorize(Roles = PlatformRoleCodes.Tutor)]
    [ProducesResponseType(typeof(TutorLearnerInvitationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> RevokeInvitation(Guid invitationId, CancellationToken cancellationToken) =>
        ExecuteAsync(
            () => _classrooms.RevokeInvitationAsync(
                User.GetAuthenticatedUserId()!,
                invitationId,
                cancellationToken),
            Ok);

    /// <summary>Returns the authenticated tutor's persisted assignments and learner display names.</summary>
    [HttpGet("assignments/mine")]
    [Authorize(Roles = PlatformRoleCodes.Tutor)]
    [ProducesResponseType(typeof(IReadOnlyList<TutorLearnerRosterResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetTutorAssignments(CancellationToken cancellationToken) =>
        ExecuteAsync(
            () => _classrooms.GetTutorAssignmentsAsync(
                User.GetAuthenticatedUserId()!,
                cancellationToken),
            Ok);

    /// <summary>Changes an assignment's lifecycle state, subject to actor and transition policy.</summary>
    [HttpPut("assignments/{assignmentId:guid}/status")]
    [ProducesResponseType(typeof(TutorLearnerAssignmentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> ChangeAssignmentStatus(
        Guid assignmentId,
        [FromBody] UpdateTutorLearnerAssignmentRequest request,
        CancellationToken cancellationToken)
    {
        if (!User.IsInRole(PlatformRoleCodes.Tutor) && !User.IsInRole(PlatformRoleCodes.PlatformOwner))
        {
            return Task.FromResult<IActionResult>(Forbid());
        }

        return ExecuteAsync(
            () => _classrooms.ChangeAssignmentStatusAsync(
                User.GetAuthenticatedUserId()!,
                User.IsInRole(PlatformRoleCodes.PlatformOwner),
                assignmentId,
                request,
                cancellationToken),
            Ok);
    }

    /// <summary>Returns curriculum subjects the authenticated tutor is approved to teach.</summary>
    [HttpGet("tutor/eligible-subjects")]
    [Authorize(Roles = PlatformRoleCodes.Tutor)]
    [ProducesResponseType(typeof(IReadOnlyList<TutorClassroomSubjectResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public Task<IActionResult> GetTutorEligibleSubjects(
        [FromQuery] int academicYear,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            () => _classrooms.GetTutorEligibleSubjectsAsync(
                User.GetAuthenticatedUserId()!,
                academicYear,
                cancellationToken),
            Ok);

    /// <summary>Schedules a classroom within a curriculum context the tutor is authorized to teach.</summary>
    [HttpPost("sessions")]
    [Authorize(Roles = PlatformRoleCodes.Tutor)]
    [ProducesResponseType(typeof(ClassroomSessionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> CreateSession(
        [FromBody] CreateClassroomSessionRequest request,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            () => _classrooms.CreateSessionAsync(
                User.GetAuthenticatedUserId()!,
                request,
                cancellationToken),
            response => CreatedAtAction(nameof(GetSession), new { sessionId = response.SessionId }, response));

    /// <summary>Returns scheduled or live sessions to platform owners.</summary>
    [HttpGet("sessions")]
    [Authorize(Policy = "PlatformOwner")]
    [ProducesResponseType(typeof(IReadOnlyList<ClassroomSessionResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetActiveSessions(CancellationToken cancellationToken) =>
        ExecuteAsync(() => _classrooms.GetActiveSessionsAsync(cancellationToken), Ok);

    /// <summary>Returns the authenticated tutor's persisted classroom history and current sessions.</summary>
    [HttpGet("sessions/mine")]
    [Authorize(Roles = PlatformRoleCodes.Tutor)]
    [ProducesResponseType(typeof(IReadOnlyList<ClassroomSessionResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetTutorSessions(CancellationToken cancellationToken) =>
        ExecuteAsync(
            () => _classrooms.GetTutorSessionsAsync(
                User.GetAuthenticatedUserId()!,
                cancellationToken),
            Ok);

    /// <summary>Returns scheduled or live sessions matching the learner's current assignments and enrolments.</summary>
    [HttpGet("sessions/eligible")]
    [Authorize(Roles = PlatformRoleCodes.Learner)]
    [ProducesResponseType(typeof(IReadOnlyList<ClassroomSessionResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetEligibleLearnerSessions(CancellationToken cancellationToken) =>
        ExecuteAsync(
            () => _classrooms.GetEligibleLearnerSessionsAsync(
                User.GetAuthenticatedUserId()!,
                cancellationToken),
            Ok);

    /// <summary>Returns a classroom only to its tutor, an assigned learner, or a platform owner.</summary>
    [HttpGet("sessions/{sessionId:guid}")]
    [ProducesResponseType(typeof(ClassroomSessionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetSession(Guid sessionId, CancellationToken cancellationToken) =>
        ExecuteAsync(
            () => _classrooms.GetSessionAsync(
                User.GetAuthenticatedUserId()!,
                User.IsInRole(PlatformRoleCodes.PlatformOwner),
                sessionId,
                cancellationToken),
            Ok);

    /// <summary>Returns persisted admission grants for the authenticated tutor's classroom, not attendance proof.</summary>
    [HttpGet("sessions/{sessionId:guid}/participants")]
    [Authorize(Roles = PlatformRoleCodes.Tutor)]
    [ProducesResponseType(typeof(IReadOnlyList<ClassroomParticipantResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetSessionParticipants(Guid sessionId, CancellationToken cancellationToken) =>
        ExecuteAsync(
            () => _classrooms.GetSessionParticipantsAsync(
                User.GetAuthenticatedUserId()!,
                sessionId,
                cancellationToken),
            Ok);

    /// <summary>Returns attendance derived from authenticated LiveKit join/leave events, never token issuance or browser activity.</summary>
    [HttpGet("sessions/{sessionId:guid}/attendance")]
    [Authorize(Roles = PlatformRoleCodes.Tutor)]
    [ProducesResponseType(typeof(ClassroomAttendanceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetSessionAttendance(Guid sessionId, CancellationToken cancellationToken) =>
        ExecuteAsync(
            () => _classrooms.GetSessionAttendanceAsync(
                User.GetAuthenticatedUserId()!,
                sessionId,
                cancellationToken),
            Ok);

    /// <summary>Revokes a learner's classroom admission and asks LiveKit to disconnect and invalidate existing tokens.</summary>
    [HttpPost("sessions/{sessionId:guid}/participants/{learnerId}/revoke")]
    [Authorize(Roles = PlatformRoleCodes.Tutor)]
    [ProducesResponseType(typeof(ClassroomParticipantResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public Task<IActionResult> RevokeParticipant(
        Guid sessionId,
        string learnerId,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            () => _classrooms.RevokeParticipantAsync(
                User.GetAuthenticatedUserId()!,
                sessionId,
                learnerId,
                cancellationToken),
            Ok);

    /// <summary>Transitions a scheduled classroom to live.</summary>
    [HttpPost("sessions/{sessionId:guid}/start")]
    [Authorize(Roles = PlatformRoleCodes.Tutor)]
    [ProducesResponseType(typeof(ClassroomSessionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> StartSession(Guid sessionId, CancellationToken cancellationToken) =>
        ExecuteAsync(
            () => _classrooms.StartSessionAsync(
                User.GetAuthenticatedUserId()!,
                sessionId,
                cancellationToken),
            Ok);

    /// <summary>Ends a live classroom without recording attendance or issuing compensation.</summary>
    [HttpPost("sessions/{sessionId:guid}/end")]
    [Authorize(Roles = PlatformRoleCodes.Tutor)]
    [ProducesResponseType(typeof(ClassroomSessionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> EndSession(Guid sessionId, CancellationToken cancellationToken) =>
        ExecuteAsync(
            () => _classrooms.EndSessionAsync(
                User.GetAuthenticatedUserId()!,
                sessionId,
                cancellationToken),
            Ok);

    /// <summary>Cancels a scheduled classroom.</summary>
    [HttpPost("sessions/{sessionId:guid}/cancel")]
    [Authorize(Roles = PlatformRoleCodes.Tutor)]
    [ProducesResponseType(typeof(ClassroomSessionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> CancelSession(Guid sessionId, CancellationToken cancellationToken) =>
        ExecuteAsync(
            () => _classrooms.CancelSessionAsync(
                User.GetAuthenticatedUserId()!,
                sessionId,
                cancellationToken),
            Ok);

    /// <summary>Issues a short-lived LiveKit token after revalidating classroom authorization.</summary>
    [HttpPost("sessions/{sessionId:guid}/admission")]
    [ProducesResponseType(typeof(LiveKitAdmissionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public Task<IActionResult> AdmitParticipant(Guid sessionId, CancellationToken cancellationToken) =>
        ExecuteAsync(
            () => _classrooms.AdmitParticipantAsync(
                User.GetAuthenticatedUserId()!,
                sessionId,
                cancellationToken),
            Ok);

    private async Task<IActionResult> ExecuteAsync<T>(
        Func<Task<T>> operation,
        Func<T, IActionResult> onSuccess)
    {
        try
        {
            return onSuccess(await operation());
        }
        catch (ClassroomWorkflowException exception)
        {
            return Problem(
                statusCode: exception.StatusCode,
                title: exception.Title,
                detail: exception.Message);
        }
    }
}
