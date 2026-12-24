using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;

namespace LampOfWisdom.Backend.Services;

public interface ILiveKitService
{
    LiveKitRedactedSummary GetRedactedSummary();
    LiveKitAdmissionResult GenerateParticipantToken(string roomName, string userId, string userName, string role, bool isPublisher);
    bool VerifyTokenStructure(string token);
    bool VerifyWebhookSignature(ReadOnlySpan<byte> rawBody, string authorizationHeader);
    Task<LiveKitOperationResult> CreateRoomAsync(
        string roomName,
        int maxParticipants,
        int emptyTimeoutSeconds,
        CancellationToken cancellationToken);
    Task<LiveKitRoomQueryResult> GetRoomAsync(string roomName, CancellationToken cancellationToken);
    Task<LiveKitParticipantListResult> ListParticipantsAsync(
        string roomName,
        CancellationToken cancellationToken);
    Task<LiveKitOperationResult> RevokeParticipantTokenAsync(
        string roomName,
        string participantIdentity,
        CancellationToken cancellationToken);
    Task<LiveKitOperationResult> CloseRoomAsync(string roomName, CancellationToken cancellationToken);
    Task<(bool Success, string Details)> TestLiveKitCloudServerConnectivityAsync();
}

public sealed record LiveKitOperationResult(
    bool Success,
    bool TokenRevocationSupported,
    string Details);

public sealed record LiveKitRoomSnapshot(
    string Name,
    string? Sid,
    int MaxParticipants,
    int NumParticipants);

public sealed record LiveKitRoomQueryResult(
    bool Success,
    LiveKitRoomSnapshot? Room,
    string Details);

public sealed record LiveKitParticipantSnapshot(string Identity, string? Sid);

public sealed record LiveKitParticipantListResult(
    bool Success,
    IReadOnlyList<LiveKitParticipantSnapshot> Participants,
    string Details);
