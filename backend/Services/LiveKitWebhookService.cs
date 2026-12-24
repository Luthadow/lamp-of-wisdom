using System.Security.Cryptography;
using System.Text.Json;
using LampOfWisdom.Backend.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace LampOfWisdom.Backend.Services;

public sealed record LiveKitWebhookResult(bool Duplicate, bool AttendanceEvidenceRecorded);

public sealed class LiveKitWebhookException : Exception
{
    public LiveKitWebhookException(int statusCode, string title, string detail)
        : base(detail)
    {
        StatusCode = statusCode;
        Title = title;
    }

    public int StatusCode { get; }
    public string Title { get; }
}

public interface ILiveKitWebhookService
{
    Task<LiveKitWebhookResult> ReceiveAsync(
        ReadOnlyMemory<byte> rawBody,
        string authorizationHeader,
        CancellationToken cancellationToken);
}

public sealed class LiveKitWebhookService : ILiveKitWebhookService
{
    private static readonly HashSet<string> SupportedEvents = new(StringComparer.Ordinal)
    {
        "room_started",
        "room_finished",
        "participant_joined",
        "participant_left",
        "participant_connection_aborted"
    };

    private const string RevokeParticipantEventType = "classroom.livekit.revoke-participant";
    private readonly LampDbContext _db;
    private readonly ILiveKitService _liveKit;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<LiveKitWebhookService> _logger;

