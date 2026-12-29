using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Extensions;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Npgsql;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace LampOfWisdom.Backend.Tests;

public static class ClassroomWorkflowTests
{
    public static void RunAllTests()
    {
        VerifyInvitationRequiresOfficialEnrollment();
        VerifyTutorAuthorizationMatchesSubject();
        VerifyInvitationAcceptanceAndReplayProtection();
        VerifyAdmissionRequiresAcceptedAssignment();
        VerifyAdmissionRechecksEnrolment();
        VerifyCurriculumVersionMismatchBlocksWorkspaceAndAdmission();
        VerifyTutorAndLearnerClassroomQueries();
        VerifyRevocationBlocksReAdmissionAfterTokenIssuance();
        VerifySignedLiveKitEventsProduceAttendanceEvidence();
        VerifyInvalidLiveKitConfigurationCannotAdmit();
        VerifyLiveKitRoomCreationFailsClosedBeforeStartingSession();
        VerifyRoomProvisioningRetriesAfterProviderFailure();
        VerifyOrphanedRoomIsReconciledAfterProvisioningInterruption();
        VerifyRoomCreationSurvivesDatabaseCommitFailure();
        VerifyReconcilerRepairsMissingLiveRoom();
        VerifyTutorReconnectGraceBeforeEndingSession();
    }

    private static void VerifyInvitationRequiresOfficialEnrollment()
    {
        using var fixture = new WorkflowFixture();
        fixture.SeedAuthoritativeRecords(includeEnrollment: false);

        var exception = CaptureWorkflowException(() => fixture.Service.CreateInvitationAsync(
            fixture.TutorId,
            fixture.CreateInvitationRequest(),
            CancellationToken.None).GetAwaiter().GetResult());
        Assert(exception.StatusCode == StatusCodes.Status403Forbidden &&
               fixture.Db.TutorLearnerInvitations.Count(item =>
                   item.TutorId == fixture.TutorId && item.LearnerId == fixture.LearnerId) == 0,
            "A learner without current official subject enrolment cannot receive an invitation.");
    }

    private static void VerifyTutorAuthorizationMatchesSubject()
    {
        using var fixture = new WorkflowFixture();
        fixture.SeedAuthoritativeRecords(includeEnrollment: true);
        fixture.Db.TutorApplications.Single(item => item.UserId == fixture.TutorId).SubjectsJson =
            "[\"Natural Sciences\"]";
        fixture.Db.SaveChanges();

        var exception = CaptureWorkflowException(() => fixture.Service.CreateInvitationAsync(
            fixture.TutorId,
            fixture.CreateInvitationRequest(),
            CancellationToken.None).GetAwaiter().GetResult());
        Assert(exception.StatusCode == StatusCodes.Status403Forbidden &&
               fixture.Db.TutorLearnerInvitations.Count(item =>
                   item.TutorId == fixture.TutorId && item.LearnerId == fixture.LearnerId) == 0,
            "A verified tutor cannot invite a learner for an unapproved subject assignment.");
    }

