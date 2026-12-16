using LampOfWisdom.Backend.Models;
using LampOfWisdom.Backend.Options;

namespace LampOfWisdom.Backend.Services;

public interface ILiveKitService
{
    LiveKitRedactedSummary GetRedactedSummary();
    LiveKitAdmissionResult GenerateParticipantToken(string roomName, string userId, string userName, string role, bool isPublisher);
    bool VerifyTokenStructure(string token);
    Task<(bool Success, string Details)> TestLiveKitCloudServerConnectivityAsync();
}