    public LiveKitWebhookService(
        LampDbContext db,
        ILiveKitService liveKit,
        TimeProvider timeProvider,
        ILogger<LiveKitWebhookService> logger)
    {
        _db = db;
        _liveKit = liveKit;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    public async Task<LiveKitWebhookResult> ReceiveAsync(
        ReadOnlyMemory<byte> rawBody,
        string authorizationHeader,
        CancellationToken cancellationToken)
    {
        if (!_liveKit.VerifyWebhookSignature(rawBody.Span, authorizationHeader))
        {
            throw new LiveKitWebhookException(
                StatusCodes.Status401Unauthorized,
                "Invalid LiveKit webhook signature",
                "The webhook signature, issuer, expiry, or raw-body digest could not be verified.");
        }

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(rawBody);
        }
        catch (JsonException exception)
        {
            throw new LiveKitWebhookException(
                StatusCodes.Status400BadRequest,
                "Invalid LiveKit webhook payload",
                $"The signed webhook body is not valid JSON: {exception.Message}");
        }

        using (document)
        {
            var root = document.RootElement;
            var eventType = GetRequiredString(root, "event");
            if (!SupportedEvents.Contains(eventType))
            {
                return new LiveKitWebhookResult(Duplicate: false, AttendanceEvidenceRecorded: false);
            }

            var eventIdText = GetRequiredString(root, "id");
            if (!Guid.TryParse(eventIdText, out var parsedEventId))
            {
                throw new LiveKitWebhookException(
                    StatusCodes.Status400BadRequest,
                    "Invalid LiveKit webhook event ID",
                    "LiveKit event IDs must be UUIDs.");
            }

            if (!root.TryGetProperty("createdAt", out var createdAt) ||
                !createdAt.TryGetInt64(out var createdAtUnix))
            {
                throw new LiveKitWebhookException(
                    StatusCodes.Status400BadRequest,
                    "Invalid LiveKit webhook timestamp",
                    "The event must include a UNIX-seconds createdAt value.");
            }

            DateTimeOffset eventCreatedAtUtc;
            try
            {
                eventCreatedAtUtc = DateTimeOffset.FromUnixTimeSeconds(createdAtUnix);
            }
            catch (ArgumentOutOfRangeException exception)
            {
                throw new LiveKitWebhookException(
                    StatusCodes.Status400BadRequest,
                    "Invalid LiveKit webhook timestamp",
                    exception.Message);
            }

            if (!root.TryGetProperty("room", out var room))
            {
                throw new LiveKitWebhookException(
                    StatusCodes.Status400BadRequest,
                    "Invalid LiveKit webhook payload",
                    "The event does not identify its room.");
            }

            var roomName = GetRequiredString(room, "name");
            var roomSid = GetOptionalString(room, "sid");
            var receivedAtUtc = _timeProvider.GetUtcNow();
            if (eventCreatedAtUtc > receivedAtUtc.AddMinutes(2))
            {
                throw new LiveKitWebhookException(
                    StatusCodes.Status400BadRequest,
                    "Invalid LiveKit webhook timestamp",
                    "The event timestamp is too far ahead of the receiving server clock.");
            }

            var participant = root.TryGetProperty("participant", out var participantElement)
                ? participantElement
                : default;
            var participantIdentity = participant.ValueKind == JsonValueKind.Object
                ? GetOptionalString(participant, "identity")
                : null;
            var participantSid = participant.ValueKind == JsonValueKind.Object
                ? GetOptionalString(participant, "sid")
                : null;
            if (eventType.StartsWith("participant_", StringComparison.Ordinal) &&
                string.IsNullOrWhiteSpace(participantIdentity))
            {
                throw new LiveKitWebhookException(
                    StatusCodes.Status400BadRequest,
                    "Invalid LiveKit webhook payload",
                    "Participant events must identify the participant.");
            }

            var session = await _db.ClassroomSessions
                .SingleOrDefaultAsync(item => item.RoomName == roomName, cancellationToken);
            if (session is null)
            {
                _logger.LogWarning("Ignored signed LiveKit event {EventId} for an unknown room.", parsedEventId);
                return new LiveKitWebhookResult(Duplicate: false, AttendanceEvidenceRecorded: false);
            }

            if (await _db.LiveKitWebhookEvents.AnyAsync(
                    item => item.EventId == parsedEventId.ToString("D"),
                    cancellationToken))
            {
                return new LiveKitWebhookResult(Duplicate: true, AttendanceEvidenceRecorded: false);
            }

            var admittedParticipant = participantIdentity is null
                ? null
                : await _db.ClassroomParticipants.SingleOrDefaultAsync(
                    item => item.SessionId == session.SessionId && item.UserId == participantIdentity,
                    cancellationToken);
            var countsTowardAttendance = IsAttendanceEvidence(
                eventType,
                eventCreatedAtUtc,
                session,
                admittedParticipant);
            string? ignoredReason = null;
            if (eventType is "participant_joined" or "participant_left" &&
                !countsTowardAttendance)
            {
                ignoredReason = admittedParticipant is null
                    ? "No persisted classroom admission matches this identity."
                    : "The server event is outside an authorised classroom attendance interval.";
            }

            _db.LiveKitWebhookEvents.Add(new LiveKitWebhookEventEntity
            {
                EventId = parsedEventId.ToString("D"),
                SessionId = session.SessionId,
                EventType = eventType,
                RoomName = roomName,
                RoomSid = roomSid,
                ParticipantIdentity = participantIdentity,
                ParticipantSid = participantSid,
                ParticipantRole = admittedParticipant?.Role,
                EventCreatedAtUtc = eventCreatedAtUtc,
                ReceivedAtUtc = receivedAtUtc,
                PayloadSha256 = Convert.ToHexString(SHA256.HashData(rawBody.Span)).ToLowerInvariant(),
                CountsTowardAttendance = countsTowardAttendance,
                IgnoredReason = ignoredReason
            });

            var participantNeedsRemoval =
                eventType == "participant_joined" &&
                (admittedParticipant is null ||
                 admittedParticipant.LastTokenExpiresAtUtc is null ||
                 eventCreatedAtUtc > admittedParticipant.LastTokenExpiresAtUtc.Value.AddSeconds(30) ||
                 admittedParticipant.RevokedAtUtc is { } revokedAt &&
                 eventCreatedAtUtc.AddSeconds(1) >= revokedAt ||
                 session.Status is ClassroomSessionStatuses.Ended or ClassroomSessionStatuses.Cancelled);
            if (participantNeedsRemoval && participantIdentity is not null)
            {
                EnqueueParticipantRevocation(
                    session,
                    participantIdentity,
                    receivedAtUtc,
                    parsedEventId.ToString("N"));
            }

            try
            {
                await _db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException exception) when (IsDuplicateWebhookEvent(exception))
            {
                _db.ChangeTracker.Clear();
                if (await _db.LiveKitWebhookEvents.AnyAsync(
                        item => item.EventId == parsedEventId.ToString("D"),
                        cancellationToken))
                {
                    return new LiveKitWebhookResult(Duplicate: true, AttendanceEvidenceRecorded: false);
                }

                throw;
            }

            return new LiveKitWebhookResult(
                Duplicate: false,
                AttendanceEvidenceRecorded: countsTowardAttendance);
        }
    }

