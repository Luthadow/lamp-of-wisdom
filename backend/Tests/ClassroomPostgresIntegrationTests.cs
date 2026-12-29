using System.Collections.Concurrent;
using LampOfWisdom.Backend.Data;
using LampOfWisdom.Backend.Extensions;
using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;
using LampOfWisdom.Backend.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace LampOfWisdom.Backend.Tests;

public static class ClassroomPostgresIntegrationTests
{
    internal const string RequiredMigration = "20261223150332_AddClassroomLiveKitReconciliation";
    private const string TestLiveKitKey = "integration-test-key";
    private const string TestLiveKitSecret = "integration-test-secret-with-at-least-32-characters";
    private static readonly HttpClient LiveKitTestHttpClient = new(new LiveKitTestHttpMessageHandler());

    public static async Task RunAllTestsAsync(CancellationToken cancellationToken = default)
    {
        VerifyTestDatabaseTargetGuard();
        VerifyStagingTestConnectionSelection();
        var connectionString = GetSafeTestConnectionString();
        await VerifyDatabaseSchemaAsync(connectionString, cancellationToken);

        await VerifyConcurrentInvitationAcceptanceAsync(connectionString, cancellationToken);
        await VerifyCapacityAndDuplicateAdmissionsAsync(connectionString, cancellationToken);
        await VerifyTutorAndLearnerClassroomQueriesAsync(connectionString, cancellationToken);
        await VerifyAuthoritativeAdmissionTokenAsync(connectionString, cancellationToken);
        await VerifyRevocationAdmissionSerializationAsync(connectionString, cancellationToken);
        await VerifyPersistedPostIssuanceRevocationAsync(connectionString, cancellationToken);
        await VerifyVerifiedAttendanceWebhookAsync(connectionString, cancellationToken);
        await VerifyConcurrentSessionTransitionsAsync(connectionString, cancellationToken);
        await VerifyTransactionRollbackAsync(connectionString, cancellationToken);
    }

    internal static string GetSafeTestConnectionString()
    {
        var databaseUrl = Environment.GetEnvironmentVariable("LAMP_TEST_DATABASE_URL");
        if (string.IsNullOrWhiteSpace(databaseUrl))
        {
            throw new InvalidOperationException(
                "Set LAMP_TEST_DATABASE_URL to an isolated local PostgreSQL test database with migrations already applied.");
        }

        var connectionString = DatabaseConnectionString.FromEnvironment(databaseUrl);
        var builder = new NpgsqlConnectionStringBuilder(connectionString);
        if (!IsSafeTestDatabaseTarget(builder.Host, builder.Database))
        {
            throw new InvalidOperationException(
                "Classroom PostgreSQL tests only run against localhost and a database name containing '_test_' or ending in '_test'.");
        }

        return builder.ConnectionString;
    }

    private static bool IsSafeTestDatabaseTarget(string? host, string? database)
    {
        var localHost = host is "localhost" or "127.0.0.1" or "::1";
        var testDatabase = !string.IsNullOrWhiteSpace(database) &&
            (database.Contains("_test_", StringComparison.OrdinalIgnoreCase) ||
             database.EndsWith("_test", StringComparison.OrdinalIgnoreCase));
        return localHost && testDatabase;
    }

    private static void VerifyTestDatabaseTargetGuard()
    {
        Assert(
            IsSafeTestDatabaseTarget("127.0.0.1", "lamp_staging_test"),
            "The requested isolated lamp_staging_test database is accepted.");
        Assert(
            !IsSafeTestDatabaseTarget("postgres.railway.internal", "lamp_staging_test"),
            "Remote PostgreSQL endpoints are rejected by the integration-test guard.");
        Assert(
            !IsSafeTestDatabaseTarget("127.0.0.1", "railway"),
            "The original staging database is rejected by the integration-test guard.");
        Assert(
            !IsSafeTestDatabaseTarget("127.0.0.1", "lamp_production"),
            "Production-named databases are rejected by the integration-test guard.");
    }

    private static void VerifyStagingTestConnectionSelection()
    {
        var originalTestUrl = Environment.GetEnvironmentVariable("STAGING_TEST_DATABASE_URL");
        var originalDatabaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
        var originalConnectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
        try
        {
            Environment.SetEnvironmentVariable(
                "STAGING_TEST_DATABASE_URL",
                "Host=127.0.0.1;Database=lamp_staging_test");
            Environment.SetEnvironmentVariable(
                "DATABASE_URL",
                "Host=127.0.0.1;Database=railway");
            Environment.SetEnvironmentVariable(
                "ConnectionStrings__DefaultConnection",
                "Host=127.0.0.1;Database=railway");

            using var db = new LampDbContextFactory().CreateDbContext([]);
            var builder = new NpgsqlConnectionStringBuilder(db.Database.GetDbConnection().ConnectionString);
            Assert(
                builder.Database == "lamp_staging_test",
                "EF design-time configuration prefers STAGING_TEST_DATABASE_URL over the staging connection.");
        }
        finally
        {
            Environment.SetEnvironmentVariable("STAGING_TEST_DATABASE_URL", originalTestUrl);
            Environment.SetEnvironmentVariable("DATABASE_URL", originalDatabaseUrl);
            Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", originalConnectionString);
        }
    }