    private static void VerifyInvitationAcceptanceAndReplayProtection()
    {
        using var fixture = new WorkflowFixture();
        fixture.SeedAuthoritativeRecords(includeEnrollment: true);

        var invitation = fixture.Service.CreateInvitationAsync(
                fixture.TutorId,
                fixture.CreateInvitationRequest(),
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        Assert(invitation.Status == TutorLearnerInvitationStatuses.Pending,
            "An eligible tutor can invite an actively enrolled learner.");

        var accepted = fixture.Service.RespondToInvitationAsync(
                fixture.LearnerId,
                invitation.InvitationId,
                accept: true,
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        Assert(accepted.Status == TutorLearnerInvitationStatuses.Accepted &&
               accepted.AssignmentId is not null &&
               fixture.Db.TutorLearnerAssignments.Count(item =>
                   item.TutorId == fixture.TutorId && item.LearnerId == fixture.LearnerId) == 1,
            "Learner acceptance persists exactly one active academic assignment.");

        var replay = CaptureWorkflowException(() => fixture.Service.RespondToInvitationAsync(
            fixture.LearnerId,
            invitation.InvitationId,
            accept: true,
            CancellationToken.None).GetAwaiter().GetResult());
        Assert(replay.StatusCode == StatusCodes.Status409Conflict,
            "Replaying an accepted invitation is rejected.");
    }

    private static void VerifyAdmissionRechecksEnrolment()
    {
        using var fixture = new WorkflowFixture();
        fixture.SeedAuthoritativeRecords(includeEnrollment: true);

        var invitation = fixture.Service.CreateInvitationAsync(
                fixture.TutorId,
                fixture.CreateInvitationRequest(),
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        fixture.Service.RespondToInvitationAsync(
                fixture.LearnerId,
                invitation.InvitationId,
                accept: true,
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();

        var session = fixture.CreateLiveSession();

        fixture.Db.LearnerSubjectEnrollments.RemoveRange(fixture.Db.LearnerSubjectEnrollments.Where(item =>
            item.LearnerId == fixture.LearnerId && item.SubjectId == fixture.SubjectId));
        fixture.Db.SaveChanges();

        var admission = CaptureWorkflowException(() => fixture.Service.AdmitParticipantAsync(
            fixture.LearnerId,
            session.SessionId,
            CancellationToken.None).GetAwaiter().GetResult());
        Assert(admission.StatusCode == StatusCodes.Status403Forbidden &&
               fixture.Db.ClassroomParticipants.Count(item => item.SessionId == session.SessionId) == 0,
            "Admission is denied and no participant roster entry is created after official enrolment ends.");
    }

    private static void VerifyAdmissionRequiresAcceptedAssignment()
    {
        using var fixture = new WorkflowFixture();
        fixture.SeedAuthoritativeRecords(includeEnrollment: true);
        var session = fixture.CreateLiveSession();
        Assert(session.StartsAtUtc.Offset == TimeSpan.Zero,
            "Classroom start times are normalized to UTC before persistence.");

        var admission = CaptureWorkflowException(() => fixture.Service.AdmitParticipantAsync(
            fixture.LearnerId,
            session.SessionId,
            CancellationToken.None).GetAwaiter().GetResult());
        Assert(admission.StatusCode == StatusCodes.Status403Forbidden &&
               fixture.Db.ClassroomParticipants.Count(item => item.SessionId == session.SessionId) == 0,
            "An enrolled learner without an accepted active tutor assignment is denied admission.");
    }

    private static void VerifyCurriculumVersionMismatchBlocksWorkspaceAndAdmission()
    {
        using var fixture = new WorkflowFixture();
        fixture.SeedAuthoritativeRecords(includeEnrollment: true);
        var invitation = fixture.Service.CreateInvitationAsync(
                fixture.TutorId,
                fixture.CreateInvitationRequest(),
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        fixture.Service.RespondToInvitationAsync(
                fixture.LearnerId,
                invitation.InvitationId,
                accept: true,
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        var session = fixture.CreateLiveSession();
        fixture.Db.TutorLearnerAssignments.Single(item =>
            item.TutorId == fixture.TutorId && item.LearnerId == fixture.LearnerId).CurriculumVersion = "stale-version";
        fixture.Db.SaveChanges();

        var workspace = CaptureWorkflowException(() => fixture.Service.GetSessionAsync(
            fixture.LearnerId,
            isPlatformOwner: false,
            session.SessionId,
            CancellationToken.None).GetAwaiter().GetResult());
        var admission = CaptureWorkflowException(() => fixture.Service.AdmitParticipantAsync(
            fixture.LearnerId,
            session.SessionId,
            CancellationToken.None).GetAwaiter().GetResult());

        Assert(workspace.StatusCode == StatusCodes.Status404NotFound &&
               admission.StatusCode == StatusCodes.Status403Forbidden &&
               fixture.Db.ClassroomParticipants.Count(item => item.SessionId == session.SessionId) == 0,
            "A stale curriculum-version assignment cannot access a classroom or obtain a participant token.");
    }

    private static void VerifyInvalidLiveKitConfigurationCannotAdmit()
    {
        using var fixture = new WorkflowFixture();
        fixture.SeedAuthoritativeRecords(includeEnrollment: true);
        var invitation = fixture.Service.CreateInvitationAsync(
                fixture.TutorId,
                fixture.CreateInvitationRequest(),
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        fixture.Service.RespondToInvitationAsync(
                fixture.LearnerId,
                invitation.InvitationId,
                accept: true,
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        var session = fixture.CreateLiveSession();

        var unavailableLiveKit = new LiveKitService(
            Microsoft.Extensions.Options.Options.Create(new LiveKitOptions
            {
                ApiKey = "devkey",
                ApiSecret = "secret",
                Url = "ws://localhost:7880"
            }),
            NullLogger<LiveKitService>.Instance);
        var service = new ClassroomWorkflowService(
            fixture.Db,
            unavailableLiveKit,
            TimeProvider.System,
            new HttpContextAccessor(),
            NullLogger<ClassroomWorkflowService>.Instance);
        var admission = CaptureWorkflowException(() => service.AdmitParticipantAsync(
            fixture.LearnerId,
            session.SessionId,
            CancellationToken.None).GetAwaiter().GetResult());

        Assert(admission.StatusCode == StatusCodes.Status503ServiceUnavailable &&
               fixture.Db.ClassroomParticipants.Count(item => item.SessionId == session.SessionId) == 0,
            "Unconfigured LiveKit fails admission without returning a token or persisting a roster entry.");
    }

    private static void VerifyLiveKitRoomCreationFailsClosedBeforeStartingSession()
    {
        using var fixture = new WorkflowFixture(_ =>
            new HttpResponseMessage(System.Net.HttpStatusCode.ServiceUnavailable));
        fixture.SeedAuthoritativeRecords(includeEnrollment: true);
        var scheduled = fixture.CreateScheduledSession();

        var failure = CaptureWorkflowException(() => fixture.Service.StartSessionAsync(
                fixture.TutorId,
                scheduled.SessionId,
                CancellationToken.None)
            .GetAwaiter()
            .GetResult());
        var operation = fixture.Db.ClassroomRoomProvisionings.Single(item => item.SessionId == scheduled.SessionId);
        Assert(failure.StatusCode == StatusCodes.Status503ServiceUnavailable &&
               fixture.Db.ClassroomSessions.Single(item => item.SessionId == scheduled.SessionId).Status ==
                   ClassroomSessionStatuses.Scheduled &&
               operation.Status == ClassroomRoomProvisioningStatuses.Pending &&
               operation.AttemptCount == 1 &&
               operation.LastError is not null,
            "A failed LiveKit room creation leaves the persisted session scheduled and prevents learner admission.");
    }

    private static void VerifyRoomProvisioningRetriesAfterProviderFailure()
    {
        var failFirstCreate = true;
        using var fixture = new WorkflowFixture(request =>
        {
            if (request.RequestUri?.Segments.LastOrDefault() == "CreateRoom" && failFirstCreate)
            {
                failFirstCreate = false;
                return new HttpResponseMessage(System.Net.HttpStatusCode.ServiceUnavailable);
            }

            return null;
        });
        fixture.SeedAuthoritativeRecords(includeEnrollment: true);
        var scheduled = fixture.CreateScheduledSession();
        CaptureWorkflowException(() => fixture.Service.StartSessionAsync(
                fixture.TutorId,
                scheduled.SessionId,
                CancellationToken.None)
            .GetAwaiter()
            .GetResult());

        var operation = fixture.Db.ClassroomRoomProvisionings.Single(item => item.SessionId == scheduled.SessionId);
        operation.NextAttemptAtUtc = DateTimeOffset.UtcNow.AddSeconds(-1);
        fixture.Db.SaveChanges();

        fixture.Service.ReconcileLiveKitAsync(CancellationToken.None).GetAwaiter().GetResult();
        fixture.Db.Entry(operation).Reload();
        var session = fixture.Db.ClassroomSessions.Single(item => item.SessionId == scheduled.SessionId);

        Assert(operation.Status == ClassroomRoomProvisioningStatuses.Ready &&
               operation.AttemptCount == 1 &&
               session.Status == ClassroomSessionStatuses.Live,
            "A durable PostgreSQL provisioning operation retries after provider failure and transitions the session only after room verification.");
    }

    private static void VerifyOrphanedRoomIsReconciledAfterProvisioningInterruption()
    {
        using var fixture = new WorkflowFixture();
        fixture.SeedAuthoritativeRecords(includeEnrollment: true);
        var scheduled = fixture.CreateScheduledSession();
        var session = fixture.Db.ClassroomSessions.Single(item => item.TutorId == fixture.TutorId);
        var remoteRoom = fixture.LiveKit.CreateRoomAsync(
                session.RoomName,
                session.MaxLearners + 1,
                300,
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        fixture.Db.ClassroomRoomProvisionings.Add(new ClassroomRoomProvisioningEntity
        {
            SessionId = session.SessionId,
            RoomName = session.RoomName,
            MaxParticipants = session.MaxLearners + 1,
            EmptyTimeoutSeconds = 300,
            Status = ClassroomRoomProvisioningStatuses.Pending,
            CreatedAtUtc = DateTimeOffset.UtcNow,
            UpdatedAtUtc = DateTimeOffset.UtcNow,
            NextAttemptAtUtc = DateTimeOffset.UtcNow
        });
        fixture.Db.SaveChanges();

        fixture.Service.ReconcileLiveKitAsync(CancellationToken.None).GetAwaiter().GetResult();
        fixture.Db.ChangeTracker.Clear();
        var reconciledSession = fixture.Db.ClassroomSessions.Single(item => item.SessionId == scheduled.SessionId);
        var operation = fixture.Db.ClassroomRoomProvisionings.Single(item => item.SessionId == scheduled.SessionId);

        Assert(remoteRoom.Success &&
               reconciledSession.Status == ClassroomSessionStatuses.Live &&
               operation.Status == ClassroomRoomProvisioningStatuses.Ready &&
               operation.RoomSid is not null &&
               scheduled.SessionId == session.SessionId,
            "Reconciliation adopts an already-created LiveKit room after a provisioning interruption using the persisted PostgreSQL operation.");
    }

    private static void VerifyRoomCreationSurvivesDatabaseCommitFailure()
    {
        var interceptor = new FailOnceAfterSaveChangesInterceptor();
        var injectFailureAfterRoomCreation = true;
        using var fixture = new WorkflowFixture(
            request =>
            {
                if (request.RequestUri?.Segments.LastOrDefault() == "CreateRoom" &&
                    injectFailureAfterRoomCreation)
                {
                    injectFailureAfterRoomCreation = false;
                    interceptor.FailNextSave();
                }

                return null;
            },
            saveChangesInterceptor: interceptor);
        fixture.SeedAuthoritativeRecords(includeEnrollment: true);
        var scheduled = fixture.CreateScheduledSession();
        var failureObserved = false;
        try
        {
            fixture.Service.StartSessionAsync(
                    fixture.TutorId,
                    scheduled.SessionId,
                    CancellationToken.None)
                .GetAwaiter()
                .GetResult();
        }
        catch (InvalidOperationException exception) when (
            exception.Message == FailOnceAfterSaveChangesInterceptor.FailureMessage)
        {
            failureObserved = true;
        }

        fixture.Db.ChangeTracker.Clear();
        var sessionBeforeRecovery = fixture.Db.ClassroomSessions.Single(item =>
            item.SessionId == scheduled.SessionId);
        var operationBeforeRecovery = fixture.Db.ClassroomRoomProvisionings.Single(item =>
            item.SessionId == scheduled.SessionId);
        var roomBeforeRecovery = fixture.LiveKit.GetRoomAsync(
                sessionBeforeRecovery.RoomName,
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();

        fixture.Service.ReconcileLiveKitAsync(CancellationToken.None).GetAwaiter().GetResult();
        fixture.Db.ChangeTracker.Clear();
        var sessionAfterRecovery = fixture.Db.ClassroomSessions.Single(item =>
            item.SessionId == scheduled.SessionId);
        var operationAfterRecovery = fixture.Db.ClassroomRoomProvisionings.Single(item =>
            item.SessionId == scheduled.SessionId);

        Assert(failureObserved &&
               roomBeforeRecovery.Success &&
               roomBeforeRecovery.Room is not null &&
               sessionBeforeRecovery.Status == ClassroomSessionStatuses.Scheduled &&
               operationBeforeRecovery.Status == ClassroomRoomProvisioningStatuses.Pending &&
               sessionAfterRecovery.Status == ClassroomSessionStatuses.Live &&
               operationAfterRecovery.Status == ClassroomRoomProvisioningStatuses.Ready,
            "A PostgreSQL commit failure after LiveKit room creation leaves durable pending work that reconciliation safely adopts.");
    }

    private static void VerifyReconcilerRepairsMissingLiveRoom()
    {
        using var fixture = new WorkflowFixture();
        fixture.SeedAuthoritativeRecords(includeEnrollment: true);
        var liveSession = fixture.CreateLiveSession();
        var persistedSession = fixture.Db.ClassroomSessions.Single(item => item.SessionId == liveSession.SessionId);
        var closed = fixture.LiveKit.CloseRoomAsync(persistedSession.RoomName, CancellationToken.None)
            .GetAwaiter()
            .GetResult();

        fixture.Service.ReconcileLiveKitAsync(CancellationToken.None).GetAwaiter().GetResult();
        fixture.Db.ChangeTracker.Clear();
        var provisioning = fixture.Db.ClassroomRoomProvisionings.Single(item =>
            item.SessionId == liveSession.SessionId);
        persistedSession = fixture.Db.ClassroomSessions.Single(item => item.SessionId == liveSession.SessionId);
        var verifiedRoom = fixture.LiveKit.GetRoomAsync(persistedSession.RoomName, CancellationToken.None)
            .GetAwaiter()
            .GetResult();

        Assert(closed.Success &&
               persistedSession.Status == ClassroomSessionStatuses.Live &&
               provisioning.Status == ClassroomRoomProvisioningStatuses.Ready &&
               verifiedRoom.Success &&
               verifiedRoom.Room is not null,
            "The PostgreSQL-backed reconciler recreates a missing LiveKit room without prematurely ending the persisted live session.");
    }

    private static void VerifyTutorReconnectGraceBeforeEndingSession()
    {
        using var fixture = new WorkflowFixture(
            liveKitOptions: new ClassroomLiveKitOptions { TutorReconnectGraceSeconds = 60 });
        fixture.SeedAuthoritativeRecords(includeEnrollment: true);
        fixture.CreateLiveSession();

        fixture.Service.ReconcileLiveKitAsync(CancellationToken.None).GetAwaiter().GetResult();
        var session = fixture.Db.ClassroomSessions.Single(item => item.TutorId == fixture.TutorId);
        var disconnectedAt = session.TutorDisconnectedAtUtc;
        var remainedLiveDuringGrace = session.Status == ClassroomSessionStatuses.Live && disconnectedAt is not null;

        session.TutorDisconnectedAtUtc = DateTimeOffset.UtcNow.AddSeconds(-61);
        fixture.Db.SaveChanges();
        fixture.Service.ReconcileLiveKitAsync(CancellationToken.None).GetAwaiter().GetResult();
        fixture.Db.ChangeTracker.Clear();
        session = fixture.Db.ClassroomSessions.Single(item => item.SessionId == session.SessionId);

        Assert(remainedLiveDuringGrace &&
               session.Status == ClassroomSessionStatuses.Ended &&
               session.EndedAtUtc is not null,
            "Tutor absence preserves a live session during the configured reconnect grace and ends it after grace expires.");
    }

    private static void VerifyTutorAndLearnerClassroomQueries()
    {
        using var fixture = new WorkflowFixture();
        fixture.SeedAuthoritativeRecords(includeEnrollment: true);
        var eligibleSubjects = fixture.Service.GetTutorEligibleSubjectsAsync(
                fixture.TutorId,
                WorkflowFixture.AcademicYear,
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        Assert(eligibleSubjects.Any(item => item.SubjectId == fixture.SubjectId),
            "Tutor subject choices are derived from approved tutor and curriculum records.");

        var invitation = fixture.Service.CreateInvitationAsync(
                fixture.TutorId,
                fixture.CreateInvitationRequest(),
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        fixture.Service.RespondToInvitationAsync(
                fixture.LearnerId,
                invitation.InvitationId,
                accept: true,
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        var session = fixture.Service.CreateSessionAsync(
                fixture.TutorId,
                new CreateClassroomSessionRequest
                {
                    Title = "Grade 9 Mathematics",
                    SubjectId = fixture.SubjectId,
                    AcademicYear = WorkflowFixture.AcademicYear,
                    StartsAtUtc = DateTimeOffset.UtcNow.AddMinutes(5),
                    DurationMinutes = 60,
                    MaxLearners = 20
                },
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();

        var tutorSessions = fixture.Service.GetTutorSessionsAsync(fixture.TutorId, CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        var learnerSessions = fixture.Service.GetEligibleLearnerSessionsAsync(fixture.LearnerId, CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        Assert(tutorSessions.Count == 1 &&
               tutorSessions[0].SessionId == session.SessionId &&
               learnerSessions.Count == 1 &&
               learnerSessions[0].SessionId == session.SessionId,
            "Tutor and learner session lists are scoped to persisted sessions, assignment, and enrolment.");

        fixture.Service.StartSessionAsync(fixture.TutorId, session.SessionId, CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        fixture.Service.AdmitParticipantAsync(fixture.LearnerId, session.SessionId, CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        var participantRecords = fixture.Service.GetSessionParticipantsAsync(
                fixture.TutorId,
                session.SessionId,
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        Assert(participantRecords.Count == 1 &&
               participantRecords[0].UserId == fixture.LearnerId &&
               participantRecords[0].Role == "LEARNER",
            "Tutor roster reads expose persisted admission grants without representing them as attendance.");
    }

    private static void VerifyRevocationBlocksReAdmissionAfterTokenIssuance()
    {
        using var fixture = new WorkflowFixture();
        fixture.SeedAuthoritativeRecords(includeEnrollment: true);
        var invitation = fixture.Service.CreateInvitationAsync(
                fixture.TutorId,
                fixture.CreateInvitationRequest(),
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        fixture.Service.RespondToInvitationAsync(
                fixture.LearnerId,
                invitation.InvitationId,
                accept: true,
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        var session = fixture.CreateLiveSession();
        fixture.Service.AdmitParticipantAsync(
                fixture.LearnerId,
                session.SessionId,
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();

        var revoked = fixture.Service.RevokeParticipantAsync(
                fixture.TutorId,
                session.SessionId,
                fixture.LearnerId,
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        var replay = CaptureWorkflowException(() => fixture.Service.AdmitParticipantAsync(
            fixture.LearnerId,
            session.SessionId,
            CancellationToken.None).GetAwaiter().GetResult());

        Assert(revoked.RevokedAtUtc is not null &&
               fixture.Db.OutboxEvents.Any(item =>
                   item.AggregateId == $"classroom:{session.SessionId:N}" &&
                   item.EventType == "classroom.livekit.revoke-participant") &&
               replay.StatusCode == StatusCodes.Status403Forbidden &&
               fixture.Db.ClassroomParticipants.Single(item =>
                   item.SessionId == session.SessionId && item.UserId == fixture.LearnerId).TokenIssuanceCount == 1,
            "Post-issuance revocation persists, queues LiveKit token removal, and blocks re-admission.");
    }

    private static void VerifySignedLiveKitEventsProduceAttendanceEvidence()
    {
        using var fixture = new WorkflowFixture();
        fixture.SeedAuthoritativeRecords(includeEnrollment: true);
        var session = fixture.CreateLiveSession();
        fixture.Service.AdmitParticipantAsync(
                fixture.TutorId,
                session.SessionId,
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();

        var sessionEntity = fixture.Db.ClassroomSessions.Single(item => item.SessionId == session.SessionId);
        var startedAt = DateTimeOffset.FromUnixTimeSeconds(DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 30 * 60);
        var endedAt = startedAt.AddMinutes(30);
        sessionEntity.StartedAtUtc = startedAt;
        sessionEntity.EndedAtUtc = endedAt;
        sessionEntity.Status = ClassroomSessionStatuses.Ended;
        fixture.Db.SaveChanges();

        var webhooks = new LiveKitWebhookService(
            fixture.Db,
            fixture.LiveKit,
            TimeProvider.System,
            NullLogger<LiveKitWebhookService>.Instance);
        var joinedBody = CreateParticipantWebhook(
            sessionEntity.RoomName,
            fixture.TutorId,
            "participant_joined",
            startedAt,
            Guid.NewGuid());
        var joinedResult = webhooks.ReceiveAsync(
                joinedBody,
                CreateWebhookAuthorization(joinedBody),
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        var duplicateResult = webhooks.ReceiveAsync(
                joinedBody,
                CreateWebhookAuthorization(joinedBody),
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();

        var leftBody = CreateParticipantWebhook(
            sessionEntity.RoomName,
            fixture.TutorId,
            "participant_left",
            endedAt,
            Guid.NewGuid());
        webhooks.ReceiveAsync(
                leftBody,
                CreateWebhookAuthorization(leftBody),
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();

        var tamperedBody = Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(leftBody).Replace(
            "participant_left",
            "participant_connection_aborted",
            StringComparison.Ordinal));
        var invalidSignature = CaptureWebhookException(() => webhooks.ReceiveAsync(
            tamperedBody,
            CreateWebhookAuthorization(leftBody),
            CancellationToken.None).GetAwaiter().GetResult());
        var attendance = fixture.Service.GetSessionAttendanceAsync(
                fixture.TutorId,
                session.SessionId,
                CancellationToken.None)
            .GetAwaiter()
            .GetResult();
        var tutorAttendance = attendance.Participants.Single(item => item.UserId == fixture.TutorId);

        Assert(joinedResult.AttendanceEvidenceRecorded &&
               duplicateResult.Duplicate &&
               invalidSignature.StatusCode == StatusCodes.Status401Unauthorized &&
               tutorAttendance.VerifiedConnectedSeconds == 30 * 60 &&
               tutorAttendance.MeetsTutorAttendanceThreshold == true &&
               fixture.Db.LiveKitWebhookEvents.Count(item => item.SessionId == session.SessionId) == 2,
            "Only verified, deduplicated LiveKit join/leave events establish the 30-minute tutor threshold.");
    }

    private static byte[] CreateParticipantWebhook(
        string roomName,
        string participantIdentity,
        string eventType,
        DateTimeOffset createdAtUtc,
        Guid eventId) =>
        JsonSerializer.SerializeToUtf8Bytes(new
        {
            id = eventId.ToString("D"),
            @event = eventType,
            createdAt = createdAtUtc.ToUnixTimeSeconds(),
            room = new { sid = "RM_test", name = roomName },
            participant = new { sid = "PA_test", identity = participantIdentity }
        });

    private static string CreateWebhookAuthorization(ReadOnlySpan<byte> body)
    {
        const string key = "test-livekit-key";
        const string secret = "test-livekit-secret-with-at-least-32-characters";
        var header = Base64UrlEncode(Encoding.UTF8.GetBytes("{\"alg\":\"HS256\",\"typ\":\"JWT\"}"));
        var payload = Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(new
        {
            iss = key,
            nbf = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            exp = DateTimeOffset.UtcNow.AddMinutes(5).ToUnixTimeSeconds(),
            sha256 = Convert.ToHexString(SHA256.HashData(body)).ToLowerInvariant()
        }));
        var signingInput = $"{header}.{payload}";
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        return $"Bearer {signingInput}.{Base64UrlEncode(hmac.ComputeHash(Encoding.UTF8.GetBytes(signingInput)))}";
    }

    private static string Base64UrlEncode(byte[] value) =>
        Convert.ToBase64String(value).Replace('+', '-').Replace('/', '_').TrimEnd('=');

    private static LiveKitWebhookException CaptureWebhookException(Action action)
    {
        try
        {
            action();
        }
        catch (LiveKitWebhookException exception)
        {
            return exception;
        }

        throw new InvalidOperationException("Expected a LiveKit webhook rejection.");
    }

    private static ClassroomWorkflowException CaptureWorkflowException(Action action)
    {
        try
        {
            action();
        }
        catch (ClassroomWorkflowException exception)
        {
            return exception;
        }

        throw new InvalidOperationException("Expected a classroom workflow denial.");
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }

        Console.WriteLine($"[PASS] {message}");
    }

    private sealed class WorkflowFixture : IDisposable
    {
        public string SubjectId { get; } = $"verified.test.grade9.mathematics.{Guid.NewGuid():N}";
        public static readonly int AcademicYear = DateTime.UtcNow.Year;

        public string TutorId { get; } = $"tutor-{Guid.NewGuid():N}";
        public string LearnerId { get; } = $"learner-{Guid.NewGuid():N}";
        public LampDbContext Db { get; }
        public ClassroomWorkflowService Service { get; }
        public LiveKitService LiveKit { get; }
        private HttpClient LiveKitHttpClient { get; }

        public WorkflowFixture(
            Func<HttpRequestMessage, HttpResponseMessage?>? liveKitResponseOverride = null,
            ClassroomLiveKitOptions? liveKitOptions = null,
            SaveChangesInterceptor? saveChangesInterceptor = null)
        {
            var connectionString = ClassroomPostgresIntegrationTests.GetSafeTestConnectionString();
            var optionsBuilder = new DbContextOptionsBuilder<LampDbContext>()
                .UseNpgsql(connectionString);
            if (saveChangesInterceptor is not null)
            {
                optionsBuilder.AddInterceptors(saveChangesInterceptor);
            }
            var options = optionsBuilder.Options;
            Db = new LampDbContext(options);
            var pendingMigrations = Db.Database.GetPendingMigrations().ToList();
            if (pendingMigrations.Count > 0)
            {
                Db.Dispose();
                throw new InvalidOperationException(
                    "Apply the reviewed classroom migrations to the isolated PostgreSQL test database before running workflow tests.");
            }

            LiveKitHttpClient = new HttpClient(new LiveKitTestHttpMessageHandler(liveKitResponseOverride));
            LiveKit = new LiveKitService(
                Microsoft.Extensions.Options.Options.Create(new LiveKitOptions
                {
                    ApiKey = "test-livekit-key",
                    ApiSecret = "test-livekit-secret-with-at-least-32-characters",
                    Url = "ws://localhost:7880"
                }),
                NullLogger<LiveKitService>.Instance,
                LiveKitHttpClient);
            Service = new ClassroomWorkflowService(
                Db,
                LiveKit,
                TimeProvider.System,
                new HttpContextAccessor(),
                NullLogger<ClassroomWorkflowService>.Instance,
                Microsoft.Extensions.Options.Options.Create(liveKitOptions ?? new ClassroomLiveKitOptions()));
        }

        public CreateTutorLearnerInvitationRequest CreateInvitationRequest() => new()
        {
            LearnerId = LearnerId,
            SubjectId = SubjectId,
            AcademicYear = AcademicYear
        };

        public ClassroomSessionResponse CreateLiveSession()
        {
            var session = CreateScheduledSession();
            return Service.StartSessionAsync(TutorId, session.SessionId, CancellationToken.None)
                .GetAwaiter()
                .GetResult();
        }

        public ClassroomSessionResponse CreateScheduledSession() =>
            Service.CreateSessionAsync(
                    TutorId,
                    new CreateClassroomSessionRequest
                    {
                        Title = "Grade 9 Mathematics",
                        SubjectId = SubjectId,
                        AcademicYear = AcademicYear,
                        StartsAtUtc = DateTimeOffset.UtcNow.AddMinutes(5).ToOffset(TimeSpan.FromHours(2)),
                        DurationMinutes = 60,
                        MaxLearners = 20
                    },
                    CancellationToken.None)
                .GetAwaiter()
                .GetResult();

        public void SeedAuthoritativeRecords(bool includeEnrollment)
        {
            var now = DateTime.UtcNow;
            Db.Users.AddRange(
                new LampUser
                {
                    Id = TutorId,
                    UserName = TutorId,
                    Email = $"{TutorId}@example.test",
                    DisplayName = "Test Tutor"
                },
                new LampUser
                {
                    Id = LearnerId,
                    UserName = LearnerId,
                    Email = $"{LearnerId}@example.test",
                    DisplayName = "Test Learner"
                });
            Db.UserRoleAssignments.AddRange(
                new UserRoleAssignmentEntity
                {
                    UserId = TutorId,
                    RoleId = IdentityCatalog.RoleIdFor(PlatformRoleCodes.Tutor),
                    Status = IdentityStatusCodes.Active,
                    EffectiveAtUtc = now.AddDays(-1)
                },
                new UserRoleAssignmentEntity
                {
                    UserId = LearnerId,
                    RoleId = IdentityCatalog.RoleIdFor(PlatformRoleCodes.Learner),
                    Status = IdentityStatusCodes.Active,
                    EffectiveAtUtc = now.AddDays(-1)
                });
            Db.TutorApplications.Add(new TutorApplicationEntity
            {
                UserId = TutorId,
                Status = TutorApplicationStatuses.Approved,
                IdentityVerificationStatus = TutorVerificationStatuses.Verified,
                QualificationVerificationStatus = TutorVerificationStatuses.Verified,
                SafeguardingVerificationStatus = TutorVerificationStatuses.Verified,
                SubjectsJson = "[\"Mathematics\"]",
                GradeLevelsJson = "[\"Grade 9\"]",
                CurriculaJson = "[\"CAPS\"]"
            });
            Db.Set<CurriculumCanonicalSubjectEntity>().Add(new CurriculumCanonicalSubjectEntity
            {
                CanonicalSubjectId = SubjectId,
                DisplayName = "Mathematics",
                Description = "Synthetic classroom workflow subject.",
                VerificationStatus = "VERIFIED",
                ApprovedForCrossFrameworkEquivalence = false
            });
            Db.CurriculumSubjectRecords.Add(new CurriculumSubjectRecordEntity
            {
                SubjectId = SubjectId,
                CanonicalSubjectId = SubjectId,
                Country = "ZA",
                EducationSystem = "South Africa",
                Curriculum = "CAPS",
                CurriculumVersion = "verified-test-v1",
                PolicyVersion = "verified-policy-v1",
                Grade = 9,
                Phase = "Senior",
                SubjectName = "Mathematics",
                Category = "Core",
                Classification = "PRESCRIBED",
                SelectionGroup = "core",
                IsSelectable = true,
                SourceAuthority = "test",
                SourceDocument = "test",
                SourceUrl = "https://example.test",
                VerificationStatus = "VERIFIED",
                ApprovedForSelection = true
            });
            if (includeEnrollment)
            {
                Db.LearnerSubjectEnrollments.Add(new LearnerSubjectEnrollmentEntity
                {
                    LearnerId = LearnerId,
                    SubjectId = SubjectId,
                    AcademicYear = AcademicYear,
                    Status = "ACTIVE",
                    EffectiveFrom = DateOnly.FromDateTime(now).AddDays(-1)
                });
            }

            Db.SaveChanges();
        }

        public void Dispose()
        {
            try
            {
                Db.ChangeTracker.Clear();
                var sessionIds = Db.ClassroomSessions
                    .Where(item => item.TutorId == TutorId)
                    .Select(item => item.SessionId)
                    .ToList();
                var aggregateIds = sessionIds.Select(id => $"classroom:{id:N}").ToArray();
                var outboxEventIds = Db.OutboxEvents
                    .Where(item => item.AggregateId != null && aggregateIds.Contains(item.AggregateId))
                    .Select(item => item.EventId)
                    .ToList();

                Db.InboxReceipts.RemoveRange(Db.InboxReceipts.Where(item => outboxEventIds.Contains(item.EventId)));
                Db.OutboxEvents.RemoveRange(Db.OutboxEvents.Where(item => outboxEventIds.Contains(item.EventId)));
                Db.LiveKitWebhookEvents.RemoveRange(Db.LiveKitWebhookEvents.Where(item => sessionIds.Contains(item.SessionId)));
                Db.ClassroomParticipants.RemoveRange(Db.ClassroomParticipants.Where(item => sessionIds.Contains(item.SessionId)));
                Db.ClassroomRoomProvisionings.RemoveRange(Db.ClassroomRoomProvisionings.Where(item => sessionIds.Contains(item.SessionId)));
                Db.ClassroomSessions.RemoveRange(Db.ClassroomSessions.Where(item => sessionIds.Contains(item.SessionId)));
                Db.TutorLearnerAssignments.RemoveRange(Db.TutorLearnerAssignments.Where(item =>
                    item.TutorId == TutorId || item.LearnerId == LearnerId));
                Db.TutorLearnerInvitations.RemoveRange(Db.TutorLearnerInvitations.Where(item =>
                    item.TutorId == TutorId || item.LearnerId == LearnerId));
                Db.SecurityAuditEvents.RemoveRange(Db.SecurityAuditEvents.Where(item =>
                    item.ActorUserId == TutorId || item.ActorUserId == LearnerId ||
                    item.TargetUserId == TutorId || item.TargetUserId == LearnerId));
                Db.LearnerSubjectEnrollments.RemoveRange(Db.LearnerSubjectEnrollments.Where(item =>
                    item.LearnerId == LearnerId || item.SubjectId == SubjectId));
                Db.TutorApplications.RemoveRange(Db.TutorApplications.Where(item => item.UserId == TutorId));
                Db.PlatformNotifications.RemoveRange(Db.PlatformNotifications.Where(item =>
                    item.RecipientId == TutorId || item.RecipientId == LearnerId));
                Db.UserRoleAssignments.RemoveRange(Db.UserRoleAssignments.Where(item =>
                    item.UserId == TutorId || item.UserId == LearnerId));
                Db.CurriculumSubjectRecords.RemoveRange(Db.CurriculumSubjectRecords.Where(item => item.SubjectId == SubjectId));
                Db.Set<CurriculumCanonicalSubjectEntity>().RemoveRange(
                    Db.Set<CurriculumCanonicalSubjectEntity>().Where(item => item.CanonicalSubjectId == SubjectId));
                Db.Users.RemoveRange(Db.Users.Where(item => item.Id == TutorId || item.Id == LearnerId));
                Db.SaveChanges();
            }
            finally
            {
                Db.Dispose();
                LiveKitHttpClient.Dispose();
            }
        }
    }

    private sealed class FailOnceAfterSaveChangesInterceptor : SaveChangesInterceptor
    {
        public const string FailureMessage = "Injected PostgreSQL commit failure after LiveKit room creation.";

        private int _failNextSave;

        public void FailNextSave() => Interlocked.Exchange(ref _failNextSave, 1);

        public override ValueTask<int> SavedChangesAsync(
            SaveChangesCompletedEventData eventData,
            int result,
            CancellationToken cancellationToken = default) =>
            Interlocked.Exchange(ref _failNextSave, 0) == 1
                ? ValueTask.FromException<int>(new InvalidOperationException(FailureMessage))
                : ValueTask.FromResult(result);
    }
}
