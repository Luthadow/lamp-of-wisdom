using LampOfWisdom.Backend.Models;

namespace LampOfWisdom.Backend.Services;

public interface IClassroomOrchestratorService
{
    ClassroomSessionRecord GetOrCreateSession(string sessionId, string title, string subject, string tutorId, string tutorName);
    LiveKitAdmissionResult AdmitParticipant(ClassroomAdmitRequestDto request);
    IEnumerable<ClassroomSessionRecord> GetActiveSessions();
}