    private static async Task VerifyDatabaseSchemaAsync(
        string connectionString,
        CancellationToken cancellationToken)
    {
        await using var db = CreateDbContext(connectionString, "classroom-schema-verification");
        var appliedMigrations = await db.Database.GetAppliedMigrationsAsync(cancellationToken);
        if (!appliedMigrations.Contains(RequiredMigration, StringComparer.Ordinal))
        {
            throw new InvalidOperationException(
                $"The isolated test database must have the reviewed {RequiredMigration} migration applied.");
        }

        var pendingMigrations = await db.Database.GetPendingMigrationsAsync(cancellationToken);
        if (pendingMigrations.Any())
        {
            throw new InvalidOperationException(
                "The isolated test database has pending migrations; apply and review them before running concurrency tests.");
        }

        await db.Database.OpenConnectionAsync(cancellationToken);
        var connection = db.Database.GetDbConnection();
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT
                to_regclass('public."AspNetUsers"') IS NOT NULL
                    AND to_regclass('public.curriculum_subject_records') IS NOT NULL
                    AND to_regclass('public.identity_roles') IS NOT NULL
                    AND to_regclass('public.tutor_applications') IS NOT NULL
                    AND to_regclass('public.learner_subject_enrollments') IS NOT NULL
                    AND to_regclass('public.security_audit_events') IS NOT NULL
                    AND to_regclass('public.tutor_learner_invitations') IS NOT NULL
                    AND to_regclass('public.tutor_learner_assignments') IS NOT NULL
                    AND to_regclass('public.classroom_sessions') IS NOT NULL
                    AND to_regclass('public.classroom_room_provisionings') IS NOT NULL
                    AND to_regclass('public.classroom_participants') IS NOT NULL
                    AND to_regclass('public.livekit_webhook_events') IS NOT NULL
                    AS required_tables_exist,
                EXISTS (
                    SELECT 1 FROM pg_constraint
                    WHERE conrelid = to_regclass('public."AspNetUsers"')
                      AND contype = 'p'
                      AND pg_get_constraintdef(oid) = 'PRIMARY KEY ("Id")'
                ) AS users_primary_key_verified,
                EXISTS (
                    SELECT 1 FROM pg_constraint
                    WHERE conrelid = to_regclass('public.curriculum_subject_records')
                      AND contype = 'p'
                      AND pg_get_constraintdef(oid) = 'PRIMARY KEY ("SubjectId")'
                ) AS subject_primary_key_verified,
                to_regclass('public.ux_tutor_learner_pending_invitation') IS NOT NULL
                    AND to_regclass('public.ux_tutor_learner_active_assignment') IS NOT NULL
                    AND to_regclass('public.ux_classroom_participant') IS NOT NULL
                    AND to_regclass('public.ux_classroom_sessions_room') IS NOT NULL
                    AND to_regclass('public.ux_classroom_room_provisionings_room') IS NOT NULL
                    AS unique_indexes_verified,
                EXISTS (
                    SELECT 1 FROM pg_constraint
                    WHERE conrelid = to_regclass('public.classroom_sessions')
                      AND conname = 'ck_classroom_session_capacity'
                ) AS capacity_constraint_verified,
                to_regclass('public.idx_classroom_room_provisionings_retry') IS NOT NULL
                    AND EXISTS (
                        SELECT 1 FROM pg_constraint
                        WHERE conrelid = to_regclass('public.classroom_room_provisionings')
                          AND conname = 'ck_classroom_room_provisioning_capacity'
                    ) AS room_provisioning_schema_verified,
                EXISTS (
                    SELECT 1 FROM pg_attribute
                    WHERE attrelid = to_regclass('public.classroom_participants')
                      AND attname = 'RevokedAtUtc'
                      AND NOT attisdropped
                ) AND EXISTS (
                    SELECT 1 FROM pg_constraint
                    WHERE conrelid = to_regclass('public.livekit_webhook_events')
                      AND conname = 'ck_livekit_webhook_payload_hash'
                ) AND to_regclass('public.idx_livekit_webhook_attendance') IS NOT NULL
                    AND EXISTS (
                        SELECT 1 FROM pg_attribute
                        WHERE attrelid = to_regclass('public.classroom_sessions')
                          AND attname = 'TutorDisconnectedAtUtc'
                          AND NOT attisdropped
                    ) AND EXISTS (
                        SELECT 1 FROM pg_attribute
                        WHERE attrelid = to_regclass('public.classroom_participants')
                          AND attname = 'LastTokenExpiresAtUtc'
                          AND NOT attisdropped
                    )
                    AS revocation_and_evidence_schema_verified
            """;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            throw new InvalidOperationException("PostgreSQL schema verification returned no result.");
        }

        var checks = new[]
        {
            "required tables",
            "AspNetUsers primary key",
            "curriculum_subject_records.SubjectId primary key",
            "classroom unique indexes",
            "classroom capacity constraint",
            "room provisioning schema",
            "revocation and verified-evidence schema"
        };
        for (var index = 0; index < checks.Length; index++)
        {
            if (!reader.GetBoolean(index))
            {
                throw new InvalidOperationException($"PostgreSQL schema verification failed: {checks[index]}.");
            }
        }

        Console.WriteLine("[PASS] PostgreSQL has the expected migrated identity, curriculum, and classroom schema.");
    }

    private static async Task VerifyConcurrentInvitationAcceptanceAsync(
        string connectionString,
        CancellationToken cancellationToken)
    {
        await using var scenario = await Scenario.CreateAsync(connectionString, learnerCount: 1, cancellationToken);
        var invitation = await scenario.CreateInvitationAsync(scenario.LearnerIds[0], cancellationToken);

        var outcomes = await RunConcurrentlyAsync(
            () => scenario.AcceptInvitationAsync(invitation.InvitationId, scenario.LearnerIds[0], cancellationToken),
            () => scenario.AcceptInvitationAsync(invitation.InvitationId, scenario.LearnerIds[0], cancellationToken));

        var assignmentCount = await scenario.CountAssignmentsAsync(cancellationToken);
        Assert(
            outcomes.Count(status => status == StatusCodes.Status200OK) == 1 &&
            outcomes.Count(status => status == StatusCodes.Status409Conflict) == 1 &&
            assignmentCount == 1,
            "Concurrent acceptance creates exactly one assignment and rejects the replay.");
    }

    private static async Task VerifyCapacityAndDuplicateAdmissionsAsync(
        string connectionString,
        CancellationToken cancellationToken)
    {
        await using (var scenario = await Scenario.CreateAsync(connectionString, learnerCount: 2, cancellationToken))
        {
            foreach (var learnerId in scenario.LearnerIds)
            {
                await scenario.CreateAcceptedAssignmentAsync(learnerId, cancellationToken);
            }

            var session = await scenario.CreateLiveSessionAsync(capacity: 1, cancellationToken);
            var outcomes = await RunConcurrentlyAsync(
                () => scenario.AdmitAsync(scenario.LearnerIds[0], session.SessionId, cancellationToken),
                () => scenario.AdmitAsync(scenario.LearnerIds[1], session.SessionId, cancellationToken));
            var roster = await scenario.ReadRosterAsync(session.SessionId, cancellationToken);

            Assert(
                outcomes.Count(status => status == StatusCodes.Status200OK) == 1 &&
                outcomes.Count(status => status == StatusCodes.Status409Conflict) == 1 &&
                roster.ParticipantCount == 1 &&
                roster.AdmittedLearnerCount == 1,
                "Concurrent admissions cannot exceed PostgreSQL-enforced session capacity.");
        }

        await using (var scenario = await Scenario.CreateAsync(connectionString, learnerCount: 1, cancellationToken))
        {
            await scenario.CreateAcceptedAssignmentAsync(scenario.LearnerIds[0], cancellationToken);
            var session = await scenario.CreateLiveSessionAsync(capacity: 1, cancellationToken);
            var outcomes = await RunConcurrentlyAsync(
                () => scenario.AdmitAsync(scenario.LearnerIds[0], session.SessionId, cancellationToken),
                () => scenario.AdmitAsync(scenario.LearnerIds[0], session.SessionId, cancellationToken));
            var roster = await scenario.ReadRosterAsync(session.SessionId, cancellationToken);

            Assert(
                outcomes.All(status => status == StatusCodes.Status200OK) &&
                roster.ParticipantCount == 1 &&
                roster.AdmittedLearnerCount == 1 &&
                roster.TokenIssuanceCount == 2,
                "Duplicate admissions reuse the unique participant roster entry without consuming extra capacity.");
        }
    }

    private static async Task VerifyRevocationAdmissionSerializationAsync(
        string connectionString,
        CancellationToken cancellationToken)
    {
        await using var scenario = await Scenario.CreateAsync(connectionString, learnerCount: 1, cancellationToken);
        var assignmentId = await scenario.CreateAcceptedAssignmentAsync(scenario.LearnerIds[0], cancellationToken);
        var session = await scenario.CreateLiveSessionAsync(capacity: 2, cancellationToken);
        var appName = $"classroom-admission-lock-{Guid.NewGuid():N}";

        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await using (var revoke = new NpgsqlCommand(
            """
            UPDATE tutor_learner_assignments
            SET "Status" = 'REVOKED', "UpdatedAtUtc" = CURRENT_TIMESTAMP, "Revision" = "Revision" + 1
            WHERE "AssignmentId" = @assignmentId
            """,
            connection,
            transaction))
        {
            revoke.Parameters.AddWithValue("assignmentId", assignmentId);
            if (await revoke.ExecuteNonQueryAsync(cancellationToken) != 1)
            {
                throw new InvalidOperationException("Could not hold the test assignment revocation lock.");
            }
        }

        var admission = scenario.AdmitAsync(scenario.LearnerIds[0], session.SessionId, cancellationToken, appName);
        try
        {
            await WaitForAssignmentLockWaitAsync(connectionString, appName, cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            await admission;
            throw;
        }

        await transaction.CommitAsync(cancellationToken);
        var outcome = await ObserveAsync(() => admission);
        var roster = await scenario.ReadRosterAsync(session.SessionId, cancellationToken);
        Assert(
            outcome == StatusCodes.Status403Forbidden && roster.ParticipantCount == 0,
            "Admission waits for an in-flight revocation and cannot issue a token using the revoked assignment.");
    }

    private static async Task VerifyPersistedPostIssuanceRevocationAsync(
        string connectionString,
        CancellationToken cancellationToken)
    {
        await using var scenario = await Scenario.CreateAsync(connectionString, learnerCount: 1, cancellationToken);
        var learnerId = scenario.LearnerIds[0];
        var assignmentId = await scenario.CreateAcceptedAssignmentAsync(learnerId, cancellationToken);
        var session = await scenario.CreateLiveSessionAsync(capacity: 2, cancellationToken);
        await using var db = scenario.CreateDbContext("classroom-post-issuance-revocation");
        var service = scenario.CreateService(db);
        await service.AdmitParticipantAsync(learnerId, session.SessionId, cancellationToken);

        var assignment = await service.ChangeAssignmentStatusAsync(
            scenario.TutorId,
            isPlatformOwner: false,
            assignmentId,
            new UpdateTutorLearnerAssignmentRequest { Status = TutorLearnerAssignmentStatuses.Revoked },
            cancellationToken);
        var replayStatus = await ObserveAsync(() =>
            service.AdmitParticipantAsync(learnerId, session.SessionId, cancellationToken));
        var participant = await db.ClassroomParticipants.SingleAsync(
            item => item.SessionId == session.SessionId && item.UserId == learnerId,
            cancellationToken);
        var queuedRemoval = await db.OutboxEvents.AnyAsync(
            item => item.EventType == "classroom.livekit.revoke-participant" &&
                    item.PayloadJson.Contains(learnerId),
            cancellationToken);

        Assert(
            assignment.Status == TutorLearnerAssignmentStatuses.Revoked &&
            participant.RevokedAtUtc is not null &&
            queuedRemoval &&
            replayStatus == StatusCodes.Status403Forbidden,
            "PostgreSQL persists assignment revocation and participant removal atomically, then denies token replay.");
    }

    private static async Task VerifyVerifiedAttendanceWebhookAsync(
        string connectionString,
        CancellationToken cancellationToken)
    {
        await using var scenario = await Scenario.CreateAsync(connectionString, learnerCount: 1, cancellationToken);
        var session = await scenario.CreateLiveSessionAsync(capacity: 2, cancellationToken);
        await using var db = scenario.CreateDbContext("classroom-livekit-attendance");
        var workflow = scenario.CreateService(db);
        await workflow.AdmitParticipantAsync(scenario.TutorId, session.SessionId, cancellationToken);

        var sessionEntity = await db.ClassroomSessions.SingleAsync(
            item => item.SessionId == session.SessionId,
            cancellationToken);
        var startedAt = DateTimeOffset.FromUnixTimeSeconds(DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 30 * 60);
        var endedAt = startedAt.AddMinutes(30);
        sessionEntity.StartedAtUtc = startedAt;
        sessionEntity.EndedAtUtc = endedAt;
        sessionEntity.Status = ClassroomSessionStatuses.Ended;
        await db.SaveChangesAsync(cancellationToken);

        var liveKit = CreateTestLiveKitService();
        var receiver = new LiveKitWebhookService(
            db,
            liveKit,
            TimeProvider.System,
            NullLogger<LiveKitWebhookService>.Instance);
        var joined = CreateParticipantWebhook(
            sessionEntity.RoomName,
            scenario.TutorId,
            "participant_joined",
            startedAt,
            Guid.NewGuid());
        var joinedResult = await receiver.ReceiveAsync(
            joined,
            CreateWebhookAuthorization(joined),
            cancellationToken);
        var duplicateResult = await receiver.ReceiveAsync(
            joined,
            CreateWebhookAuthorization(joined),
            cancellationToken);
        var left = CreateParticipantWebhook(
            sessionEntity.RoomName,
            scenario.TutorId,
            "participant_left",
            endedAt,
            Guid.NewGuid());
        await receiver.ReceiveAsync(left, CreateWebhookAuthorization(left), cancellationToken);

        var attendance = await workflow.GetSessionAttendanceAsync(
            scenario.TutorId,
            session.SessionId,
            cancellationToken);
        var tutorAttendance = attendance.Participants.Single(item => item.UserId == scenario.TutorId);
        var evidenceCount = await db.LiveKitWebhookEvents.CountAsync(
            item => item.SessionId == session.SessionId && item.CountsTowardAttendance,
            cancellationToken);

        Assert(
            joinedResult.AttendanceEvidenceRecorded &&
            duplicateResult.Duplicate &&
            evidenceCount == 2 &&
            tutorAttendance.VerifiedConnectedSeconds == 30 * 60 &&
            tutorAttendance.MeetsTutorAttendanceThreshold == true,
            "PostgreSQL deduplicates signed LiveKit webhooks and derives the standard 30-minute tutor attendance threshold.");
    }

    private static async Task VerifyAuthoritativeAdmissionTokenAsync(
        string connectionString,
        CancellationToken cancellationToken)
    {
        await using var scenario = await Scenario.CreateAsync(connectionString, learnerCount: 1, cancellationToken);
        await scenario.CreateAcceptedAssignmentAsync(scenario.LearnerIds[0], cancellationToken);
        var session = await scenario.CreateLiveSessionAsync(capacity: 2, cancellationToken);
        var admission = await scenario.AdmitAsync(
            scenario.LearnerIds[0],
            session.SessionId,
            cancellationToken);
        using var payload = ReadTokenPayload(admission.Token);
        var video = payload.RootElement.GetProperty("video");
        var issuedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var expiresAt = payload.RootElement.GetProperty("exp").GetInt64();

        Assert(
            admission.Role == "learner" &&
            admission.RoomName == $"lamp_classroom_{session.SessionId:N}" &&
            payload.RootElement.GetProperty("sub").GetString() == scenario.LearnerIds[0] &&
            payload.RootElement.GetProperty("name").GetString() == scenario.LearnerIds[0] &&
            admission.ParticipantIdentity == scenario.LearnerIds[0] &&
            video.GetProperty("room").GetString() == admission.RoomName &&
            !video.GetProperty("canPublish").GetBoolean() &&
            !video.GetProperty("canPublishData").GetBoolean() &&
            expiresAt == admission.ExpiresAtUtc.ToUnixTimeSeconds() &&
            expiresAt > issuedAt &&
            expiresAt - issuedAt <= 5 * 60,
            "Admission token binds the authoritative learner and room, denies learner publishing, and expires promptly.");
    }

    private static async Task VerifyTutorAndLearnerClassroomQueriesAsync(
        string connectionString,
        CancellationToken cancellationToken)
    {
        await using var scenario = await Scenario.CreateAsync(connectionString, learnerCount: 1, cancellationToken);
        await scenario.CreateAcceptedAssignmentAsync(scenario.LearnerIds[0], cancellationToken);
        var scheduled = await scenario.CreateScheduledSessionAsync(capacity: 2, cancellationToken);

        await using var db = scenario.CreateDbContext("classroom-dashboard-query-verification");
        var service = scenario.CreateService(db);
        var eligibleSubjects = await service.GetTutorEligibleSubjectsAsync(
            scenario.TutorId,
            DateTime.UtcNow.Year,
            cancellationToken);
        var tutorSessions = await service.GetTutorSessionsAsync(scenario.TutorId, cancellationToken);
        var learnerSessions = await service.GetEligibleLearnerSessionsAsync(
            scenario.LearnerIds[0],
            cancellationToken);
        var assignments = await service.GetTutorAssignmentsAsync(scenario.TutorId, cancellationToken);
        var invitations = await service.GetTutorInvitationsAsync(scenario.TutorId, cancellationToken);

        Assert(
            eligibleSubjects.Any(subject => subject.SubjectId == scenario.SubjectId) &&
            tutorSessions.Any(session => session.SessionId == scheduled.SessionId) &&
            learnerSessions.Any(session => session.SessionId == scheduled.SessionId) &&
            assignments.Count == 1 &&
            invitations.Count == 1,
            "PostgreSQL-backed dashboard queries respect verified tutor subjects, learner enrolment, assignment, and persisted sessions.");

        await service.StartSessionAsync(scenario.TutorId, scheduled.SessionId, cancellationToken);
        await service.AdmitParticipantAsync(scenario.LearnerIds[0], scheduled.SessionId, cancellationToken);
        var participants = await service.GetSessionParticipantsAsync(
            scenario.TutorId,
            scheduled.SessionId,
            cancellationToken);
        Assert(
            participants.Count == 1 &&
            participants[0].UserId == scenario.LearnerIds[0] &&
            participants[0].Role == "LEARNER",
            "PostgreSQL participant query returns persisted admission records without claiming attendance.");
    }

    private static System.Text.Json.JsonDocument ReadTokenPayload(string token)
    {
        var parts = token.Split('.');
        if (parts.Length != 3)
        {
            throw new InvalidOperationException("LiveKit admission did not return a three-part JWT.");
        }

        var payload = Convert.FromBase64String(
            parts[1].Replace('-', '+').Replace('_', '/') + new string('=', (4 - parts[1].Length % 4) % 4));
        return System.Text.Json.JsonDocument.Parse(payload);
    }

    private static LiveKitService CreateTestLiveKitService() =>
        new(
            Microsoft.Extensions.Options.Options.Create(new LiveKitOptions
            {
                ApiKey = TestLiveKitKey,
                ApiSecret = TestLiveKitSecret,
                Url = "ws://localhost:7880"
            }),
            NullLogger<LiveKitService>.Instance,
            LiveKitTestHttpClient);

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
            room = new { sid = "RM_postgres_test", name = roomName },
            participant = new { sid = "PA_postgres_test", identity = participantIdentity }
        });

    private static string CreateWebhookAuthorization(ReadOnlySpan<byte> body)
    {
        var header = Base64UrlEncode(Encoding.UTF8.GetBytes("{\"alg\":\"HS256\",\"typ\":\"JWT\"}"));
        var payload = Base64UrlEncode(JsonSerializer.SerializeToUtf8Bytes(new
        {
            iss = TestLiveKitKey,
            nbf = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            exp = DateTimeOffset.UtcNow.AddMinutes(5).ToUnixTimeSeconds(),
            sha256 = Convert.ToHexString(SHA256.HashData(body)).ToLowerInvariant()
        }));
        var signingInput = $"{header}.{payload}";
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(TestLiveKitSecret));
        return $"Bearer {signingInput}.{Base64UrlEncode(hmac.ComputeHash(Encoding.UTF8.GetBytes(signingInput)))}";
    }

    private static string Base64UrlEncode(byte[] value) =>
        Convert.ToBase64String(value).Replace('+', '-').Replace('/', '_').TrimEnd('=');

    private static async Task WaitForAssignmentLockWaitAsync(
        string connectionString,
        string applicationName,
        CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        var deadline = DateTime.UtcNow.AddSeconds(15);
        while (DateTime.UtcNow < deadline)
        {
            await using var command = new NpgsqlCommand(
                """
                SELECT EXISTS (
                    SELECT 1
                    FROM pg_stat_activity
                    WHERE application_name = @applicationName
                      AND wait_event_type = 'Lock'
                      AND query ILIKE '%tutor_learner_assignments%'
                )
                """,
                connection);
            command.Parameters.AddWithValue("applicationName", applicationName);
            if ((bool)(await command.ExecuteScalarAsync(cancellationToken) ?? false))
            {
                return;
            }

            await Task.Delay(TimeSpan.FromMilliseconds(25), cancellationToken);
        }

        throw new TimeoutException("Admission did not wait on the concurrent assignment revocation lock.");
    }

    private static async Task VerifyConcurrentSessionTransitionsAsync(
        string connectionString,
        CancellationToken cancellationToken)
    {
        await using var scenario = await Scenario.CreateAsync(connectionString, learnerCount: 1, cancellationToken);
        var session = await scenario.CreateScheduledSessionAsync(capacity: 2, cancellationToken);
        var outcomes = await RunConcurrentlyAsync(
            () => scenario.StartSessionAsync(session.SessionId, cancellationToken),
            () => scenario.CancelSessionAsync(session.SessionId, cancellationToken));
        var status = await scenario.ReadSessionStatusAsync(session.SessionId, cancellationToken);

        Assert(
            outcomes.Count(code => code == StatusCodes.Status200OK) == 1 &&
            outcomes.Count(code => code == StatusCodes.Status409Conflict) == 1 &&
            status is ClassroomSessionStatuses.Live or ClassroomSessionStatuses.Cancelled,
            "Concurrent session start and cancellation serialize to one valid terminal transition.");
    }

    private static async Task VerifyTransactionRollbackAsync(
        string connectionString,
        CancellationToken cancellationToken)
    {
        await using var scenario = await Scenario.CreateAsync(connectionString, learnerCount: 1, cancellationToken);
        await using (var db = scenario.CreateDbContext("classroom-rollback-test", new FailAfterSaveChangesInterceptor()))
        {
            var service = scenario.CreateService(db);
            try
            {
                await service.CreateInvitationAsync(
                    scenario.TutorId,
                    scenario.CreateInvitationRequest(scenario.LearnerIds[0]),
                    cancellationToken);
            }
            catch (InvalidOperationException exception) when (
                exception.Message == FailAfterSaveChangesInterceptor.FailureMessage)
            {
                var invitations = await scenario.CountInvitationsAsync(cancellationToken);
                var auditEvents = await scenario.CountInvitationCreateAuditsAsync(cancellationToken);
                Assert(
                    invitations == 0 && auditEvents == 0,
                    "A failure after PostgreSQL writes rolls back the invitation and its audit event together.");
                return;
            }
        }

        throw new InvalidOperationException("The injected post-save failure did not occur.");
    }

    private static async Task<int[]> RunConcurrentlyAsync(params Func<Task>[] operations)
    {
        using var barrier = new Barrier(operations.Length);
        var tasks = operations.Select(operation => Task.Run(async () =>
        {
            if (!barrier.SignalAndWait(TimeSpan.FromSeconds(15)))
            {
                throw new TimeoutException("Concurrent PostgreSQL test operations did not reach the start barrier.");
            }

            return await ObserveAsync(operation);
        })).ToArray();

        return await Task.WhenAll(tasks);
    }

    private static async Task<int> ObserveAsync(Func<Task> operation)
    {
        try
        {
            await operation();
            return StatusCodes.Status200OK;
        }
        catch (ClassroomWorkflowException exception)
        {
            return exception.StatusCode;
        }
    }

    private static LampDbContext CreateDbContext(
        string connectionString,
        string applicationName,
        IInterceptor? interceptor = null)
    {
        var connection = new NpgsqlConnectionStringBuilder(connectionString)
        {
            ApplicationName = applicationName,
            CommandTimeout = 30
        };
        var builder = new DbContextOptionsBuilder<LampDbContext>()
            .UseNpgsql(connection.ConnectionString, postgres => postgres.EnableRetryOnFailure(3));
        if (interceptor is not null)
        {
            builder.AddInterceptors(interceptor);
        }

        return new LampDbContext(builder.Options);
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }

        Console.WriteLine($"[PASS] {message}");
    }

    private sealed class FailAfterSaveChangesInterceptor : SaveChangesInterceptor
    {
        public const string FailureMessage = "Injected failure after PostgreSQL SaveChanges.";

        public override ValueTask<int> SavedChangesAsync(
            SaveChangesCompletedEventData eventData,
            int result,
            CancellationToken cancellationToken = default) =>
            ValueTask.FromException<int>(new InvalidOperationException(FailureMessage));
    }

    private sealed class Scenario : IAsyncDisposable
    {
        private readonly string _connectionString;
        private readonly ConcurrentBag<string> _userIds = [];

        public string TutorId { get; } = $"ci-tutor-{Guid.NewGuid():N}";
        public string SubjectId { get; } = $"classroom.integration.{Guid.NewGuid():N}";
        public string[] LearnerIds { get; }

        private Scenario(string connectionString, int learnerCount)
        {
            _connectionString = connectionString;
            LearnerIds = Enumerable.Range(0, learnerCount)
                .Select(index => $"ci-learner-{index}-{Guid.NewGuid():N}")
                .ToArray();
            _userIds.Add(TutorId);
            foreach (var learnerId in LearnerIds)
            {
                _userIds.Add(learnerId);
            }
        }

        public static async Task<Scenario> CreateAsync(
            string connectionString,
            int learnerCount,
            CancellationToken cancellationToken)
        {
            var scenario = new Scenario(connectionString, learnerCount);
            await scenario.SeedAsync(cancellationToken);
            return scenario;
        }

        public async Task SeedAsync(CancellationToken cancellationToken)
        {
            await using var db = ClassroomPostgresIntegrationTests.CreateDbContext(
                _connectionString,
                $"classroom-seed-{Guid.NewGuid():N}");
            var now = DateTime.UtcNow;
            var subject = new CurriculumSubjectRecordEntity
            {
                SubjectId = SubjectId,
                CanonicalSubjectId = SubjectId,
                Country = "ZA",
                EducationSystem = "South Africa",
                Curriculum = "CAPS",
                CurriculumVersion = "integration-test-v1",
                PolicyVersion = "integration-test-policy",
                Grade = 9,
                Phase = "Senior",
                SubjectName = "Mathematics",
                Category = "Core",
                Classification = "PRESCRIBED",
                SelectionGroup = "core",
                IsSelectable = true,
                SourceAuthority = "integration test",
                SourceDocument = "integration test fixture",
                SourceUrl = "https://example.test",
                VerificationStatus = "VERIFIED",
                ApprovedForSelection = true
            };
            var users = new[] { TutorId }.Concat(LearnerIds).Select(id => new LampUser
            {
                Id = id,
                UserName = id,
                NormalizedUserName = id.ToUpperInvariant(),
                Email = $"{id}@example.test",
                NormalizedEmail = $"{id}@EXAMPLE.TEST",
                DisplayName = id
            });
            db.Users.AddRange(users);
            db.Set<CurriculumCanonicalSubjectEntity>().Add(new CurriculumCanonicalSubjectEntity
            {
                CanonicalSubjectId = SubjectId,
                DisplayName = "Mathematics",
                Description = "Synthetic classroom integration subject.",
                VerificationStatus = "VERIFIED",
                ApprovedForCrossFrameworkEquivalence = false
            });
            db.CurriculumSubjectRecords.Add(subject);
            db.TutorApplications.Add(new TutorApplicationEntity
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

            foreach (var learnerId in new[] { TutorId }.Concat(LearnerIds))
            {
                var isTutor = learnerId == TutorId;
                db.UserRoleAssignments.Add(new UserRoleAssignmentEntity
                {
                    UserId = learnerId,
                    RoleId = IdentityCatalog.RoleIdFor(isTutor ? PlatformRoleCodes.Tutor : PlatformRoleCodes.Learner),
                    Status = IdentityStatusCodes.Active,
                    EffectiveAtUtc = now.AddDays(-1)
                });
            }

            var effectiveFrom = DateOnly.FromDateTime(now).AddDays(-1);
            db.LearnerSubjectEnrollments.AddRange(LearnerIds.Select(learnerId =>
                new LearnerSubjectEnrollmentEntity
                {
                    LearnerId = learnerId,
                    SubjectId = SubjectId,
                    AcademicYear = DateTime.UtcNow.Year,
                    Status = "ACTIVE",
                    EffectiveFrom = effectiveFrom
                }));
            await db.SaveChangesAsync(cancellationToken);
        }

        public CreateTutorLearnerInvitationRequest CreateInvitationRequest(string learnerId) => new()
        {
            LearnerId = learnerId,
            SubjectId = SubjectId,
            AcademicYear = DateTime.UtcNow.Year
        };

        public async Task<TutorLearnerInvitationResponse> CreateInvitationAsync(
            string learnerId,
            CancellationToken cancellationToken) =>
            await WithServiceAsync(
                service => service.CreateInvitationAsync(TutorId, CreateInvitationRequest(learnerId), cancellationToken));

        public async Task<Guid> CreateAcceptedAssignmentAsync(
            string learnerId,
            CancellationToken cancellationToken)
        {
            var invitation = await CreateInvitationAsync(learnerId, cancellationToken);
            var accepted = await AcceptInvitationAsync(invitation.InvitationId, learnerId, cancellationToken);
            return accepted.AssignmentId
                ?? throw new InvalidOperationException("Acceptance did not create a durable assignment.");
        }

        public async Task<TutorLearnerInvitationResponse> AcceptInvitationAsync(
            Guid invitationId,
            string learnerId,
            CancellationToken cancellationToken) =>
            await WithServiceAsync(service =>
                service.RespondToInvitationAsync(learnerId, invitationId, accept: true, cancellationToken));

        public async Task<ClassroomSessionResponse> CreateScheduledSessionAsync(
            int capacity,
            CancellationToken cancellationToken)
        {
            var response = await WithServiceAsync(service => service.CreateSessionAsync(
                TutorId,
                new CreateClassroomSessionRequest
                {
                    Title = "PostgreSQL concurrency test",
                    SubjectId = SubjectId,
                    AcademicYear = DateTime.UtcNow.Year,
                    StartsAtUtc = DateTimeOffset.UtcNow.AddMinutes(5),
                    DurationMinutes = 60,
                    MaxLearners = capacity
                },
                cancellationToken));
            return response;
        }

        public async Task<ClassroomSessionResponse> CreateLiveSessionAsync(
            int capacity,
            CancellationToken cancellationToken)
        {
            var session = await CreateScheduledSessionAsync(capacity, cancellationToken);
            return await StartSessionAsync(session.SessionId, cancellationToken);
        }

        public async Task<ClassroomSessionResponse> StartSessionAsync(
            Guid sessionId,
            CancellationToken cancellationToken) =>
            await WithServiceAsync(service => service.StartSessionAsync(TutorId, sessionId, cancellationToken));

        public async Task<ClassroomSessionResponse> CancelSessionAsync(
            Guid sessionId,
            CancellationToken cancellationToken) =>
            await WithServiceAsync(service => service.CancelSessionAsync(TutorId, sessionId, cancellationToken));

        public Task<LiveKitAdmissionResponse> AdmitAsync(
            string learnerId,
            Guid sessionId,
            CancellationToken cancellationToken,
            string? applicationName = null) =>
            WithServiceAsync(
                service => service.AdmitParticipantAsync(learnerId, sessionId, cancellationToken),
                applicationName);

        public async Task<int> CountAssignmentsAsync(CancellationToken cancellationToken)
        {
            await using var db = ClassroomPostgresIntegrationTests.CreateDbContext(
                _connectionString,
                $"classroom-count-{Guid.NewGuid():N}");
            return await db.TutorLearnerAssignments.CountAsync(
                assignment => assignment.TutorId == TutorId,
                cancellationToken);
        }

        public async Task<int> CountInvitationsAsync(CancellationToken cancellationToken)
        {
            await using var db = ClassroomPostgresIntegrationTests.CreateDbContext(
                _connectionString,
                $"classroom-count-{Guid.NewGuid():N}");
            return await db.TutorLearnerInvitations.CountAsync(
                invitation => invitation.TutorId == TutorId,
                cancellationToken);
        }

        public async Task<int> CountInvitationCreateAuditsAsync(CancellationToken cancellationToken)
        {
            await using var db = ClassroomPostgresIntegrationTests.CreateDbContext(
                _connectionString,
                $"classroom-count-{Guid.NewGuid():N}");
            return await db.SecurityAuditEvents.CountAsync(
                audit => audit.ActorUserId == TutorId && audit.Action == "classroom.invitation.create",
                cancellationToken);
        }

        public async Task<(int ParticipantCount, int AdmittedLearnerCount, int TokenIssuanceCount)> ReadRosterAsync(
            Guid sessionId,
            CancellationToken cancellationToken)
        {
            await using var db = ClassroomPostgresIntegrationTests.CreateDbContext(
                _connectionString,
                $"classroom-roster-{Guid.NewGuid():N}");
            var participants = await db.ClassroomParticipants
                .Where(participant => participant.SessionId == sessionId)
                .ToListAsync(cancellationToken);
            var session = await db.ClassroomSessions.SingleAsync(item => item.SessionId == sessionId, cancellationToken);
            return (
                participants.Count,
                session.AdmittedLearnerCount,
                participants.Sum(participant => participant.TokenIssuanceCount));
        }

        public async Task<string> ReadSessionStatusAsync(Guid sessionId, CancellationToken cancellationToken)
        {
            await using var db = ClassroomPostgresIntegrationTests.CreateDbContext(
                _connectionString,
                $"classroom-status-{Guid.NewGuid():N}");
            return await db.ClassroomSessions
                .Where(session => session.SessionId == sessionId)
                .Select(session => session.Status)
                .SingleAsync(cancellationToken);
        }

        public LampDbContext CreateDbContext(string applicationName, IInterceptor? interceptor = null) =>
            ClassroomPostgresIntegrationTests.CreateDbContext(_connectionString, applicationName, interceptor);

        public ClassroomWorkflowService CreateService(LampDbContext db)
        {
            var liveKit = new LiveKitService(
                Microsoft.Extensions.Options.Options.Create(new LiveKitOptions
                {
                    ApiKey = "integration-test-key",
                    ApiSecret = "integration-test-secret-with-at-least-32-characters",
                    Url = "ws://localhost:7880"
                }),
                NullLogger<LiveKitService>.Instance,
                LiveKitTestHttpClient);
            return new ClassroomWorkflowService(
                db,
                liveKit,
                TimeProvider.System,
                new HttpContextAccessor(),
                NullLogger<ClassroomWorkflowService>.Instance);
        }

        private async Task<T> WithServiceAsync<T>(
            Func<ClassroomWorkflowService, Task<T>> operation,
            string? applicationName = null)
        {
            await using var db = CreateDbContext(applicationName ?? $"classroom-operation-{Guid.NewGuid():N}");
            return await operation(CreateService(db));
        }

        public async ValueTask DisposeAsync()
        {
            await using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync();
            var cleanupStatements = new[]
            {
                """
                DELETE FROM livekit_webhook_events
                WHERE "SessionId" IN (SELECT "SessionId" FROM classroom_sessions WHERE "TutorId" = @tutor)
                """,
                """
                DELETE FROM platform_outbox_events
                WHERE "AggregateId" IN (
                    SELECT 'classroom:' || replace("SessionId"::text, '-', '')
                    FROM classroom_sessions WHERE "TutorId" = @tutor
                )
                """,
                """
                DELETE FROM classroom_room_provisionings
                WHERE "SessionId" IN (SELECT "SessionId" FROM classroom_sessions WHERE "TutorId" = @tutor)
                """,
                """
                DELETE FROM classroom_participants
                WHERE "UserId" = ANY(@users)
                OR "SessionId" IN (SELECT "SessionId" FROM classroom_sessions WHERE "TutorId" = @tutor)
                """,
                "DELETE FROM tutor_learner_assignments WHERE \"TutorId\" = @tutor OR \"LearnerId\" = ANY(@users)",
                "DELETE FROM tutor_learner_invitations WHERE \"TutorId\" = @tutor OR \"LearnerId\" = ANY(@users)",
                "DELETE FROM classroom_sessions WHERE \"TutorId\" = @tutor",
                "DELETE FROM security_audit_events WHERE \"ActorUserId\" = ANY(@users) OR \"TargetUserId\" = ANY(@users)",
                "DELETE FROM learner_subject_enrollments WHERE \"LearnerId\" = ANY(@users)",
                "DELETE FROM tutor_applications WHERE \"UserId\" = @tutor",
                "DELETE FROM user_role_assignments WHERE \"UserId\" = ANY(@users)",
                "DELETE FROM \"AspNetUsers\" WHERE \"Id\" = ANY(@users)",
                "DELETE FROM curriculum_subject_records WHERE \"SubjectId\" = @subject",
                "DELETE FROM curriculum_canonical_subjects WHERE \"CanonicalSubjectId\" = @subject"
            };

            foreach (var sql in cleanupStatements)
            {
                await using var command = new NpgsqlCommand(sql, connection);
                if (sql.Contains("@users", StringComparison.Ordinal))
                {
                    command.Parameters.AddWithValue("users", _userIds.ToArray());
                }
                if (sql.Contains("@tutor", StringComparison.Ordinal))
                {
                    command.Parameters.AddWithValue("tutor", TutorId);
                }
                if (sql.Contains("@subject", StringComparison.Ordinal))
                {
                    command.Parameters.AddWithValue("subject", SubjectId);
                }

                await command.ExecuteNonQueryAsync();
            }
        }
    }
}