    private static bool IsAttendanceEvidence(
        string eventType,
        DateTimeOffset eventCreatedAtUtc,
        ClassroomSessionEntity session,
        ClassroomParticipantEntity? participant)
    {
        if (participant is null || session.StartedAtUtc is null)
        {
            return false;
        }

        if (eventType == "participant_left")
        {
            return eventCreatedAtUtc >= session.StartedAtUtc.Value;
        }

        if (eventType != "participant_joined")
        {
            return false;
        }

        var scheduledEnd = session.StartedAtUtc.Value.AddMinutes(session.DurationMinutes);
        var end = session.EndedAtUtc is { } endedAt && endedAt < scheduledEnd
            ? endedAt
            : scheduledEnd;
        return eventCreatedAtUtc >= session.StartedAtUtc.Value &&
               eventCreatedAtUtc.AddSeconds(1) <= end &&
               participant.LastTokenExpiresAtUtc is { } tokenExpiresAt &&
               eventCreatedAtUtc <= tokenExpiresAt.AddSeconds(30) &&
               (participant.RevokedAtUtc is null ||
                eventCreatedAtUtc.AddSeconds(1) < participant.RevokedAtUtc.Value);
    }

    private void EnqueueParticipantRevocation(
        ClassroomSessionEntity session,
        string identity,
        DateTimeOffset now,
        string correlationId)
    {
        _db.OutboxEvents.Add(new OutboxEventEntity
        {
            EventId = Guid.NewGuid().ToString("N"),
            EventType = RevokeParticipantEventType,
            CorrelationId = correlationId,
            AggregateId = $"classroom:{session.SessionId:N}",
            PayloadJson = JsonSerializer.Serialize(new
            {
                sessionId = session.SessionId,
                roomName = session.RoomName,
                participantIdentity = identity
            }),
            Status = OutboxEventStatuses.Pending,
            CreatedAtUtc = now.UtcDateTime,
            NextAttemptAtUtc = now.UtcDateTime
        });
    }

    private static string GetRequiredString(JsonElement value, string propertyName)
    {
        var result = GetOptionalString(value, propertyName);
        return result ?? throw new LiveKitWebhookException(
            StatusCodes.Status400BadRequest,
            "Invalid LiveKit webhook payload",
            $"The event is missing the required '{propertyName}' value.");
    }

    private static string? GetOptionalString(JsonElement value, string propertyName) =>
        value.ValueKind == JsonValueKind.Object &&
        value.TryGetProperty(propertyName, out var property) &&
        property.ValueKind == JsonValueKind.String
            ? property.GetString()
            : null;

    private static bool IsDuplicateWebhookEvent(DbUpdateException exception) =>
        exception.InnerException is PostgresException postgresException &&
        postgresException.SqlState == PostgresErrorCodes.UniqueViolation &&
        postgresException.ConstraintName == "PK_livekit_webhook_events";
}
