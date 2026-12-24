using System.Text.Json;
using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Extensions;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;

namespace LampOfWisdom.Backend.Services;

public interface IClassroomWorkflowService
{
    Task<TutorLearnerInvitationResponse> CreateInvitationAsync(
        string tutorId,
        CreateTutorLearnerInvitationRequest request,
        CancellationToken cancellationToken);
    Task<IReadOnlyList<TutorLearnerInvitationResponse>> GetPendingInvitationsAsync(
        string learnerId,
        CancellationToken cancellationToken);
    Task<TutorLearnerInvitationResponse> GetInvitationForUserAsync(
        string userId,
        bool isPlatformOwner,
        Guid invitationId,
        CancellationToken cancellationToken);
    Task<TutorLearnerInvitationResponse> RespondToInvitationAsync(
        string learnerId,
        Guid invitationId,
        bool accept,
        CancellationToken cancellationToken);
    Task<TutorLearnerInvitationResponse> RevokeInvitationAsync(
        string tutorId,
        Guid invitationId,
        CancellationToken cancellationToken);
    Task<IReadOnlyList<TutorLearnerInvitationResponse>> GetTutorInvitationsAsync(
        string tutorId,
        CancellationToken cancellationToken);
    Task<IReadOnlyList<TutorLearnerRosterResponse>> GetTutorAssignmentsAsync(
        string tutorId,
        CancellationToken cancellationToken);
    Task<IReadOnlyList<TutorClassroomSubjectResponse>> GetTutorEligibleSubjectsAsync(
        string tutorId,
        int academicYear,
        CancellationToken cancellationToken);
    Task<TutorLearnerAssignmentResponse> ChangeAssignmentStatusAsync(
        string actorId,
        bool isPlatformOwner,
        Guid assignmentId,
        UpdateTutorLearnerAssignmentRequest request,
        CancellationToken cancellationToken);
    Task<ClassroomSessionResponse> CreateSessionAsync(
        string tutorId,
        CreateClassroomSessionRequest request,
        CancellationToken cancellationToken);
    Task<ClassroomSessionResponse> GetSessionAsync(
        string userId,
        bool isPlatformOwner,
        Guid sessionId,
        CancellationToken cancellationToken);
    Task<IReadOnlyList<ClassroomSessionResponse>> GetTutorSessionsAsync(
        string tutorId,
        CancellationToken cancellationToken);
    Task<IReadOnlyList<ClassroomSessionResponse>> GetEligibleLearnerSessionsAsync(
        string learnerId,
        CancellationToken cancellationToken);
    Task<IReadOnlyList<ClassroomParticipantResponse>> GetSessionParticipantsAsync(
        string tutorId,
        Guid sessionId,
        CancellationToken cancellationToken);
    Task<ClassroomAttendanceResponse> GetSessionAttendanceAsync(
        string tutorId,
        Guid sessionId,
        CancellationToken cancellationToken);
    Task<ClassroomParticipantResponse> RevokeParticipantAsync(
        string tutorId,
        Guid sessionId,
        string learnerId,
        CancellationToken cancellationToken);
    Task<IReadOnlyList<ClassroomSessionResponse>> GetActiveSessionsAsync(CancellationToken cancellationToken);
    Task<ClassroomSessionResponse> StartSessionAsync(
        string tutorId,
        Guid sessionId,
        CancellationToken cancellationToken);
    Task<ClassroomSessionResponse> EndSessionAsync(
        string tutorId,
        Guid sessionId,
        CancellationToken cancellationToken);
    Task<ClassroomSessionResponse> CancelSessionAsync(
        string tutorId,
        Guid sessionId,
        CancellationToken cancellationToken);
    Task ReconcileLiveKitAsync(CancellationToken cancellationToken);
    Task<LiveKitAdmissionResponse> AdmitParticipantAsync(
        string userId,
        Guid sessionId,
        CancellationToken cancellationToken);
}

public sealed class ClassroomWorkflowException : Exception
{
    public ClassroomWorkflowException(int statusCode, string title, string detail)
        : base(detail)
    {
        StatusCode = statusCode;
        Title = title;
    }

    public int StatusCode { get; }
    public string Title { get; }
}

public sealed class ClassroomWorkflowService : IClassroomWorkflowService
{
    private static readonly TimeSpan InvitationLifetime = TimeSpan.FromDays(7);
    private const int MaximumLearnersPerSession = 400;
    private const int StandardSessionDurationMinutes = 60;
    private const int StandardTutorAttendanceMinutes = 30;
    private const string RevokeParticipantEventType = "classroom.livekit.revoke-participant";
    private const string CloseRoomEventType = "classroom.livekit.close-room";
    private readonly LampDbContext _db;
    private readonly ILiveKitService _liveKitService;
    private readonly TimeProvider _timeProvider;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<ClassroomWorkflowService> _logger;
    private readonly ClassroomLiveKitOptions _liveKitOptions;

    public ClassroomWorkflowService(
        LampDbContext db,
        ILiveKitService liveKitService,
        TimeProvider timeProvider,
        IHttpContextAccessor httpContextAccessor,
        ILogger<ClassroomWorkflowService> logger,
        IOptions<ClassroomLiveKitOptions>? liveKitOptions = null)
    {
        _db = db;
        _liveKitService = liveKitService;
        _timeProvider = timeProvider;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
        _liveKitOptions = liveKitOptions?.Value ?? new ClassroomLiveKitOptions();
    }

    public async Task<TutorLearnerInvitationResponse> CreateInvitationAsync(
        string tutorId,
        CreateTutorLearnerInvitationRequest request,
        CancellationToken cancellationToken)
    {
        var subject = await GetAuthorizedSubjectAsync(request.SubjectId, request.AcademicYear, cancellationToken);
        await EnsureTutorEligibleAsync(tutorId, subject, cancellationToken);
        await EnsureActiveRoleAsync(request.LearnerId, PlatformRoleCodes.Learner, cancellationToken);
        await EnsureActiveEnrollmentAsync(
            _db,
            request.LearnerId,
            subject,
            request.AcademicYear,
            cancellationToken);

        var now = _timeProvider.GetUtcNow();
        var duplicateInvitation = await _db.TutorLearnerInvitations.AnyAsync(invitation =>
            invitation.TutorId == tutorId &&
            invitation.LearnerId == request.LearnerId &&
            invitation.SubjectId == subject.SubjectId &&
            invitation.AcademicYear == request.AcademicYear &&
            invitation.Status == TutorLearnerInvitationStatuses.Pending &&
            invitation.ExpiresAtUtc > now,
            cancellationToken);
        if (duplicateInvitation)
        {
            throw Conflict("A pending invitation already exists for this learner and subject.");
        }

        var activeAssignment = await _db.TutorLearnerAssignments.AnyAsync(assignment =>
            assignment.TutorId == tutorId &&
            assignment.LearnerId == request.LearnerId &&
            assignment.SubjectId == subject.SubjectId &&
            assignment.AcademicYear == request.AcademicYear &&
            assignment.Status == TutorLearnerAssignmentStatuses.Active,
            cancellationToken);
        if (activeAssignment)
        {
            throw Conflict("An active tutor–learner assignment already exists for this subject.");
        }

        var invitationId = Guid.NewGuid();
        var auditId = Guid.NewGuid();
        var expiresAt = now.Add(InvitationLifetime);
        try
        {
            await ExecuteAuditedTransactionAsync(
                auditId,
                async (context, token) =>
                {
                    var currentSubject = await GetAuthorizedSubjectAsync(
                        context,
                        subject.SubjectId,
                        request.AcademicYear,
                        token);
                    await EnsureTutorEligibleAsync(context, tutorId, currentSubject, token);
                    await EnsureActiveRoleAsync(context, request.LearnerId, PlatformRoleCodes.Learner, token);
                    await EnsureActiveEnrollmentAsync(
                        context,
                        request.LearnerId,
                        currentSubject,
                        request.AcademicYear,
                        token);
                    var existingPending = await context.TutorLearnerInvitations.SingleOrDefaultAsync(invitation =>
                        invitation.TutorId == tutorId &&
                        invitation.LearnerId == request.LearnerId &&
                        invitation.SubjectId == currentSubject.SubjectId &&
                        invitation.AcademicYear == request.AcademicYear &&
                        invitation.Status == TutorLearnerInvitationStatuses.Pending,
                        token);
                    if (existingPending is not null && existingPending.ExpiresAtUtc <= now)
                    {
                        existingPending.Status = TutorLearnerInvitationStatuses.Expired;
                        existingPending.RespondedAtUtc = now;
                        existingPending.Revision++;
                        AddAudit(
                            context,
                            Guid.NewGuid(),
                            "classroom.invitation.expire",
                            "SUCCEEDED",
                            tutorId,
                            request.LearnerId,
                            "tutor_learner_invitation",
                            existingPending.InvitationId.ToString(),
                            "Invitation expired before replacement.");
                        existingPending = null;
                    }
                    var existingAssignment = await context.TutorLearnerAssignments.AnyAsync(assignment =>
                        assignment.TutorId == tutorId &&
                        assignment.LearnerId == request.LearnerId &&
                        assignment.SubjectId == currentSubject.SubjectId &&
                        assignment.AcademicYear == request.AcademicYear &&
                        assignment.Status == TutorLearnerAssignmentStatuses.Active,
                        token);
                    if (existingPending is not null || existingAssignment)
                    {
                        throw Conflict("A pending invitation or active assignment already exists for this learner and subject.");
                    }

                    var invitation = new TutorLearnerInvitationEntity
                    {
                        InvitationId = invitationId,
                        TutorId = tutorId,
                        LearnerId = request.LearnerId,
                        SubjectId = currentSubject.SubjectId,
                        Curriculum = currentSubject.Curriculum,
                        CurriculumVersion = currentSubject.CurriculumVersion,
                        Grade = currentSubject.Grade,
                        AcademicYear = request.AcademicYear,
                        Status = TutorLearnerInvitationStatuses.Pending,
                        CreatedAtUtc = now,
                        ExpiresAtUtc = expiresAt
                    };
                    context.TutorLearnerInvitations.Add(invitation);
                    AddAudit(
                        context,
                        auditId,
                        "classroom.invitation.create",
                        "SUCCEEDED",
                        tutorId,
                        request.LearnerId,
                        "tutor_learner_invitation",
                        invitationId.ToString(),
                        "Tutor invitation created.");
                },
                cancellationToken);
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception, "ux_tutor_learner_pending_invitation"))
        {
            throw Conflict("A pending invitation already exists for this learner and subject.");
        }

