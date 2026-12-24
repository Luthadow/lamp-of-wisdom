using System.Text.Json;

namespace LampOfWisdom.Backend.Services;

public sealed class LiveKitParticipantRevocationEventConsumer : IPlatformEventConsumer
{
    private readonly ILiveKitService _liveKit;

    public LiveKitParticipantRevocationEventConsumer(ILiveKitService liveKit)
    {
        _liveKit = liveKit;
    }

    public string ConsumerName => "livekit-classroom-participant-revocation";
    public string EventType => "classroom.livekit.revoke-participant";
    public PlatformEventConsumerMode Mode => PlatformEventConsumerMode.ExternalIdempotent;

    public async Task HandleAsync(PlatformEventEnvelope message, CancellationToken cancellationToken)
    {
        using var payload = JsonDocument.Parse(message.PayloadJson);
        var root = payload.RootElement;
        var roomName = GetRequiredString(root, "roomName");
        var identity = GetRequiredString(root, "participantIdentity");
        var result = await _liveKit.RevokeParticipantTokenAsync(roomName, identity, cancellationToken);
        if (!result.Success)
        {
            throw new InvalidOperationException($"LiveKit participant revocation failed: {result.Details}");
        }
    }

    private static string GetRequiredString(JsonElement root, string name)
    {
        if (!root.TryGetProperty(name, out var value) ||
            value.ValueKind != JsonValueKind.String ||
            string.IsNullOrWhiteSpace(value.GetString()))
        {
            throw new InvalidOperationException($"The classroom revocation event is missing '{name}'.");
        }

        return value.GetString()!;
    }
}

public sealed class LiveKitClassroomCloseEventConsumer : IPlatformEventConsumer
{
    private readonly ILiveKitService _liveKit;

    public LiveKitClassroomCloseEventConsumer(ILiveKitService liveKit)
    {
        _liveKit = liveKit;
    }

    public string ConsumerName => "livekit-classroom-room-close";
    public string EventType => "classroom.livekit.close-room";
    public PlatformEventConsumerMode Mode => PlatformEventConsumerMode.ExternalIdempotent;

    public async Task HandleAsync(PlatformEventEnvelope message, CancellationToken cancellationToken)
    {
        using var payload = JsonDocument.Parse(message.PayloadJson);
        var root = payload.RootElement;
        var roomName = GetRequiredString(root, "roomName");
        if (!root.TryGetProperty("participantIdentities", out var identities) ||
            identities.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidOperationException("The classroom close event is missing participant identities.");
        }

        foreach (var identityElement in identities.EnumerateArray())
        {
            if (identityElement.ValueKind != JsonValueKind.String ||
                string.IsNullOrWhiteSpace(identityElement.GetString()))
            {
                throw new InvalidOperationException("The classroom close event contains an invalid participant identity.");
            }

            var removal = await _liveKit.RevokeParticipantTokenAsync(
                roomName,
                identityElement.GetString()!,
                cancellationToken);
            if (!removal.Success)
            {
                throw new InvalidOperationException($"LiveKit participant revocation failed: {removal.Details}");
            }
        }

        var close = await _liveKit.CloseRoomAsync(roomName, cancellationToken);
        if (!close.Success)
        {
            throw new InvalidOperationException($"LiveKit room closure failed: {close.Details}");
        }
    }

    private static string GetRequiredString(JsonElement root, string name)
    {
        if (!root.TryGetProperty(name, out var value) ||
            value.ValueKind != JsonValueKind.String ||
            string.IsNullOrWhiteSpace(value.GetString()))
        {
            throw new InvalidOperationException($"The classroom close event is missing '{name}'.");
        }

        return value.GetString()!;
    }
}