        var created = await GetInvitationAsync(invitationId, cancellationToken);
        return ToInvitationResponse(created, subject.SubjectName, null);
    }

    public async Task<IReadOnlyList<TutorLearnerInvitationResponse>> GetPendingInvitationsAsync(
        string learnerId,
        CancellationToken cancellationToken)
    {
        var now = _timeProvider.GetUtcNow();
        var expired = await _db.TutorLearnerInvitations
            .Where(invitation =>
                invitation.LearnerId == learnerId &&
                invitation.Status == TutorLearnerInvitationStatuses.Pending &&
                invitation.ExpiresAtUtc <= now)
            .ToListAsync(cancellationToken);
        if (expired.Count > 0)
        {
            foreach (var invitation in expired)
            {
                invitation.Status = TutorLearnerInvitationStatuses.Expired;
                invitation.RespondedAtUtc = now;
                invitation.Revision++;
                AddAudit(
                    _db,
                    Guid.NewGuid(),
                    "classroom.invitation.expire",
                    "SUCCEEDED",
                    learnerId,
                    invitation.TutorId,
                    "tutor_learner_invitation",
                    invitation.InvitationId.ToString(),
                    "Invitation expired before acceptance.");
            }

            await _db.SaveChangesAsync(cancellationToken);
        }

        var rows = await _db.TutorLearnerInvitations
            .AsNoTracking()
            .Where(invitation =>
                invitation.LearnerId == learnerId &&
                invitation.Status == TutorLearnerInvitationStatuses.Pending &&
                invitation.ExpiresAtUtc > now)
            .Join(
                _db.CurriculumSubjectRecords.AsNoTracking(),
                invitation => invitation.SubjectId,
                subject => subject.SubjectId,
                (invitation, subject) => new { Invitation = invitation, subject.SubjectName })
            .ToListAsync(cancellationToken);
        return rows
            .OrderBy(item => item.Invitation.ExpiresAtUtc)
            .Select(item => ToInvitationResponse(item.Invitation, item.SubjectName, null))
            .ToList();
    }

    public async Task<TutorLearnerInvitationResponse> GetInvitationForUserAsync(
        string userId,
        bool isPlatformOwner,
        Guid invitationId,
        CancellationToken cancellationToken)
    {
        var invitation = await GetInvitationAsync(invitationId, cancellationToken);
        if (!isPlatformOwner && invitation.TutorId != userId && invitation.LearnerId != userId)
        {
            throw NotFound("The invitation was not found.");
        }

        var subjectName = await _db.CurriculumSubjectRecords.AsNoTracking()
            .Where(subject => subject.SubjectId == invitation.SubjectId)
            .Select(subject => subject.SubjectName)
            .SingleAsync(cancellationToken);
        var assignmentId = await _db.TutorLearnerAssignments.AsNoTracking()
            .Where(assignment => assignment.InvitationId == invitationId)
            .Select(assignment => (Guid?)assignment.AssignmentId)
            .SingleOrDefaultAsync(cancellationToken);
        return ToInvitationResponse(invitation, subjectName, assignmentId);
    }

    public async Task<TutorLearnerInvitationResponse> RespondToInvitationAsync(
        string learnerId,
        Guid invitationId,
        bool accept,
        CancellationToken cancellationToken)
    {
        var now = _timeProvider.GetUtcNow();
        var auditId = Guid.NewGuid();
        var assignmentId = Guid.NewGuid();
        var expired = false;
        try
        {
            await ExecuteAuditedTransactionAsync(
                auditId,
                async (context, token) =>
                {
                    expired = false;
                    var invitation = await LoadInvitationForUpdateAsync(context, invitationId, token);
                    if (invitation is null || invitation.LearnerId != learnerId)
                    {
                        throw NotFound("The invitation was not found.");
                    }
                    if (invitation.Status != TutorLearnerInvitationStatuses.Pending)
                    {
                        throw Conflict("This invitation has already been responded to or revoked.");
                    }

                    if (invitation.ExpiresAtUtc <= now)
                    {
                        invitation.Status = TutorLearnerInvitationStatuses.Expired;
                        invitation.RespondedAtUtc = now;
                        invitation.Revision++;
                        expired = true;
                        AddAudit(
                            context,
                            auditId,
                            "classroom.invitation.expire",
                            "SUCCEEDED",
                            learnerId,
                            invitation.TutorId,
                            "tutor_learner_invitation",
                            invitationId.ToString(),
                            "Invitation expired before acceptance.");
                        return;
                    }
                    if (!accept)
                    {
                        invitation.Status = TutorLearnerInvitationStatuses.Declined;
                        invitation.RespondedAtUtc = now;
                        invitation.Revision++;
                        AddAudit(
                            context,
                            auditId,
                            "classroom.invitation.decline",
                            "SUCCEEDED",
                            learnerId,
                            invitation.TutorId,
                            "tutor_learner_invitation",
                            invitationId.ToString(),
                            "Learner declined the tutor invitation.");
                        return;
                    }

                    var subject = await GetAuthorizedSubjectAsync(
                        context,
                        invitation.SubjectId,
                        invitation.AcademicYear,
                        token);
                    if (!SubjectMatchesInvitation(subject, invitation))
                    {
                        throw Conflict("The curriculum context changed after this invitation was created.");
                    }

                    await EnsureActiveRoleAsync(context, learnerId, PlatformRoleCodes.Learner, token);
                    await EnsureActiveEnrollmentAsync(
                        context,
                        learnerId,
                        subject,
                        invitation.AcademicYear,
                        token);
                    await EnsureTutorEligibleAsync(context, invitation.TutorId, subject, token);

                    var existingAssignment = await context.TutorLearnerAssignments.AnyAsync(assignment =>
                        assignment.TutorId == invitation.TutorId &&
                        assignment.LearnerId == learnerId &&
                        assignment.SubjectId == invitation.SubjectId &&
                        assignment.AcademicYear == invitation.AcademicYear &&
                        assignment.Status == TutorLearnerAssignmentStatuses.Active,
                        token);
                    if (existingAssignment)
                    {
                        throw Conflict("An active tutor–learner assignment already exists for this subject.");
                    }

                    invitation.Status = TutorLearnerInvitationStatuses.Accepted;
                    invitation.RespondedAtUtc = now;
                    invitation.Revision++;
                    context.TutorLearnerAssignments.Add(new TutorLearnerAssignmentEntity
                    {
                        AssignmentId = assignmentId,
                        InvitationId = invitation.InvitationId,
                        TutorId = invitation.TutorId,
                        LearnerId = learnerId,
                        SubjectId = invitation.SubjectId,
                        Curriculum = invitation.Curriculum,
                        CurriculumVersion = invitation.CurriculumVersion,
                        Grade = invitation.Grade,
                        AcademicYear = invitation.AcademicYear,
                        Status = TutorLearnerAssignmentStatuses.Active,
                        EffectiveAtUtc = now,
                        CreatedAtUtc = now,
                        UpdatedAtUtc = now
                    });
                    AddAudit(
                        context,
                        auditId,
                        "classroom.invitation.accept",
                        "SUCCEEDED",
                        learnerId,
                        invitation.TutorId,
                        "tutor_learner_assignment",
                        assignmentId.ToString(),
                        "Learner accepted the invitation and the academic assignment became active.");
                },
                cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw Conflict("The invitation changed while it was being processed. Refresh and try again.");
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception, "ux_tutor_learner_active_assignment"))
        {
            throw Conflict("An active tutor–learner assignment already exists for this subject.");
        }

        if (expired)
        {
            throw new ClassroomWorkflowException(
                StatusCodes.Status410Gone,
                "Invitation expired",
                "This invitation expired before it could be accepted.");
        }
        var invitationResponse = await GetInvitationAsync(invitationId, cancellationToken);
        var subjectName = await _db.CurriculumSubjectRecords.AsNoTracking()
            .Where(subject => subject.SubjectId == invitationResponse.SubjectId)
            .Select(subject => subject.SubjectName)
            .SingleAsync(cancellationToken);
        Guid? createdAssignmentId = accept
            ? await _db.TutorLearnerAssignments.AsNoTracking()
                .Where(item => item.InvitationId == invitationId)
                .Select(item => (Guid?)item.AssignmentId)
                .SingleAsync(cancellationToken)
            : null;
        return ToInvitationResponse(invitationResponse, subjectName, createdAssignmentId);
    }

    public async Task<TutorLearnerInvitationResponse> RevokeInvitationAsync(
        string tutorId,
        Guid invitationId,
        CancellationToken cancellationToken)
    {
        var auditId = Guid.NewGuid();
        var now = _timeProvider.GetUtcNow();
        try
        {
            await ExecuteAuditedTransactionAsync(
                auditId,
                async (context, token) =>
                {
                    var invitation = await LoadInvitationForUpdateAsync(context, invitationId, token);
                    if (invitation is null || invitation.TutorId != tutorId)
                    {
                        throw NotFound("The invitation was not found.");
                    }
                    if (invitation.Status != TutorLearnerInvitationStatuses.Pending)
                    {
                        throw Conflict("Only pending invitations can be revoked.");
                    }

                    invitation.Status = TutorLearnerInvitationStatuses.Revoked;
                    invitation.RespondedAtUtc = now;
                    invitation.Revision++;
                    AddAudit(
                        context,
                        auditId,
                        "classroom.invitation.revoke",
                        "SUCCEEDED",
                        tutorId,
                        invitation.LearnerId,
                        "tutor_learner_invitation",
                        invitationId.ToString(),
                        "Tutor revoked the pending invitation.");
                },
                cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw Conflict("The invitation changed while it was being revoked.");
        }

        var revoked = await GetInvitationAsync(invitationId, cancellationToken);
        var subjectName = await _db.CurriculumSubjectRecords.AsNoTracking()
            .Where(subject => subject.SubjectId == revoked.SubjectId)
            .Select(subject => subject.SubjectName)
            .SingleAsync(cancellationToken);
        return ToInvitationResponse(revoked, subjectName, null);
    }

    public async Task<IReadOnlyList<TutorLearnerInvitationResponse>> GetTutorInvitationsAsync(
        string tutorId,
        CancellationToken cancellationToken)
    {
        await EnsureActiveRoleAsync(tutorId, PlatformRoleCodes.Tutor, cancellationToken);
        var rows = await _db.TutorLearnerInvitations.AsNoTracking()
            .Where(invitation => invitation.TutorId == tutorId)
            .Join(
                _db.CurriculumSubjectRecords.AsNoTracking(),
                invitation => invitation.SubjectId,
                subject => subject.SubjectId,
                (invitation, subject) => new { Invitation = invitation, Subject = subject })
            .OrderByDescending(item => item.Invitation.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        var assignmentIds = await _db.TutorLearnerAssignments.AsNoTracking()
            .Where(assignment => assignment.TutorId == tutorId)
            .ToDictionaryAsync(assignment => assignment.InvitationId, assignment => (Guid?)assignment.AssignmentId, cancellationToken);

        return rows
            .Select(item => ToInvitationResponse(
                item.Invitation,
                item.Subject.SubjectName,
                assignmentIds.GetValueOrDefault(item.Invitation.InvitationId)))
            .ToList();
    }

    public async Task<IReadOnlyList<TutorLearnerRosterResponse>> GetTutorAssignmentsAsync(
        string tutorId,
        CancellationToken cancellationToken)
    {
        await EnsureActiveRoleAsync(tutorId, PlatformRoleCodes.Tutor, cancellationToken);
        var rows = await _db.TutorLearnerAssignments.AsNoTracking()
            .Where(assignment => assignment.TutorId == tutorId)
            .Join(
                _db.Users.AsNoTracking(),
                assignment => assignment.LearnerId,
                learner => learner.Id,
                (assignment, learner) => new { Assignment = assignment, Learner = learner })
            .Join(
                _db.CurriculumSubjectRecords.AsNoTracking(),
                item => item.Assignment.SubjectId,
                subject => subject.SubjectId,
                (item, subject) => new { item.Assignment, item.Learner, Subject = subject })
            .OrderBy(item => item.Learner.DisplayName)
            .ThenBy(item => item.Subject.SubjectName)
            .ToListAsync(cancellationToken);

        return rows
            .Select(item => new TutorLearnerRosterResponse(
                item.Assignment.AssignmentId,
                item.Assignment.LearnerId,
                item.Learner.DisplayName,
                item.Assignment.SubjectId,
                item.Subject.SubjectName,
                item.Assignment.Curriculum,
                item.Assignment.Grade,
                item.Assignment.AcademicYear,
                item.Assignment.Status,
                item.Assignment.EffectiveAtUtc))
            .ToList();
    }

    public async Task<IReadOnlyList<TutorClassroomSubjectResponse>> GetTutorEligibleSubjectsAsync(
        string tutorId,
        int academicYear,
        CancellationToken cancellationToken)
    {
        if (academicYear is < 2000 or > 2100)
        {
            throw BadRequest("The academic year is outside the supported range.");
        }

        await EnsureActiveRoleAsync(tutorId, PlatformRoleCodes.Tutor, cancellationToken);
        var application = await _db.TutorApplications.AsNoTracking()
            .SingleOrDefaultAsync(item => item.UserId == tutorId, cancellationToken);
        if (application is null || !TutorApplicationIsApproved(application))
        {
            throw new ClassroomWorkflowException(
                StatusCodes.Status403Forbidden,
                "Tutor is not authorized",
                "An approved tutor application with verified identity, qualifications, and safeguarding is required.");
        }

        var today = DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime);
        var subjects = await _db.CurriculumSubjectRecords.AsNoTracking()
            .Where(subject =>
                subject.IsSelectable &&
                subject.ApprovedForSelection &&
                subject.VerificationStatus == "VERIFIED" &&
                (subject.EffectiveFrom == null || subject.EffectiveFrom <= today) &&
                (subject.EffectiveTo == null || subject.EffectiveTo >= today))
            .OrderBy(subject => subject.Curriculum)
            .ThenBy(subject => subject.Grade)
            .ThenBy(subject => subject.SubjectName)
            .ToListAsync(cancellationToken);

        return subjects
            .Where(subject => HasTutorSubjectEligibility(application, subject))
            .Select(subject => new TutorClassroomSubjectResponse(
                subject.SubjectId,
                subject.SubjectName,
                subject.Curriculum,
                subject.CurriculumVersion,
                subject.Grade,
                academicYear))
            .ToList();
    }

    public async Task<TutorLearnerAssignmentResponse> ChangeAssignmentStatusAsync(
        string actorId,
        bool isPlatformOwner,
        Guid assignmentId,
        UpdateTutorLearnerAssignmentRequest request,
        CancellationToken cancellationToken)
    {
        var nextStatus = request.Status.Trim().ToUpperInvariant();
        if (nextStatus is not (TutorLearnerAssignmentStatuses.Active or
            TutorLearnerAssignmentStatuses.Suspended or
            TutorLearnerAssignmentStatuses.Completed or
            TutorLearnerAssignmentStatuses.Revoked))
        {
            throw BadRequest("The requested assignment status is not supported.");
        }

        var auditId = Guid.NewGuid();
        var now = _timeProvider.GetUtcNow();
        try
        {
            await ExecuteAuditedTransactionAsync(
                auditId,
                async (context, token) =>
                {
                    var assignment = await LoadAssignmentForUpdateAsync(context, assignmentId, token);
                    if (assignment is null)
                    {
                        throw NotFound("The tutor–learner assignment was not found.");
                    }
                    if (!isPlatformOwner && assignment.TutorId != actorId)
                    {
                        throw NotFound("The tutor–learner assignment was not found.");
                    }
                    if (!isPlatformOwner && nextStatus == TutorLearnerAssignmentStatuses.Active)
                    {
                        throw new ClassroomWorkflowException(
                            StatusCodes.Status403Forbidden,
                            "Assignment status not permitted",
                            "Only a platform owner can reactivate a suspended assignment.");
                    }
                    var isIdempotentRevocation =
                        assignment.Status == nextStatus &&
                        nextStatus is TutorLearnerAssignmentStatuses.Suspended or
                            TutorLearnerAssignmentStatuses.Completed or
                            TutorLearnerAssignmentStatuses.Revoked;
                    if (!CanTransitionAssignment(assignment.Status, nextStatus) && !isIdempotentRevocation)
                    {
                        throw Conflict("The assignment cannot transition from its current status to the requested status.");
                    }
                    if (nextStatus == TutorLearnerAssignmentStatuses.Active)
                    {
                        var subject = await GetAuthorizedSubjectAsync(
                            context,
                            assignment.SubjectId,
                            assignment.AcademicYear,
                            token);
                        await EnsureTutorEligibleAsync(context, assignment.TutorId, subject, token);
                        await EnsureActiveRoleAsync(context, assignment.LearnerId, PlatformRoleCodes.Learner, token);
                        await EnsureActiveEnrollmentAsync(
                            context,
                            assignment.LearnerId,
                            subject,
                            assignment.AcademicYear,
                            token);
                    }

                    if (!isIdempotentRevocation)
                    {
                        assignment.Status = nextStatus;
                        assignment.UpdatedAtUtc = now;
                        assignment.Revision++;
                    }

                    if (nextStatus != TutorLearnerAssignmentStatuses.Active)
                    {
                        await RevokeAssignmentParticipantsAsync(
                            context,
                            assignment,
                            now,
                            auditId.ToString("N"),
                            token);
                    }
                    AddAudit(
                        context,
                        auditId,
                        $"classroom.assignment.{nextStatus.ToLowerInvariant()}",
                        "SUCCEEDED",
                        actorId,
                        assignment.LearnerId,
                        "tutor_learner_assignment",
                        assignmentId.ToString(),
                        string.IsNullOrWhiteSpace(request.Reason)
                            ? "Assignment status changed."
                            : request.Reason.Trim());
                },
                cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw Conflict("The assignment changed while it was being updated.");
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception, "ux_tutor_learner_active_assignment"))
        {
            throw Conflict("Another active assignment already exists for this learner and subject.");
        }

        if (nextStatus != TutorLearnerAssignmentStatuses.Active)
        {
            await ProcessAssignmentRevocationsAsync(assignmentId, cancellationToken);
        }

        var updated = await _db.TutorLearnerAssignments.AsNoTracking()
            .SingleAsync(item => item.AssignmentId == assignmentId, cancellationToken);
        return ToAssignmentResponse(updated);
    }

    public async Task<ClassroomSessionResponse> CreateSessionAsync(
        string tutorId,
        CreateClassroomSessionRequest request,
        CancellationToken cancellationToken)
    {
        var now = _timeProvider.GetUtcNow();
        if (request.StartsAtUtc <= now)
        {
            throw BadRequest("A classroom must be scheduled for a future time.");
        }
        if (request.MaxLearners > MaximumLearnersPerSession)
        {
            throw BadRequest($"A classroom roster cannot exceed {MaximumLearnersPerSession} learners.");
        }

        var subject = await GetAuthorizedSubjectAsync(request.SubjectId, request.AcademicYear, cancellationToken);
        await EnsureTutorEligibleAsync(tutorId, subject, cancellationToken);
        var sessionId = Guid.NewGuid();
        var auditId = Guid.NewGuid();
        var roomName = $"lamp_classroom_{sessionId:N}";
        try
        {
            await ExecuteAuditedTransactionAsync(
                auditId,
                async (context, token) =>
                {
                    var currentSubject = await GetAuthorizedSubjectAsync(
                        context,
                        subject.SubjectId,
                        request.AcademicYear,
                        token);
                    await EnsureTutorEligibleAsync(context, tutorId, currentSubject, token);
                    context.ClassroomSessions.Add(new ClassroomSessionEntity
                    {
                        SessionId = sessionId,
                        TutorId = tutorId,
                        SubjectId = currentSubject.SubjectId,
                        Curriculum = currentSubject.Curriculum,
                        CurriculumVersion = currentSubject.CurriculumVersion,
                        Grade = currentSubject.Grade,
                        AcademicYear = request.AcademicYear,
                        Title = request.Title.Trim(),
                        Status = ClassroomSessionStatuses.Scheduled,
                        RoomName = roomName,
                        StartsAtUtc = request.StartsAtUtc.ToUniversalTime(),
                        DurationMinutes = request.DurationMinutes,
                        MaxLearners = request.MaxLearners,
                        CreatedAtUtc = now
                    });
                    AddAudit(
                        context,
                        auditId,
                        "classroom.session.create",
                        "SUCCEEDED",
                        tutorId,
                        tutorId,
                        "classroom_session",
                        sessionId.ToString(),
                        "Tutor scheduled a classroom.");
                },
                cancellationToken);
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception, "ux_classroom_sessions_room"))
        {
            throw Conflict("A classroom with this room identifier already exists.");
        }

        return await GetSessionByIdAsync(sessionId, cancellationToken);
    }

    public async Task<ClassroomSessionResponse> GetSessionAsync(
        string userId,
        bool isPlatformOwner,
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        var session = await _db.ClassroomSessions.AsNoTracking()
            .SingleOrDefaultAsync(item => item.SessionId == sessionId, cancellationToken);
        if (session is null)
        {
            throw NotFound("The classroom was not found.");
        }
        if (!isPlatformOwner && session.TutorId != userId)
        {
            await EnsureActiveRoleAsync(userId, PlatformRoleCodes.Learner, cancellationToken);
            var assignment = await _db.TutorLearnerAssignments.AsNoTracking()
                .SingleOrDefaultAsync(item =>
                    item.TutorId == session.TutorId &&
                    item.LearnerId == userId &&
                    item.SubjectId == session.SubjectId &&
                    item.Curriculum == session.Curriculum &&
                    item.CurriculumVersion == session.CurriculumVersion &&
                    item.Grade == session.Grade &&
                    item.AcademicYear == session.AcademicYear &&
                    item.Status == TutorLearnerAssignmentStatuses.Active &&
                    item.EffectiveAtUtc <= _timeProvider.GetUtcNow() &&
                    (item.ExpiresAtUtc == null || item.ExpiresAtUtc > _timeProvider.GetUtcNow()),
                    cancellationToken);
            if (assignment is null)
            {
                throw NotFound("The classroom was not found.");
            }
            var subject = await GetAuthorizedSubjectAsync(
                session.SubjectId,
                session.AcademicYear,
                cancellationToken);
            await EnsureActiveEnrollmentAsync(_db, userId, subject, session.AcademicYear, cancellationToken);
        }
        else if (!isPlatformOwner)
        {
            var subject = await GetAuthorizedSubjectAsync(
                session.SubjectId,
                session.AcademicYear,
                cancellationToken);
            await EnsureTutorEligibleAsync(userId, subject, cancellationToken);
        }

        return await GetSessionByIdAsync(sessionId, cancellationToken);
    }

    public async Task<IReadOnlyList<ClassroomSessionResponse>> GetTutorSessionsAsync(
        string tutorId,
        CancellationToken cancellationToken)
    {
        await EnsureActiveRoleAsync(tutorId, PlatformRoleCodes.Tutor, cancellationToken);
        var rows = await _db.ClassroomSessions.AsNoTracking()
            .Where(session => session.TutorId == tutorId)
            .Join(
                _db.CurriculumSubjectRecords.AsNoTracking(),
                session => session.SubjectId,
                subject => subject.SubjectId,
                (session, subject) => new { Session = session, Subject = subject })
            .OrderByDescending(item => item.Session.StartsAtUtc)
            .ToListAsync(cancellationToken);
        return rows
            .Select(item => ToSessionResponse(item.Session, item.Subject))
            .ToList();
    }

    public async Task<IReadOnlyList<ClassroomSessionResponse>> GetEligibleLearnerSessionsAsync(
        string learnerId,
        CancellationToken cancellationToken)
    {
        await EnsureActiveRoleAsync(learnerId, PlatformRoleCodes.Learner, cancellationToken);
        var now = _timeProvider.GetUtcNow();
        var today = DateOnly.FromDateTime(now.UtcDateTime);
        var activeEnrollments = _db.LearnerSubjectEnrollments.AsNoTracking()
            .Where(enrollment =>
                enrollment.LearnerId == learnerId &&
                enrollment.Status == "ACTIVE" &&
                enrollment.EffectiveFrom <= today &&
                (enrollment.EffectiveTo == null || enrollment.EffectiveTo >= today));
        var activeAssignments = _db.TutorLearnerAssignments.AsNoTracking()
            .Where(assignment =>
                assignment.LearnerId == learnerId &&
                assignment.Status == TutorLearnerAssignmentStatuses.Active &&
                assignment.EffectiveAtUtc <= now &&
                (assignment.ExpiresAtUtc == null || assignment.ExpiresAtUtc > now));
        var candidateSessions = await activeAssignments
            .Join(
                activeEnrollments,
                assignment => new { assignment.LearnerId, assignment.SubjectId, assignment.AcademicYear },
                enrollment => new { enrollment.LearnerId, enrollment.SubjectId, enrollment.AcademicYear },
                (assignment, _) => assignment)
            .Join(
                _db.ClassroomSessions.AsNoTracking()
                    .Where(session =>
                        session.Status == ClassroomSessionStatuses.Scheduled ||
                        session.Status == ClassroomSessionStatuses.Live),
                assignment => new
                {
                    assignment.TutorId,
                    assignment.SubjectId,
                    assignment.Curriculum,
                    assignment.CurriculumVersion,
                    assignment.Grade,
                    assignment.AcademicYear
                },
                session => new
                {
                    session.TutorId,
                    session.SubjectId,
                    session.Curriculum,
                    session.CurriculumVersion,
                    session.Grade,
                    session.AcademicYear
                },
                (_, session) => session)
            .Join(
                _db.CurriculumSubjectRecords.AsNoTracking(),
                session => session.SubjectId,
                subject => subject.SubjectId,
                (session, subject) => new { Session = session, Subject = subject })
            .ToListAsync(cancellationToken);

        var tutorIds = candidateSessions
            .Select(item => item.Session.TutorId)
            .Distinct()
            .ToArray();
        var tutorApplications = await _db.TutorApplications.AsNoTracking()
            .Where(application => tutorIds.Contains(application.UserId))
            .ToDictionaryAsync(application => application.UserId, cancellationToken);

        return candidateSessions
            .Where(item =>
                IsSubjectApproved(item.Subject, now) &&
                SubjectMatchesSession(item.Subject, item.Session) &&
                tutorApplications.TryGetValue(item.Session.TutorId, out var application) &&
                TutorApplicationIsApproved(application) &&
                HasTutorSubjectEligibility(application, item.Subject) &&
                (item.Session.Status != ClassroomSessionStatuses.Scheduled || item.Session.StartsAtUtc > now) &&
                (item.Session.Status != ClassroomSessionStatuses.Live ||
                    (item.Session.StartedAtUtc ?? item.Session.StartsAtUtc).AddMinutes(item.Session.DurationMinutes) > now))
            .OrderBy(item => item.Session.StartsAtUtc)
            .Select(item => ToSessionResponse(item.Session, item.Subject))
            .ToList();
    }

    public async Task<IReadOnlyList<ClassroomParticipantResponse>> GetSessionParticipantsAsync(
        string tutorId,
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        await EnsureActiveRoleAsync(tutorId, PlatformRoleCodes.Tutor, cancellationToken);
        var session = await _db.ClassroomSessions.AsNoTracking()
            .SingleOrDefaultAsync(item => item.SessionId == sessionId && item.TutorId == tutorId, cancellationToken);
        if (session is null)
        {
            throw NotFound("The classroom was not found.");
        }

        var subject = await GetAuthorizedSubjectAsync(session.SubjectId, session.AcademicYear, cancellationToken);
        await EnsureTutorEligibleAsync(tutorId, subject, cancellationToken);
        return await _db.ClassroomParticipants.AsNoTracking()
            .Where(participant => participant.SessionId == sessionId)
            .Join(
                _db.Users.AsNoTracking(),
                participant => participant.UserId,
                user => user.Id,
                (participant, user) => new { Participant = participant, user.DisplayName })
            .OrderBy(item => item.Participant.FirstAdmittedAtUtc)
            .Select(item => new ClassroomParticipantResponse(
                item.Participant.ParticipantId,
                item.Participant.UserId,
                item.DisplayName,
                item.Participant.Role,
                item.Participant.FirstAdmittedAtUtc,
                item.Participant.LastTokenIssuedAtUtc,
                item.Participant.LastTokenExpiresAtUtc,
                item.Participant.TokenIssuanceCount,
                item.Participant.RevokedAtUtc,
                item.Participant.RevocationReason))
            .ToListAsync(cancellationToken);
    }

    public async Task<ClassroomAttendanceResponse> GetSessionAttendanceAsync(
        string tutorId,
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        var session = await _db.ClassroomSessions.AsNoTracking()
            .SingleOrDefaultAsync(item => item.SessionId == sessionId && item.TutorId == tutorId, cancellationToken);
        if (session is null)
        {
            throw NotFound("The classroom was not found.");
        }

        var startedAt = session.StartedAtUtc;
        var plannedEnd = (startedAt ?? session.StartsAtUtc).AddMinutes(session.DurationMinutes);
        var sessionEnd = session.EndedAtUtc is { } endedAt && endedAt < plannedEnd
            ? endedAt
            : plannedEnd;
        var participants = await _db.ClassroomParticipants.AsNoTracking()
            .Where(item => item.SessionId == sessionId)
            .Join(
                _db.Users.AsNoTracking(),
                participant => participant.UserId,
                user => user.Id,
                (participant, user) => new { Participant = participant, user.DisplayName })
            .OrderBy(item => item.Participant.FirstAdmittedAtUtc)
            .ToListAsync(cancellationToken);
        var events = await _db.LiveKitWebhookEvents.AsNoTracking()
            .Where(item =>
                item.SessionId == sessionId &&
                item.CountsTowardAttendance &&
                item.ParticipantIdentity != null &&
                (item.EventType == "participant_joined" || item.EventType == "participant_left"))
            .OrderBy(item => item.EventCreatedAtUtc)
            .ThenBy(item => item.EventType == "participant_joined" ? 0 : 1)
            .ThenBy(item => item.EventId)
            .ToListAsync(cancellationToken);

        var attendance = participants.Select(item =>
        {
            var participant = item.Participant;
            var participantEnd = participant.RevokedAtUtc is { } revokedAt && revokedAt < sessionEnd
                ? revokedAt
                : sessionEnd;
            var verifiedSeconds = CalculateVerifiedConnectedSeconds(
                events.Where(e => e.ParticipantIdentity == participant.UserId),
                startedAt,
                participantEnd);
            var requiredTutorMinutes = participant.Role == "TUTOR" &&
                                       session.DurationMinutes == StandardSessionDurationMinutes
                ? (int?)StandardTutorAttendanceMinutes
                : null;
            return new ClassroomAttendanceParticipantResponse(
                participant.ParticipantId,
                participant.UserId,
                item.DisplayName,
                participant.Role,
                verifiedSeconds,
                checked((int)(verifiedSeconds / 60)),
                requiredTutorMinutes,
                requiredTutorMinutes is { } required
                    ? verifiedSeconds >= required * 60L
                    : null,
                participant.RevokedAtUtc);
        }).ToList();

        return new ClassroomAttendanceResponse(
            sessionId,
            session.Status,
            session.DurationMinutes,
            attendance);
    }

    public async Task<ClassroomParticipantResponse> RevokeParticipantAsync(
        string tutorId,
        Guid sessionId,
        string learnerId,
        CancellationToken cancellationToken)
    {
        var now = _timeProvider.GetUtcNow();
        var auditId = Guid.NewGuid();
        await ExecuteAuditedTransactionAsync(
            auditId,
            async (context, token) =>
            {
                var session = await LoadSessionForAdmissionAsync(context, sessionId, token);
                if (session is null || session.TutorId != tutorId)
                {
                    throw NotFound("The classroom was not found.");
                }

                var participant = await context.ClassroomParticipants
                    .SingleOrDefaultAsync(
                        item => item.SessionId == sessionId && item.UserId == learnerId && item.Role == "LEARNER",
                        token);
                if (participant is null)
                {
                    throw NotFound("The admitted learner was not found in this classroom.");
                }

                if (participant.RevokedAtUtc is null)
                {
                    participant.RevokedAtUtc = now;
                    participant.RevocationReason = "Tutor revoked classroom admission.";
                    EnqueueParticipantRevocation(context, session, participant.UserId, now, auditId.ToString("N"));
                }
                AddAudit(
                    context,
                    auditId,
                    "classroom.participant.revoked",
                    "SUCCEEDED",
                    tutorId,
                    learnerId,
                    "classroom_participant",
                    participant.ParticipantId.ToString(),
                    participant.RevocationReason ?? "Classroom admission revoked.");
            },
            cancellationToken);

        await ProcessParticipantRevocationAsync(sessionId, learnerId, cancellationToken);
        var participantResponse = (await GetSessionParticipantsAsync(tutorId, sessionId, cancellationToken))
            .Single(item => item.UserId == learnerId);
        return participantResponse;
    }

    public async Task<IReadOnlyList<ClassroomSessionResponse>> GetActiveSessionsAsync(
        CancellationToken cancellationToken)
    {
        var rows = await _db.ClassroomSessions.AsNoTracking()
            .Where(session =>
                session.Status == ClassroomSessionStatuses.Scheduled ||
                session.Status == ClassroomSessionStatuses.Live)
            .Join(
                _db.CurriculumSubjectRecords.AsNoTracking(),
                session => session.SubjectId,
                subject => subject.SubjectId,
                (session, subject) => new { Session = session, Subject = subject })
            .ToListAsync(cancellationToken);
        return rows
            .OrderBy(item => item.Session.StartsAtUtc)
            .Select(item => ToSessionResponse(item.Session, item.Subject))
            .ToList();
    }

    public async Task ReconcileLiveKitAsync(CancellationToken cancellationToken)
    {
        if (!_db.Database.IsNpgsql() || !_liveKitService.GetRedactedSummary().IsValid)
        {
            return;
        }

        var dueOperations = await _db.ClassroomRoomProvisionings.AsNoTracking()
            .Where(item =>
                item.NextAttemptAtUtc <= _timeProvider.GetUtcNow() &&
                (item.Status == ClassroomRoomProvisioningStatuses.Pending ||
                 item.Status == ClassroomRoomProvisioningStatuses.CleanupPending))
            .OrderBy(item => item.NextAttemptAtUtc)
            .Select(item => new { item.SessionId, item.Status })
            .Take(50)
            .ToListAsync(cancellationToken);
        foreach (var operation in dueOperations)
        {
            if (operation.Status == ClassroomRoomProvisioningStatuses.Pending)
            {
                await ProvisionRoomAsync(operation.SessionId, cancellationToken);
            }
            else
            {
                await ProcessRoomProvisioningCleanupAsync(operation.SessionId, cancellationToken);
            }
        }

        var liveSessions = await _db.ClassroomSessions.AsNoTracking()
            .Where(item => item.Status == ClassroomSessionStatuses.Live)
            .OrderBy(item => item.StartedAtUtc)
            .Take(200)
            .ToListAsync(cancellationToken);
        foreach (var session in liveSessions)
        {
            var sessionEnd = (session.StartedAtUtc ?? session.StartsAtUtc)
                .AddMinutes(session.DurationMinutes);
            if (_timeProvider.GetUtcNow() >= sessionEnd)
            {
                await EndSessionFromReconcilerAsync(session.SessionId, "Session duration elapsed.", cancellationToken);
                continue;
            }

            var room = await _liveKitService.GetRoomAsync(session.RoomName, cancellationToken);
            if (!room.Success)
            {
                _logger.LogWarning(
                    "LiveKit room reconciliation for session {SessionId} could not verify room state.",
                    session.SessionId);
                continue;
            }

            if (room.Room is null || room.Room.MaxParticipants != session.MaxLearners + 1)
            {
                await QueueRoomProvisioningAsync(
                    _db,
                    session,
                    _timeProvider.GetUtcNow(),
                    "Live room is missing or does not match the persisted classroom capacity.",
                    cancellationToken);
                await ProvisionRoomAsync(session.SessionId, cancellationToken);
                continue;
            }

            var participants = await _liveKitService.ListParticipantsAsync(
                session.RoomName,
                cancellationToken);
            if (!participants.Success)
            {
                _logger.LogWarning(
                    "LiveKit participant reconciliation for session {SessionId} could not verify presence.",
                    session.SessionId);
                continue;
            }

            var authorizedIdentities = await ReconcileParticipantAuthorizationsAsync(
                session,
                participants.Participants,
                cancellationToken);
            var tutorIsConnected = authorizedIdentities.Contains(session.TutorId);
            var shouldEndForTutorAbsence = await UpdateTutorPresenceAsync(
                session.SessionId,
                tutorIsConnected,
                cancellationToken);
            if (shouldEndForTutorAbsence)
            {
                await EndSessionFromReconcilerAsync(
                    session.SessionId,
                    "Tutor did not reconnect within the configured grace period.",
                    cancellationToken);
            }
        }
    }

    public async Task<ClassroomSessionResponse> StartSessionAsync(
        string tutorId,
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        var auditId = Guid.NewGuid();
        var now = _timeProvider.GetUtcNow();
        await ExecuteAuditedTransactionAsync(
            auditId,
            async (context, token) =>
            {
                var session = await LoadSessionForAdmissionAsync(context, sessionId, token);
                if (session is null || session.TutorId != tutorId)
                {
                    throw NotFound("The classroom was not found.");
                }

                var subject = await GetAuthorizedSubjectAsync(
                    context,
                    session.SubjectId,
                    session.AcademicYear,
                    token);
                await EnsureTutorEligibleAsync(context, tutorId, subject, token);
                if (session.Status != ClassroomSessionStatuses.Scheduled)
                {
                    throw Conflict("Only a scheduled classroom can be started.");
                }

                var provisioning = await context.ClassroomRoomProvisionings
                    .SingleOrDefaultAsync(item => item.SessionId == sessionId, token);
                if (provisioning is null)
                {
                    provisioning = new ClassroomRoomProvisioningEntity
                    {
                        SessionId = sessionId,
                        RoomName = session.RoomName,
                        MaxParticipants = session.MaxLearners + 1,
                        EmptyTimeoutSeconds = 300,
                        Status = ClassroomRoomProvisioningStatuses.Pending,
                        CreatedAtUtc = now,
                        UpdatedAtUtc = now,
                        NextAttemptAtUtc = now
                    };
                    context.ClassroomRoomProvisionings.Add(provisioning);
                }
                else if (provisioning.Status is ClassroomRoomProvisioningStatuses.Closed or
                         ClassroomRoomProvisioningStatuses.CleanupPending)
                {
                    provisioning.Status = ClassroomRoomProvisioningStatuses.Pending;
                    provisioning.RoomName = session.RoomName;
                    provisioning.MaxParticipants = session.MaxLearners + 1;
                    provisioning.EmptyTimeoutSeconds = 300;
                    provisioning.NextAttemptAtUtc = now;
                    provisioning.UpdatedAtUtc = now;
                    provisioning.LastError = null;
                }

                AddAudit(
                    context,
                    auditId,
                    "classroom.session.provisioning_requested",
                    "SUCCEEDED",
                    tutorId,
                    tutorId,
                    "classroom_session",
                    sessionId.ToString(),
                    "Tutor requested durable LiveKit room provisioning.");
            },
            cancellationToken);

        if (!await ProvisionRoomAsync(sessionId, cancellationToken))
        {
            var currentStatus = await _db.ClassroomSessions.AsNoTracking()
                .Where(item => item.SessionId == sessionId)
                .Select(item => item.Status)
                .SingleOrDefaultAsync(cancellationToken);
            if (currentStatus is null)
            {
                throw NotFound("The classroom was not found.");
            }

            if (currentStatus != ClassroomSessionStatuses.Scheduled)
            {
                throw Conflict("The classroom changed state while its LiveKit room was being provisioned.");
            }

            throw new ClassroomWorkflowException(
                StatusCodes.Status503ServiceUnavailable,
                "LiveKit room provisioning pending",
                "The classroom remains scheduled while its durable room-provisioning operation retries.");
        }

        return await GetSessionByIdAsync(sessionId, cancellationToken);
    }

    public Task<ClassroomSessionResponse> EndSessionAsync(
        string tutorId,
        Guid sessionId,
        CancellationToken cancellationToken) =>
        ChangeSessionStatusAsync(tutorId, sessionId, ClassroomSessionStatuses.Ended, cancellationToken);

    public Task<ClassroomSessionResponse> CancelSessionAsync(
        string tutorId,
        Guid sessionId,
        CancellationToken cancellationToken) =>
        ChangeSessionStatusAsync(tutorId, sessionId, ClassroomSessionStatuses.Cancelled, cancellationToken);

    public async Task<LiveKitAdmissionResponse> AdmitParticipantAsync(
        string userId,
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        var now = _timeProvider.GetUtcNow();
        var auditId = Guid.NewGuid();
        var role = string.Empty;
        var token = string.Empty;
        var wsUrl = string.Empty;
        var roomName = string.Empty;
        var participantIdentity = string.Empty;
        DateTimeOffset expiresAt = now;
        ClassroomWorkflowException? denial = null;
        try
        {
            await ExecuteAuditedTransactionAsync(
                auditId,
                async (context, tokenCancellation) =>
                {
                    denial = null;
                    try
                    {
                    var session = await LoadSessionForAdmissionAsync(context, sessionId, tokenCancellation);
                    if (session is null)
                    {
                        denial = NotFound("The classroom was not found.");
                        AddAdmissionAudit(context, auditId, userId, sessionId, "NOT_FOUND", "Classroom not found.");
                        return;
                    }
                    var sessionEnd = (session.StartedAtUtc ?? session.StartsAtUtc)
                        .AddMinutes(session.DurationMinutes);
                    if (session.Status != ClassroomSessionStatuses.Live || now >= sessionEnd)
                    {
                        denial = Conflict("This classroom is not currently accepting participants.");
                        AddAdmissionAudit(context, auditId, userId, sessionId, "SESSION_CLOSED", "Classroom is not live.");
                        return;
                    }

                    var subject = await GetAuthorizedSubjectAsync(
                        context,
                        session.SubjectId,
                        session.AcademicYear,
                        tokenCancellation);
                    if (!SubjectMatchesSession(subject, session))
                    {
                        denial = Conflict("The classroom's approved curriculum context is no longer valid.");
                        AddAdmissionAudit(context, auditId, userId, sessionId, "SUBJECT_CONTEXT_INVALID", "Subject context is no longer approved.");
                        return;
                    }

                    LampUser? participant;
                    if (session.TutorId == userId)
                    {
                        role = "tutor";
                        await EnsureTutorEligibleAsync(context, userId, subject, tokenCancellation);
                        participant = await context.Users.AsNoTracking()
                            .SingleOrDefaultAsync(user => user.Id == userId, tokenCancellation);
                    }
                    else
                    {
                        role = "learner";
                        await EnsureActiveRoleAsync(context, userId, PlatformRoleCodes.Learner, tokenCancellation);
                        var assignment = await LoadActiveAssignmentForAdmissionAsync(
                            context,
                            session,
                            userId,
                            now,
                            tokenCancellation);
                        if (assignment is null)
                        {
                            denial = new ClassroomWorkflowException(
                                StatusCodes.Status403Forbidden,
                                "Classroom admission denied",
                                "An active accepted tutor–learner assignment is required.");
                            AddAdmissionAudit(context, auditId, userId, sessionId, "ASSIGNMENT_REQUIRED", "No active tutor–learner assignment.");
                            return;
                        }

                        await EnsureTutorEligibleAsync(context, session.TutorId, subject, tokenCancellation);
                        await EnsureActiveEnrollmentAsync(
                            context,
                            userId,
                            subject,
                            session.AcademicYear,
                            tokenCancellation);
                        participant = await context.Users.AsNoTracking()
                            .SingleOrDefaultAsync(user => user.Id == userId, tokenCancellation);
                    }

                    if (participant is null || participant.AccountStatus != IdentityStatusCodes.Active)
                    {
                        denial = new ClassroomWorkflowException(
                            StatusCodes.Status403Forbidden,
                            "Classroom admission denied",
                            "The account is not active.");
                        AddAdmissionAudit(context, auditId, userId, sessionId, "ACCOUNT_INACTIVE", "Account is not active.");
                        return;
                    }

                    var existingParticipant = await context.ClassroomParticipants
                        .SingleOrDefaultAsync(item => item.SessionId == sessionId && item.UserId == userId, tokenCancellation);
                    var isTutor = role == "tutor";
                    if (existingParticipant is not null &&
                        existingParticipant.Role != role.ToUpperInvariant())
                    {
                        denial = Conflict("The existing classroom participant role does not match the authenticated account.");
                        AddAdmissionAudit(context, auditId, userId, sessionId, "PARTICIPANT_ROLE_MISMATCH", "Participant role mismatch.");
                        return;
                    }
                    if (existingParticipant?.RevokedAtUtc is not null)
                    {
                        denial = new ClassroomWorkflowException(
                            StatusCodes.Status403Forbidden,
                            "Classroom admission revoked",
                            "This participant's classroom admission has been revoked.");
                        AddAdmissionAudit(context, auditId, userId, sessionId, "PARTICIPANT_REVOKED", "Participant admission was revoked.");
                        return;
                    }

                    var liveRoom = await _liveKitService.GetRoomAsync(session.RoomName, tokenCancellation);
                    if (!liveRoom.Success ||
                        liveRoom.Room is null ||
                        liveRoom.Room.MaxParticipants != session.MaxLearners + 1)
                    {
                        await QueueRoomProvisioningAsync(
                            context,
                            session,
                            now,
                            liveRoom.Success
                                ? "LiveKit room is missing or does not match the persisted classroom capacity."
                                : "LiveKit room state could not be verified.",
                            tokenCancellation);
                        denial = new ClassroomWorkflowException(
                            StatusCodes.Status503ServiceUnavailable,
                            "Live classroom unavailable",
                            "The LiveKit room is unavailable or does not match the persisted classroom. Reconciliation has been requested.");
                        AddAdmissionAudit(context, auditId, userId, sessionId, "ROOM_UNAVAILABLE", "LiveKit room is missing or inconsistent.");
                        return;
                    }

                    var admission = _liveKitService.GenerateParticipantToken(
                        session.RoomName,
                        participant.Id,
                        participant.DisplayName,
                        role,
                        isPublisher: isTutor);
                    if (!admission.Success || string.IsNullOrWhiteSpace(admission.Token) ||
                        string.IsNullOrWhiteSpace(admission.WsUrl))
                    {
                        denial = new ClassroomWorkflowException(
                            StatusCodes.Status503ServiceUnavailable,
                            "Live classroom unavailable",
                            "The LiveKit token service is not configured for secure admission.");
                        AddAdmissionAudit(context, auditId, userId, sessionId, "TOKEN_SERVICE_UNAVAILABLE", "LiveKit token issuance failed.");
                        return;
                    }

                    if (existingParticipant is null && !isTutor)
                    {
                        if (session.AdmittedLearnerCount >= session.MaxLearners)
                        {
                            denial = Conflict("This classroom's learner roster is full.");
                            AddAdmissionAudit(context, auditId, userId, sessionId, "CLASSROOM_ROSTER_FULL", "Classroom learner roster is full.");
                            return;
                        }
                        session.AdmittedLearnerCount++;
                        session.Revision++;
                        context.ClassroomParticipants.Add(new ClassroomParticipantEntity
                        {
                            SessionId = sessionId,
                            UserId = userId,
                            Role = role.ToUpperInvariant(),
                            FirstAdmittedAtUtc = now,
                            LastTokenIssuedAtUtc = now,
                            LastTokenExpiresAtUtc = admission.ExpiresAtUtc
                        });
                    }
                    else if (existingParticipant is null)
                    {
                        context.ClassroomParticipants.Add(new ClassroomParticipantEntity
                        {
                            SessionId = sessionId,
                            UserId = userId,
                            Role = role.ToUpperInvariant(),
                            FirstAdmittedAtUtc = now,
                            LastTokenIssuedAtUtc = now,
                            LastTokenExpiresAtUtc = admission.ExpiresAtUtc
                        });
                    }
                    else
                    {
                        existingParticipant.LastTokenIssuedAtUtc = now;
                        existingParticipant.LastTokenExpiresAtUtc = admission.ExpiresAtUtc;
                        existingParticipant.TokenIssuanceCount++;
                    }

                    token = admission.Token;
                    wsUrl = admission.WsUrl;
                    roomName = session.RoomName;
                    participantIdentity = participant.Id;
                    expiresAt = admission.ExpiresAtUtc;
                    AddAdmissionAudit(context, auditId, userId, sessionId, "SUCCEEDED", "LiveKit admission token issued.");
                    }
                    catch (ClassroomWorkflowException exception)
                    {
                        denial = exception;
                        AddAdmissionAudit(
                            context,
                            auditId,
                            userId,
                            sessionId,
                            exception.StatusCode == StatusCodes.Status403Forbidden ? "FORBIDDEN" : "REJECTED",
                            exception.Title);
                    }
                },
                cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw Conflict("Classroom state changed while admission was being processed.");
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception, "ux_classroom_participant"))
        {
            throw Conflict("This participant is already registered for the classroom. Retry admission.");
        }

        if (denial is not null)
        {
            _logger.LogWarning(
                "Classroom admission denied for user {UserId} to session {SessionId}: {Reason}.",
                userId,
                sessionId,
                denial.Title);
            throw denial;
        }

        return new LiveKitAdmissionResponse(
            sessionId,
            roomName,
            wsUrl,
            token,
            role,
            expiresAt,
            participantIdentity);
    }

    private async Task<ClassroomSessionResponse> ChangeSessionStatusAsync(
        string tutorId,
        Guid sessionId,
        string nextStatus,
        CancellationToken cancellationToken)
    {
        var auditId = Guid.NewGuid();
        var now = _timeProvider.GetUtcNow();
        try
        {
            await ExecuteAuditedTransactionAsync(
                auditId,
                async (context, token) =>
                {
                    var session = await LoadSessionForAdmissionAsync(context, sessionId, token);
                    if (session is null || session.TutorId != tutorId)
                    {
                        throw NotFound("The classroom was not found.");
                    }
                    var subject = await GetAuthorizedSubjectAsync(
                        context,
                        session.SubjectId,
                        session.AcademicYear,
                        token);
                    await EnsureTutorEligibleAsync(context, tutorId, subject, token);

                    var allowed = nextStatus switch
                    {
                        ClassroomSessionStatuses.Live => session.Status == ClassroomSessionStatuses.Scheduled,
                        ClassroomSessionStatuses.Ended => session.Status == ClassroomSessionStatuses.Live,
                        ClassroomSessionStatuses.Cancelled => session.Status == ClassroomSessionStatuses.Scheduled,
                        _ => false
                    };
                    if (!allowed)
                    {
                        throw Conflict("The classroom cannot transition from its current status.");
                    }

                    session.Status = nextStatus;
                    session.Revision++;
                    if (nextStatus == ClassroomSessionStatuses.Live)
                    {
                        session.StartedAtUtc = now;
                    }
                    else if (nextStatus is ClassroomSessionStatuses.Ended or ClassroomSessionStatuses.Cancelled)
                    {
                        session.EndedAtUtc = now;
                        var provisioning = await context.ClassroomRoomProvisionings
                            .SingleOrDefaultAsync(item => item.SessionId == sessionId, token);
                        if (provisioning is not null &&
                            provisioning.Status != ClassroomRoomProvisioningStatuses.Closed)
                        {
                            provisioning.Status = ClassroomRoomProvisioningStatuses.CleanupPending;
                            provisioning.NextAttemptAtUtc = now;
                            provisioning.UpdatedAtUtc = now;
                        }
                    }
                    if (nextStatus == ClassroomSessionStatuses.Ended)
                    {
                        var participants = await context.ClassroomParticipants
                            .Where(item => item.SessionId == sessionId)
                            .ToListAsync(token);
                        foreach (var participant in participants)
                        {
                            participant.RevokedAtUtc ??= now;
                            participant.RevocationReason ??= "Classroom session ended.";
                        }

                        if (participants.Count > 0)
                        {
                            EnqueueRoomClose(
                                context,
                                session,
                                participants.Select(item => item.UserId).ToArray(),
                                now,
                                auditId.ToString("N"));
                        }
                    }
                    AddAudit(
                        context,
                        auditId,
                        $"classroom.session.{nextStatus.ToLowerInvariant()}",
                        "SUCCEEDED",
                        tutorId,
                        tutorId,
                        "classroom_session",
                        sessionId.ToString(),
                        "Tutor changed the classroom lifecycle status.");
                },
                cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw Conflict("The classroom changed while its status was being updated.");
        }

        if (nextStatus == ClassroomSessionStatuses.Ended)
        {
            await ProcessRoomCloseAsync(sessionId, cancellationToken);
        }
        else if (nextStatus == ClassroomSessionStatuses.Cancelled)
        {
            await ProcessRoomProvisioningCleanupAsync(sessionId, cancellationToken);
        }

        return await GetSessionByIdAsync(sessionId, cancellationToken);
    }

    private async Task RevokeAssignmentParticipantsAsync(
        LampDbContext context,
        TutorLearnerAssignmentEntity assignment,
        DateTimeOffset revokedAtUtc,
        string correlationId,
        CancellationToken cancellationToken)
    {
        var sessions = await context.ClassroomSessions
            .Where(session =>
                session.TutorId == assignment.TutorId &&
                session.SubjectId == assignment.SubjectId &&
                session.Curriculum == assignment.Curriculum &&
                session.CurriculumVersion == assignment.CurriculumVersion &&
                session.Grade == assignment.Grade &&
                session.AcademicYear == assignment.AcademicYear)
            .ToListAsync(cancellationToken);
        foreach (var session in sessions)
        {
            var participant = await context.ClassroomParticipants
                .SingleOrDefaultAsync(
                    item => item.SessionId == session.SessionId && item.UserId == assignment.LearnerId,
                    cancellationToken);
            if (participant is null)
            {
                continue;
            }

            if (participant.RevokedAtUtc is null)
            {
                participant.RevokedAtUtc = revokedAtUtc;
                participant.RevocationReason = $"Tutor–learner assignment {assignment.Status.ToLowerInvariant()}.";
                EnqueueParticipantRevocation(
                    context,
                    session,
                    participant.UserId,
                    participant.RevokedAtUtc.Value,
                    correlationId);
            }
        }
    }

    private async Task ProcessAssignmentRevocationsAsync(
        Guid assignmentId,
        CancellationToken cancellationToken)
    {
        var targets = await (
            from assignment in _db.TutorLearnerAssignments.AsNoTracking()
            join session in _db.ClassroomSessions.AsNoTracking()
                on new { assignment.TutorId, assignment.SubjectId, assignment.Curriculum, assignment.CurriculumVersion, assignment.Grade, assignment.AcademicYear }
                equals new { session.TutorId, session.SubjectId, session.Curriculum, session.CurriculumVersion, session.Grade, session.AcademicYear }
            join participant in _db.ClassroomParticipants.AsNoTracking()
                on new { session.SessionId, assignment.LearnerId }
                equals new { participant.SessionId, LearnerId = participant.UserId }
            where assignment.AssignmentId == assignmentId &&
                  assignment.Status != TutorLearnerAssignmentStatuses.Active
            select new { session.RoomName, participant.UserId, participant.RevokedAtUtc })
            .ToListAsync(cancellationToken);

        foreach (var target in targets)
        {
            await RevokeLiveKitIdentityAsync(
                target.RoomName,
                target.UserId,
                cancellationToken);
        }
    }

    private async Task ProcessParticipantRevocationAsync(
        Guid sessionId,
        string userId,
        CancellationToken cancellationToken)
    {
        var target = await (
            from participant in _db.ClassroomParticipants.AsNoTracking()
            join session in _db.ClassroomSessions.AsNoTracking()
                on participant.SessionId equals session.SessionId
            where participant.SessionId == sessionId && participant.UserId == userId
            select new { session.RoomName, participant.RevokedAtUtc })
            .SingleAsync(cancellationToken);
        await RevokeLiveKitIdentityAsync(
            target.RoomName,
            userId,
            cancellationToken);
    }

    private async Task ProcessRoomCloseAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        var session = await _db.ClassroomSessions.AsNoTracking()
            .SingleAsync(item => item.SessionId == sessionId, cancellationToken);
        var identities = await _db.ClassroomParticipants.AsNoTracking()
            .Where(item => item.SessionId == sessionId)
            .Select(item => item.UserId)
            .ToListAsync(cancellationToken);
        foreach (var identity in identities)
        {
            await RevokeLiveKitIdentityAsync(
                session.RoomName,
                identity,
                cancellationToken);
        }

        var result = await _liveKitService.CloseRoomAsync(session.RoomName, cancellationToken);
        if (!result.Success)
        {
            throw LiveKitOperationUnavailable(
                "The classroom ended in PostgreSQL, but LiveKit could not close the room. The durable retry is queued.");
        }

        var provisioning = await _db.ClassroomRoomProvisionings
            .SingleOrDefaultAsync(item => item.SessionId == sessionId, cancellationToken);
        if (provisioning is not null)
        {
            provisioning.Status = ClassroomRoomProvisioningStatuses.Closed;
            provisioning.UpdatedAtUtc = _timeProvider.GetUtcNow();
            provisioning.LastError = null;
            await _db.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task<bool> ProvisionRoomAsync(
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        var operation = await _db.ClassroomRoomProvisionings.AsNoTracking()
            .SingleOrDefaultAsync(item => item.SessionId == sessionId, cancellationToken);
        var session = await _db.ClassroomSessions.AsNoTracking()
            .SingleOrDefaultAsync(item => item.SessionId == sessionId, cancellationToken);
        if (operation is null || session is null)
        {
            return false;
        }

        if (session.Status is ClassroomSessionStatuses.Cancelled or ClassroomSessionStatuses.Ended ||
            operation.Status == ClassroomRoomProvisioningStatuses.CleanupPending)
        {
            await ProcessRoomProvisioningCleanupAsync(sessionId, cancellationToken);
            return false;
        }

        var room = await EnsureLiveKitRoomAsync(operation, cancellationToken);
        if (!room.Success || room.Room is null)
        {
            await RecordProvisioningFailureAsync(
                sessionId,
                room.Details,
                cleanup: false,
                cancellationToken);
            return false;
        }

        var auditId = Guid.NewGuid();
        var cleanupRequired = false;
        var ready = false;
        var now = _timeProvider.GetUtcNow();
        await ExecuteAuditedTransactionAsync(
            auditId,
            async (context, token) =>
            {
                var currentSession = await LoadSessionForAdmissionAsync(context, sessionId, token);
                var currentOperation = await context.ClassroomRoomProvisionings
                    .SingleOrDefaultAsync(item => item.SessionId == sessionId, token);
                if (currentSession is null || currentOperation is null)
                {
                    throw NotFound("The classroom room-provisioning operation was not found.");
                }

                if (currentSession.Status is ClassroomSessionStatuses.Cancelled or ClassroomSessionStatuses.Ended ||
                    currentOperation.Status == ClassroomRoomProvisioningStatuses.CleanupPending)
                {
                    currentOperation.Status = ClassroomRoomProvisioningStatuses.CleanupPending;
                    currentOperation.NextAttemptAtUtc = now;
                    currentOperation.UpdatedAtUtc = now;
                    cleanupRequired = true;
                    AddAudit(
                        context,
                        auditId,
                        "classroom.room.provisioning_cleanup_required",
                        "SUCCEEDED",
                        currentSession.TutorId,
                        currentSession.TutorId,
                        "classroom_session",
                        sessionId.ToString(),
                        "The classroom ended while LiveKit room provisioning was in progress.");
                    return;
                }

                if (currentSession.Status == ClassroomSessionStatuses.Scheduled)
                {
                    currentSession.Status = ClassroomSessionStatuses.Live;
                    currentSession.StartedAtUtc = now;
                    currentSession.Revision++;
                    AddAudit(
                        context,
                        auditId,
                        "classroom.session.live",
                        "SUCCEEDED",
                        currentSession.TutorId,
                        currentSession.TutorId,
                        "classroom_session",
                        sessionId.ToString(),
                        "LiveKit confirmed the room before the classroom became live.");
                }
                else if (currentSession.Status != ClassroomSessionStatuses.Live)
                {
                    currentOperation.Status = ClassroomRoomProvisioningStatuses.CleanupPending;
                    currentOperation.NextAttemptAtUtc = now;
                    currentOperation.UpdatedAtUtc = now;
                    cleanupRequired = true;
                    AddAudit(
                        context,
                        auditId,
                        "classroom.room.provisioning_cleanup_required",
                        "SUCCEEDED",
                        currentSession.TutorId,
                        currentSession.TutorId,
                        "classroom_session",
                        sessionId.ToString(),
                        "The classroom is no longer scheduled or live; the provisioned room must be removed.");
                }

                if (!cleanupRequired)
                {
                    currentOperation.Status = ClassroomRoomProvisioningStatuses.Ready;
                    currentOperation.RoomSid = room.Room.Sid;
                    currentOperation.ProvisionedAtUtc ??= now;
                    currentOperation.UpdatedAtUtc = now;
                    currentOperation.LastAttemptAtUtc = now;
                    currentOperation.LastError = null;
                    ready = currentSession.Status == ClassroomSessionStatuses.Live;
                }
            },
            cancellationToken);

        if (cleanupRequired)
        {
            await ProcessRoomProvisioningCleanupAsync(sessionId, cancellationToken);
        }

        return ready;
    }

    private async Task<LiveKitRoomQueryResult> EnsureLiveKitRoomAsync(
        ClassroomRoomProvisioningEntity operation,
        CancellationToken cancellationToken)
    {
        var create = await _liveKitService.CreateRoomAsync(
            operation.RoomName,
            operation.MaxParticipants,
            operation.EmptyTimeoutSeconds,
            cancellationToken);
        if (!create.Success)
        {
            return new LiveKitRoomQueryResult(false, null, create.Details);
        }

        var room = await _liveKitService.GetRoomAsync(operation.RoomName, cancellationToken);
        if (!room.Success)
        {
            return room;
        }

        if (room.Room is not null && room.Room.MaxParticipants != operation.MaxParticipants)
        {
            var participants = await _liveKitService.ListParticipantsAsync(operation.RoomName, cancellationToken);
            if (!participants.Success)
            {
                return new LiveKitRoomQueryResult(false, null, participants.Details);
            }
            if (participants.Participants.Count != 0)
            {
                return new LiveKitRoomQueryResult(
                    false,
                    null,
                    "The existing LiveKit room has participants and a capacity that differs from the persisted classroom.");
            }

            var removed = await _liveKitService.CloseRoomAsync(operation.RoomName, cancellationToken);
            if (!removed.Success)
            {
                return new LiveKitRoomQueryResult(false, null, removed.Details);
            }

            create = await _liveKitService.CreateRoomAsync(
                operation.RoomName,
                operation.MaxParticipants,
                operation.EmptyTimeoutSeconds,
                cancellationToken);
            if (!create.Success)
            {
                return new LiveKitRoomQueryResult(false, null, create.Details);
            }
            room = await _liveKitService.GetRoomAsync(operation.RoomName, cancellationToken);
            if (!room.Success)
            {
                return room;
            }
        }

        if (room.Room is null || room.Room.MaxParticipants != operation.MaxParticipants)
        {
            return new LiveKitRoomQueryResult(
                false,
                null,
                "LiveKit did not confirm a room with the persisted classroom capacity.");
        }

        return room;
    }

    private async Task ProcessRoomProvisioningCleanupAsync(
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        var operation = await _db.ClassroomRoomProvisionings.AsNoTracking()
            .SingleOrDefaultAsync(item => item.SessionId == sessionId, cancellationToken);
        if (operation is null || operation.Status == ClassroomRoomProvisioningStatuses.Closed)
        {
            return;
        }

        var result = await _liveKitService.CloseRoomAsync(operation.RoomName, cancellationToken);
        if (!result.Success)
        {
            await RecordProvisioningFailureAsync(
                sessionId,
                result.Details,
                cleanup: true,
                cancellationToken);
            return;
        }

        var auditId = Guid.NewGuid();
        var now = _timeProvider.GetUtcNow();
        await ExecuteAuditedTransactionAsync(
            auditId,
            async (context, token) =>
            {
                var currentSession = await LoadSessionForAdmissionAsync(context, sessionId, token);
                var currentOperation = await context.ClassroomRoomProvisionings
                    .SingleOrDefaultAsync(item => item.SessionId == sessionId, token);
                if (currentSession is null || currentOperation is null)
                {
                    return;
                }
                if (currentSession.Status == ClassroomSessionStatuses.Live)
                {
                    return;
                }

                currentOperation.Status = ClassroomRoomProvisioningStatuses.Closed;
                currentOperation.UpdatedAtUtc = now;
                currentOperation.LastAttemptAtUtc = now;
                currentOperation.LastError = null;
                AddAudit(
                    context,
                    auditId,
                    "classroom.room.cleanup",
                    "SUCCEEDED",
                    currentSession.TutorId,
                    currentSession.TutorId,
                    "classroom_session",
                    sessionId.ToString(),
                    "A cancelled or ended classroom room was removed from LiveKit.");
            },
            cancellationToken);
    }

    private async Task RecordProvisioningFailureAsync(
        Guid sessionId,
        string error,
        bool cleanup,
        CancellationToken cancellationToken)
    {
        var auditId = Guid.NewGuid();
        var now = _timeProvider.GetUtcNow();
        await ExecuteAuditedTransactionAsync(
            auditId,
            async (context, token) =>
            {
                var session = await LoadSessionForAdmissionAsync(context, sessionId, token);
                var operation = await context.ClassroomRoomProvisionings
                    .SingleOrDefaultAsync(item => item.SessionId == sessionId, token);
                if (session is null || operation is null)
                {
                    AddAudit(
                        context,
                        auditId,
                        cleanup ? "classroom.room.cleanup" : "classroom.room.provisioning",
                        "SUPERSEDED",
                        null,
                        null,
                        "classroom_session",
                        sessionId.ToString(),
                        "A failed LiveKit attempt arrived after its persisted operation was removed.");
                    return;
                }

                if (operation.Status == ClassroomRoomProvisioningStatuses.Closed ||
                    (!cleanup &&
                     operation.Status == ClassroomRoomProvisioningStatuses.Ready &&
                     session.Status == ClassroomSessionStatuses.Live))
                {
                    AddAudit(
                        context,
                        auditId,
                        cleanup ? "classroom.room.cleanup" : "classroom.room.provisioning",
                        "SUPERSEDED",
                        session.TutorId,
                        session.TutorId,
                        "classroom_session",
                        sessionId.ToString(),
                        "A concurrent LiveKit attempt already completed this operation.");
                    return;
                }

                var isCleanup = cleanup ||
                                session.Status is ClassroomSessionStatuses.Cancelled or ClassroomSessionStatuses.Ended;
                operation.Status = isCleanup
                    ? ClassroomRoomProvisioningStatuses.CleanupPending
                    : ClassroomRoomProvisioningStatuses.Pending;
                operation.AttemptCount++;
                operation.LastAttemptAtUtc = now;
                operation.UpdatedAtUtc = now;
                operation.NextAttemptAtUtc = now.AddSeconds(GetProvisioningRetryDelay(operation.AttemptCount));
                operation.LastError = error.Length <= 500 ? error : error[..500];
                AddAudit(
                    context,
                    auditId,
                    isCleanup ? "classroom.room.cleanup" : "classroom.room.provisioning",
                    "RETRYING",
                    session.TutorId,
                    session.TutorId,
                    "classroom_session",
                    sessionId.ToString(),
                    "A LiveKit operation failed and was scheduled for retry.");
            },
            cancellationToken);
    }

    private int GetProvisioningRetryDelay(int attemptCount)
    {
        var multiplier = Math.Pow(2, Math.Min(Math.Max(attemptCount - 1, 0), 20));
        return (int)Math.Min(
            _liveKitOptions.ProvisioningRetryMaxSeconds,
            _liveKitOptions.ProvisioningRetryBaseSeconds * multiplier);
    }

    private static async Task QueueRoomProvisioningAsync(
        LampDbContext context,
        ClassroomSessionEntity session,
        DateTimeOffset now,
        string reason,
        CancellationToken cancellationToken)
    {
        var operation = await context.ClassroomRoomProvisionings
            .SingleOrDefaultAsync(item => item.SessionId == session.SessionId, cancellationToken);
        if (operation is null)
        {
            operation = new ClassroomRoomProvisioningEntity
            {
                SessionId = session.SessionId,
                RoomName = session.RoomName,
                MaxParticipants = session.MaxLearners + 1,
                EmptyTimeoutSeconds = 300,
                Status = ClassroomRoomProvisioningStatuses.Pending,
                CreatedAtUtc = now
            };
            context.ClassroomRoomProvisionings.Add(operation);
        }

        operation.RoomName = session.RoomName;
        operation.MaxParticipants = session.MaxLearners + 1;
        operation.EmptyTimeoutSeconds = 300;
        operation.Status = ClassroomRoomProvisioningStatuses.Pending;
        operation.NextAttemptAtUtc = now;
        operation.UpdatedAtUtc = now;
        operation.LastError = reason.Length <= 500 ? reason : reason[..500];
    }

    private async Task<HashSet<string>> ReconcileParticipantAuthorizationsAsync(
        ClassroomSessionEntity session,
        IReadOnlyList<LiveKitParticipantSnapshot> liveParticipants,
        CancellationToken cancellationToken)
    {
        var persistedParticipants = await _db.ClassroomParticipants.AsNoTracking()
            .Where(item => item.SessionId == session.SessionId)
            .ToDictionaryAsync(item => item.UserId, cancellationToken);
        var authorizedIdentities = new HashSet<string>(StringComparer.Ordinal);
        foreach (var liveParticipant in liveParticipants)
        {
            var persisted = persistedParticipants.GetValueOrDefault(liveParticipant.Identity);
            var authorized = persisted is not null &&
                             persisted.RevokedAtUtc is null &&
                             await IsCurrentlyAuthorizedParticipantAsync(
                                 session,
                                 persisted,
                                 cancellationToken);
            if (authorized)
            {
                authorizedIdentities.Add(liveParticipant.Identity);
                continue;
            }

            if (persisted is not null && persisted.RevokedAtUtc is null)
            {
                await PersistSystemRevocationAsync(
                    session.SessionId,
                    liveParticipant.Identity,
                    "Current tutor, learner, enrolment, or assignment authorization is no longer valid.",
                    cancellationToken);
            }
            await RevokeLiveKitIdentityAsync(
                session.RoomName,
                liveParticipant.Identity,
                cancellationToken);
        }

        return authorizedIdentities;
    }

    private async Task<bool> IsCurrentlyAuthorizedParticipantAsync(
        ClassroomSessionEntity session,
        ClassroomParticipantEntity participant,
        CancellationToken cancellationToken)
    {
        try
        {
            var subject = await GetAuthorizedSubjectAsync(
                session.SubjectId,
                session.AcademicYear,
                cancellationToken);
            if (!SubjectMatchesSession(subject, session))
            {
                return false;
            }

            if (participant.Role == "TUTOR" && participant.UserId == session.TutorId)
            {
                await EnsureTutorEligibleAsync(session.TutorId, subject, cancellationToken);
                return true;
            }

            if (participant.Role != "LEARNER")
            {
                return false;
            }

            await EnsureActiveRoleAsync(
                participant.UserId,
                PlatformRoleCodes.Learner,
                cancellationToken);
            var assignment = await LoadActiveAssignmentForAdmissionAsync(
                _db,
                session,
                participant.UserId,
                _timeProvider.GetUtcNow(),
                cancellationToken);
            if (assignment is null)
            {
                return false;
            }

            await EnsureTutorEligibleAsync(session.TutorId, subject, cancellationToken);
            await EnsureActiveEnrollmentAsync(
                _db,
                participant.UserId,
                subject,
                session.AcademicYear,
                cancellationToken);
            return true;
        }
        catch (ClassroomWorkflowException)
        {
            return false;
        }
    }

    private async Task PersistSystemRevocationAsync(
        Guid sessionId,
        string userId,
        string reason,
        CancellationToken cancellationToken)
    {
        var auditId = Guid.NewGuid();
        var now = _timeProvider.GetUtcNow();
        await ExecuteAuditedTransactionAsync(
            auditId,
            async (context, token) =>
            {
                var session = await LoadSessionForAdmissionAsync(context, sessionId, token);
                if (session is null)
                {
                    return;
                }

                var participant = await context.ClassroomParticipants
                    .SingleOrDefaultAsync(
                        item => item.SessionId == sessionId && item.UserId == userId,
                        token);
                if (participant is not null && participant.RevokedAtUtc is null)
                {
                    participant.RevokedAtUtc = now;
                    participant.RevocationReason = reason;
                    EnqueueParticipantRevocation(
                        context,
                        session,
                        userId,
                        now,
                        auditId.ToString("N"));
                }
                AddAudit(
                    context,
                    auditId,
                    "classroom.participant.authorization_reconciled",
                    "SUCCEEDED",
                    session.TutorId,
                    userId,
                    "classroom_session",
                    sessionId.ToString(),
                    reason);
            },
            cancellationToken);
    }

    private async Task<bool> UpdateTutorPresenceAsync(
        Guid sessionId,
        bool connected,
        CancellationToken cancellationToken)
    {
        var auditId = Guid.NewGuid();
        var now = _timeProvider.GetUtcNow();
        var graceElapsed = false;
        await ExecuteAuditedTransactionAsync(
            auditId,
            async (context, token) =>
            {
                var session = await LoadSessionForAdmissionAsync(context, sessionId, token);
                if (session is null || session.Status != ClassroomSessionStatuses.Live)
                {
                    return;
                }

                var changed = false;
                if (connected && session.TutorDisconnectedAtUtc is not null)
                {
                    session.TutorDisconnectedAtUtc = null;
                    session.Revision++;
                    changed = true;
                }
                else if (!connected)
                {
                    if (session.TutorDisconnectedAtUtc is null)
                    {
                        session.TutorDisconnectedAtUtc = now;
                        session.Revision++;
                        changed = true;
                    }
                    else if (now - session.TutorDisconnectedAtUtc.Value >=
                             TimeSpan.FromSeconds(_liveKitOptions.TutorReconnectGraceSeconds))
                    {
                        graceElapsed = true;
                    }
                }

                if (changed)
                {
                    AddAudit(
                        context,
                        auditId,
                        connected
                            ? "classroom.tutor.reconnected"
                            : "classroom.tutor.disconnect_observed",
                        "SUCCEEDED",
                        session.TutorId,
                        session.TutorId,
                        "classroom_session",
                        sessionId.ToString(),
                        connected
                            ? "LiveKit confirmed tutor reconnection."
                            : "LiveKit reconciliation started the tutor reconnection grace period.");
                }
            },
            cancellationToken);
        return graceElapsed;
    }

    private async Task EndSessionFromReconcilerAsync(
        Guid sessionId,
        string reason,
        CancellationToken cancellationToken)
    {
        var auditId = Guid.NewGuid();
        var now = _timeProvider.GetUtcNow();
        await ExecuteAuditedTransactionAsync(
            auditId,
            async (context, token) =>
            {
                var session = await LoadSessionForAdmissionAsync(context, sessionId, token);
                if (session is null || session.Status != ClassroomSessionStatuses.Live)
                {
                    return;
                }

                session.Status = ClassroomSessionStatuses.Ended;
                session.EndedAtUtc = now;
                session.Revision++;
                var participants = await context.ClassroomParticipants
                    .Where(item => item.SessionId == sessionId)
                    .ToListAsync(token);
                foreach (var participant in participants)
                {
                    participant.RevokedAtUtc ??= now;
                    participant.RevocationReason ??= reason;
                }

                var provisioning = await context.ClassroomRoomProvisionings
                    .SingleOrDefaultAsync(item => item.SessionId == sessionId, token);
                if (provisioning is not null)
                {
                    provisioning.Status = ClassroomRoomProvisioningStatuses.CleanupPending;
                    provisioning.NextAttemptAtUtc = now;
                    provisioning.UpdatedAtUtc = now;
                }
                EnqueueRoomClose(
                    context,
                    session,
                    participants.Select(item => item.UserId).ToArray(),
                    now,
                    auditId.ToString("N"));
                AddAudit(
                    context,
                    auditId,
                    "classroom.session.ended_by_reconciler",
                    "SUCCEEDED",
                    null,
                    session.TutorId,
                    "classroom_session",
                    sessionId.ToString(),
                    reason);
            },
            cancellationToken);
    }

    private async Task RevokeLiveKitIdentityAsync(
        string roomName,
        string identity,
        CancellationToken cancellationToken)
    {
        var result = await _liveKitService.RevokeParticipantTokenAsync(
            roomName,
            identity,
            cancellationToken);
        if (!result.Success)
        {
            throw LiveKitOperationUnavailable(
                "The database access change is persisted, but LiveKit participant/token revocation is pending. Retry the operation.");
        }
    }

    private static void EnqueueParticipantRevocation(
        LampDbContext context,
        ClassroomSessionEntity session,
        string identity,
        DateTimeOffset revokedAtUtc,
        string correlationId)
    {
        context.OutboxEvents.Add(new OutboxEventEntity
        {
            EventId = Guid.NewGuid().ToString("N"),
            EventType = RevokeParticipantEventType,
            CorrelationId = correlationId,
            AggregateId = $"classroom:{session.SessionId:N}",
            PayloadJson = JsonSerializer.Serialize(new
            {
                sessionId = session.SessionId,
                roomName = session.RoomName,
                participantIdentity = identity,
                revokeTokenBeforeUnix = revokedAtUtc.ToUnixTimeSeconds()
            }),
            Status = OutboxEventStatuses.Pending,
            CreatedAtUtc = revokedAtUtc.UtcDateTime,
            NextAttemptAtUtc = revokedAtUtc.UtcDateTime
        });
    }

    private static void EnqueueRoomClose(
        LampDbContext context,
        ClassroomSessionEntity session,
        IReadOnlyList<string> identities,
        DateTimeOffset revokedAtUtc,
        string correlationId)
    {
        context.OutboxEvents.Add(new OutboxEventEntity
        {
            EventId = Guid.NewGuid().ToString("N"),
            EventType = CloseRoomEventType,
            CorrelationId = correlationId,
            AggregateId = $"classroom:{session.SessionId:N}",
            PayloadJson = JsonSerializer.Serialize(new
            {
                sessionId = session.SessionId,
                roomName = session.RoomName,
                participantIdentities = identities,
                revokeTokenBeforeUnix = revokedAtUtc.ToUnixTimeSeconds()
            }),
            Status = OutboxEventStatuses.Pending,
            CreatedAtUtc = revokedAtUtc.UtcDateTime,
            NextAttemptAtUtc = revokedAtUtc.UtcDateTime
        });
    }

    private static long CalculateVerifiedConnectedSeconds(
        IEnumerable<LiveKitWebhookEventEntity> events,
        DateTimeOffset? sessionStartedAtUtc,
        DateTimeOffset sessionEndUtc)
    {
        if (sessionStartedAtUtc is null || sessionEndUtc <= sessionStartedAtUtc.Value)
        {
            return 0;
        }

        DateTimeOffset? connectedAtUtc = null;
        long totalSeconds = 0;
        foreach (var item in events)
        {
            if (item.EventType == "participant_joined")
            {
                connectedAtUtc = item.EventCreatedAtUtc;
                continue;
            }

            if (item.EventType != "participant_left" || connectedAtUtc is not { } start)
            {
                continue;
            }

            var boundedStart = start < sessionStartedAtUtc.Value ? sessionStartedAtUtc.Value : start;
            var boundedEnd = item.EventCreatedAtUtc > sessionEndUtc ? sessionEndUtc : item.EventCreatedAtUtc;
            if (boundedEnd > boundedStart)
            {
                totalSeconds += (long)(boundedEnd - boundedStart).TotalSeconds;
            }
            connectedAtUtc = null;
        }

        return totalSeconds;
    }

    private static ClassroomWorkflowException LiveKitOperationUnavailable(string detail) =>
        new(StatusCodes.Status503ServiceUnavailable, "LiveKit revocation pending", detail);

    private async Task ExecuteAuditedTransactionAsync(
        Guid auditId,
        Func<LampDbContext, CancellationToken, Task> operation,
        CancellationToken cancellationToken)
    {
        var strategy = _db.Database.CreateExecutionStrategy();
        await strategy.ExecuteInTransactionAsync(
            _db,
            operation: async (context, token) =>
            {
                context.ChangeTracker.Clear();
                await operation(context, token);
                await context.SaveChangesAsync(acceptAllChangesOnSuccess: false, token);
            },
            verifySucceeded: (context, token) => context.SecurityAuditEvents
                .AsNoTracking()
                .AnyAsync(item => item.EventId == auditId, token),
            cancellationToken: cancellationToken);
        _db.ChangeTracker.AcceptAllChanges();
    }

    private async Task<CurriculumSubjectRecordEntity> GetAuthorizedSubjectAsync(
        string subjectId,
        int academicYear,
        CancellationToken cancellationToken) =>
        await GetAuthorizedSubjectAsync(_db, subjectId, academicYear, cancellationToken);

    private async Task<CurriculumSubjectRecordEntity> GetAuthorizedSubjectAsync(
        LampDbContext context,
        string subjectId,
        int academicYear,
        CancellationToken cancellationToken)
    {
        var subject = await context.CurriculumSubjectRecords.AsNoTracking()
            .SingleOrDefaultAsync(item => item.SubjectId == subjectId, cancellationToken);
        if (subject is null || !IsSubjectApproved(subject, _timeProvider.GetUtcNow()))
        {
            throw new ClassroomWorkflowException(
                StatusCodes.Status409Conflict,
                "Subject unavailable",
                "The subject does not have an approved, currently effective curriculum record.");
        }
        if (academicYear is < 2000 or > 2100)
        {
            throw BadRequest("The academic year is outside the supported range.");
        }

        return subject;
    }

    private async Task EnsureTutorEligibleAsync(
        string tutorId,
        CurriculumSubjectRecordEntity subject,
        CancellationToken cancellationToken) =>
        await EnsureTutorEligibleAsync(_db, tutorId, subject, cancellationToken);

    private async Task EnsureTutorEligibleAsync(
        LampDbContext context,
        string tutorId,
        CurriculumSubjectRecordEntity subject,
        CancellationToken cancellationToken)
    {
        await EnsureActiveRoleAsync(context, tutorId, PlatformRoleCodes.Tutor, cancellationToken);
        var application = await context.TutorApplications.AsNoTracking()
            .SingleOrDefaultAsync(item => item.UserId == tutorId, cancellationToken);
        if (application is null ||
            !TutorApplicationIsApproved(application) ||
            !HasTutorSubjectEligibility(application, subject))
        {
            throw new ClassroomWorkflowException(
                StatusCodes.Status403Forbidden,
                "Tutor is not authorized",
                "The tutor lacks an active approved assignment for this subject, grade, and curriculum.");
        }
    }

    private async Task EnsureActiveRoleAsync(
        string userId,
        string roleCode,
        CancellationToken cancellationToken) =>
        await EnsureActiveRoleAsync(_db, userId, roleCode, cancellationToken);

    private async Task EnsureActiveRoleAsync(
        LampDbContext context,
        string userId,
        string roleCode,
        CancellationToken cancellationToken)
    {
        var now = _timeProvider.GetUtcNow().UtcDateTime;
        var roleId = IdentityCatalog.RoleIdFor(roleCode);
        var hasActiveRole = await context.UserRoleAssignments.AsNoTracking()
            .AnyAsync(assignment =>
                assignment.UserId == userId &&
                assignment.RoleId == roleId &&
                assignment.Status == IdentityStatusCodes.Active &&
                assignment.RevokedAtUtc == null &&
                assignment.EffectiveAtUtc <= now &&
                (assignment.ExpiresAtUtc == null || assignment.ExpiresAtUtc > now),
                cancellationToken);
        var hasActiveAccount = await context.Users.AsNoTracking()
            .AnyAsync(user => user.Id == userId && user.AccountStatus == IdentityStatusCodes.Active, cancellationToken);
        if (!hasActiveRole || !hasActiveAccount)
        {
            throw new ClassroomWorkflowException(
                StatusCodes.Status403Forbidden,
                "Account is not authorized",
                "An active account and role assignment are required.");
        }
    }

    private async Task EnsureActiveEnrollmentAsync(
        LampDbContext context,
        string learnerId,
        CurriculumSubjectRecordEntity subject,
        int academicYear,
        CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(_timeProvider.GetUtcNow().UtcDateTime);
        var isEnrolled = await context.LearnerSubjectEnrollments.AsNoTracking()
            .AnyAsync(enrollment =>
                enrollment.LearnerId == learnerId &&
                enrollment.SubjectId == subject.SubjectId &&
                enrollment.AcademicYear == academicYear &&
                enrollment.Status == "ACTIVE" &&
                enrollment.EffectiveFrom <= today &&
                (enrollment.EffectiveTo == null || enrollment.EffectiveTo >= today),
                cancellationToken);
        if (!isEnrolled)
        {
            throw new ClassroomWorkflowException(
                StatusCodes.Status403Forbidden,
                "Subject enrolment required",
                "The learner must have an active official enrolment for this subject and academic year.");
        }
    }

    private static bool HasTutorSubjectEligibility(
        TutorApplicationEntity application,
        CurriculumSubjectRecordEntity subject)
    {
        return JsonListContains(application.SubjectsJson, subject.SubjectName, nameof(application.SubjectsJson)) &&
               JsonListContains(application.CurriculaJson, subject.Curriculum, nameof(application.CurriculaJson)) &&
               JsonListContains(application.GradeLevelsJson, $"Grade {subject.Grade}", nameof(application.GradeLevelsJson));
    }

    private static bool TutorApplicationIsApproved(TutorApplicationEntity application) =>
        application.Status == TutorApplicationStatuses.Approved &&
        application.IdentityVerificationStatus == TutorVerificationStatuses.Verified &&
        application.QualificationVerificationStatus == TutorVerificationStatuses.Verified &&
        application.SafeguardingVerificationStatus == TutorVerificationStatuses.Verified;

    private static bool JsonListContains(string json, string expected, string fieldName)
    {
        try
        {
            var values = JsonSerializer.Deserialize<string[]>(json);
            return values?.Any(value => string.Equals(value.Trim(), expected, StringComparison.OrdinalIgnoreCase)) == true;
        }
        catch (JsonException exception)
        {
            throw new InvalidOperationException($"Stored tutor eligibility field {fieldName} is invalid JSON.", exception);
        }
    }

    private static bool IsSubjectApproved(CurriculumSubjectRecordEntity subject, DateTimeOffset now)
    {
        var today = DateOnly.FromDateTime(now.UtcDateTime);
        return subject.IsSelectable &&
               subject.ApprovedForSelection &&
               string.Equals(subject.VerificationStatus, "VERIFIED", StringComparison.OrdinalIgnoreCase) &&
               (subject.EffectiveFrom is null || subject.EffectiveFrom <= today) &&
               (subject.EffectiveTo is null || subject.EffectiveTo >= today);
    }

    private static bool SubjectMatchesInvitation(
        CurriculumSubjectRecordEntity subject,
        TutorLearnerInvitationEntity invitation) =>
        subject.SubjectId == invitation.SubjectId &&
        subject.Curriculum == invitation.Curriculum &&
        subject.CurriculumVersion == invitation.CurriculumVersion &&
        subject.Grade == invitation.Grade;

    private static bool SubjectMatchesSession(
        CurriculumSubjectRecordEntity subject,
        ClassroomSessionEntity session) =>
        subject.SubjectId == session.SubjectId &&
        subject.Curriculum == session.Curriculum &&
        subject.CurriculumVersion == session.CurriculumVersion &&
        subject.Grade == session.Grade;

    private async Task<ClassroomSessionEntity?> LoadSessionForAdmissionAsync(
        LampDbContext context,
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        if (context.Database.IsNpgsql())
        {
            var sessions = await context.ClassroomSessions
                .FromSqlInterpolated(
                    $"SELECT * FROM classroom_sessions WHERE \"SessionId\" = {sessionId} FOR UPDATE")
                .ToListAsync(cancellationToken);
            return sessions.SingleOrDefault();
        }

        return await context.ClassroomSessions
            .SingleOrDefaultAsync(session => session.SessionId == sessionId, cancellationToken);
    }

    private async Task<TutorLearnerAssignmentEntity?> LoadAssignmentForUpdateAsync(
        LampDbContext context,
        Guid assignmentId,
        CancellationToken cancellationToken)
    {
        if (context.Database.IsNpgsql())
        {
            var assignments = await context.TutorLearnerAssignments
                .FromSqlInterpolated(
                    $"SELECT * FROM tutor_learner_assignments WHERE \"AssignmentId\" = {assignmentId} FOR UPDATE")
                .ToListAsync(cancellationToken);
            return assignments.SingleOrDefault();
        }

        return await context.TutorLearnerAssignments
            .SingleOrDefaultAsync(item => item.AssignmentId == assignmentId, cancellationToken);
    }

    private async Task<TutorLearnerInvitationEntity?> LoadInvitationForUpdateAsync(
        LampDbContext context,
        Guid invitationId,
        CancellationToken cancellationToken)
    {
        if (context.Database.IsNpgsql())
        {
            var invitations = await context.TutorLearnerInvitations
                .FromSqlInterpolated(
                    $"SELECT * FROM tutor_learner_invitations WHERE \"InvitationId\" = {invitationId} FOR UPDATE")
                .ToListAsync(cancellationToken);
            return invitations.SingleOrDefault();
        }

        return await context.TutorLearnerInvitations
            .SingleOrDefaultAsync(item => item.InvitationId == invitationId, cancellationToken);
    }

    private async Task<TutorLearnerAssignmentEntity?> LoadActiveAssignmentForAdmissionAsync(
        LampDbContext context,
        ClassroomSessionEntity session,
        string learnerId,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        if (context.Database.IsNpgsql())
        {
            var assignments = await context.TutorLearnerAssignments
                .FromSqlInterpolated($"""
                    SELECT * FROM tutor_learner_assignments
                    WHERE "TutorId" = {session.TutorId}
                      AND "LearnerId" = {learnerId}
                      AND "SubjectId" = {session.SubjectId}
                      AND "Curriculum" = {session.Curriculum}
                      AND "CurriculumVersion" = {session.CurriculumVersion}
                      AND "AcademicYear" = {session.AcademicYear}
                      AND "Curriculum" = {session.Curriculum}
                      AND "Grade" = {session.Grade}
                      AND "Status" = {TutorLearnerAssignmentStatuses.Active}
                      AND "EffectiveAtUtc" <= {now}
                      AND ("ExpiresAtUtc" IS NULL OR "ExpiresAtUtc" > {now})
                    FOR SHARE
                    """)
                .ToListAsync(cancellationToken);
            return assignments.SingleOrDefault();
        }

        return await context.TutorLearnerAssignments
            .SingleOrDefaultAsync(item =>
                item.TutorId == session.TutorId &&
                item.LearnerId == learnerId &&
                item.SubjectId == session.SubjectId &&
                item.Curriculum == session.Curriculum &&
                item.CurriculumVersion == session.CurriculumVersion &&
                item.Grade == session.Grade &&
                item.AcademicYear == session.AcademicYear &&
                item.Curriculum == session.Curriculum &&
                item.Grade == session.Grade &&
                item.Status == TutorLearnerAssignmentStatuses.Active &&
                item.EffectiveAtUtc <= now &&
                (item.ExpiresAtUtc == null || item.ExpiresAtUtc > now),
                cancellationToken);
    }

    private async Task<ClassroomSessionResponse> GetSessionByIdAsync(
        Guid sessionId,
        CancellationToken cancellationToken)
    {
        var row = await _db.ClassroomSessions.AsNoTracking()
            .Where(session => session.SessionId == sessionId)
            .Join(
                _db.CurriculumSubjectRecords.AsNoTracking(),
                session => session.SubjectId,
                subject => subject.SubjectId,
                (session, subject) => new { Session = session, Subject = subject })
            .SingleAsync(cancellationToken);
        return ToSessionResponse(row.Session, row.Subject);
    }

    private async Task<TutorLearnerInvitationEntity> GetInvitationAsync(
        Guid invitationId,
        CancellationToken cancellationToken) =>
        await _db.TutorLearnerInvitations.AsNoTracking()
            .SingleAsync(item => item.InvitationId == invitationId, cancellationToken);

    private void AddAdmissionAudit(
        LampDbContext context,
        Guid auditId,
        string actorId,
        Guid sessionId,
        string result,
        string reason) =>
        AddAudit(
            context,
            auditId,
            "classroom.admission",
            result,
            actorId,
            actorId,
            "classroom_session",
            sessionId.ToString(),
            reason);

    private void AddAudit(
        LampDbContext context,
        Guid eventId,
        string action,
        string result,
        string? actorId,
        string? targetUserId,
        string resourceType,
        string resourceId,
        string reason)
    {
        context.SecurityAuditEvents.Add(new SecurityAuditEventEntity
        {
            EventId = eventId,
            OccurredAtUtc = _timeProvider.GetUtcNow().UtcDateTime,
            ActorUserId = actorId,
            TargetUserId = targetUserId,
            Action = action,
            Result = result,
            CorrelationId = _httpContextAccessor.HttpContext?.TraceIdentifier ?? Guid.NewGuid().ToString("N"),
            SourceContext = _httpContextAccessor.HttpContext?.Request.Path.Value ??
                            (actorId is null ? "classroom.reconciler" : "classroom"),
            ResourceType = resourceType,
            ResourceId = resourceId,
            Reason = reason
        });
    }

    private static bool CanTransitionAssignment(string currentStatus, string nextStatus) =>
        currentStatus switch
        {
            TutorLearnerAssignmentStatuses.Active =>
                nextStatus is TutorLearnerAssignmentStatuses.Suspended or
                    TutorLearnerAssignmentStatuses.Completed or
                    TutorLearnerAssignmentStatuses.Revoked,
            TutorLearnerAssignmentStatuses.Suspended =>
                nextStatus is TutorLearnerAssignmentStatuses.Active or
                    TutorLearnerAssignmentStatuses.Completed or
                    TutorLearnerAssignmentStatuses.Revoked,
            _ => false
        };

    private static bool IsUniqueViolation(DbUpdateException exception, string constraintName) =>
        exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: var actualConstraint
        } && actualConstraint == constraintName;

    private static ClassroomSessionResponse ToSessionResponse(
        ClassroomSessionEntity session,
        CurriculumSubjectRecordEntity subject) =>
        new(
            session.SessionId,
            session.TutorId,
            session.SubjectId,
            subject.SubjectName,
            session.Curriculum,
            session.CurriculumVersion,
            session.Grade,
            session.AcademicYear,
            session.Title,
            session.Status,
            session.StartsAtUtc,
            session.DurationMinutes,
            session.MaxLearners,
            session.AdmittedLearnerCount,
            session.StartedAtUtc,
            session.EndedAtUtc);

    private static TutorLearnerInvitationResponse ToInvitationResponse(
        TutorLearnerInvitationEntity invitation,
        string subjectName,
        Guid? assignmentId) =>
        new(
            invitation.InvitationId,
            invitation.TutorId,
            invitation.LearnerId,
            invitation.SubjectId,
            subjectName,
            invitation.Curriculum,
            invitation.CurriculumVersion,
            invitation.Grade,
            invitation.AcademicYear,
            invitation.Status,
            assignmentId,
            invitation.CreatedAtUtc,
            invitation.ExpiresAtUtc);

    private static TutorLearnerAssignmentResponse ToAssignmentResponse(
        TutorLearnerAssignmentEntity assignment) =>
        new(
            assignment.AssignmentId,
            assignment.TutorId,
            assignment.LearnerId,
            assignment.SubjectId,
            assignment.Curriculum,
            assignment.Grade,
            assignment.AcademicYear,
            assignment.Status,
            assignment.EffectiveAtUtc);

    private static ClassroomWorkflowException BadRequest(string detail) =>
        new(StatusCodes.Status400BadRequest, "Invalid classroom request", detail);

    private static ClassroomWorkflowException NotFound(string detail) =>
        new(StatusCodes.Status404NotFound, "Classroom resource not found", detail);

    private static ClassroomWorkflowException Conflict(string detail) =>
        new(StatusCodes.Status409Conflict, "Classroom workflow conflict", detail);
}
