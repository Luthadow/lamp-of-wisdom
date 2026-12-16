using LampOfWisdom.Backend.Models;

namespace LampOfWisdom.Backend.Services;

public class ClassroomOrchestratorService : IClassroomOrchestratorService
{
    private readonly ILiveKitService _liveKitService;
    private readonly ILogger<ClassroomOrchestratorService> _logger;

    private static readonly Dictionary<string, ClassroomSessionRecord> _sessions = new();
    private static readonly Dictionary<string, List<ClassroomAdmitRequestDto>> _participants = new();

    public ClassroomOrchestratorService(ILiveKitService liveKitService, ILogger<ClassroomOrchestratorService> logger)
    {
        _liveKitService = liveKitService;
        _logger = logger;
    }

    public ClassroomSessionRecord GetOrCreateSession(string sessionId, string title, string subject, string tutorId, string tutorName)
    {
        lock (_sessions)
        {
            if (!_sessions.TryGetValue(sessionId, out var session))
            {
                session = new ClassroomSessionRecord
                {
                    SessionId = sessionId,
                    Title = title,
                    Subject = subject,
                    TutorId = tutorId,
                    TutorName = tutorName,
                    Status = "live",
                    EnrolledCount = 0,
                    MaxCapacity = 400, // 400 Learners Max Cap
                    RoomName = $"nkanyezi_room_{sessionId}",
                    StartedAtUtc = DateTime.UtcNow
                };
                _sessions[sessionId] = session;
                _participants[sessionId] = new List<ClassroomAdmitRequestDto>();
            }
            return session;
        }
    }

    public LiveKitAdmissionResult AdmitParticipant(ClassroomAdmitRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.SessionId) || string.IsNullOrWhiteSpace(request.UserId))
        {
            return new LiveKitAdmissionResult
            {
                Success = false,
                Error = "Invalid sessionId or userId."
            };
        }

        lock (_sessions)
        {
            var session = GetOrCreateSession(request.SessionId, "Live Mathematics Class", "Mathematics", "tutor_001", "Dr. Smith");
            var participantsList = _participants[request.SessionId];

            // Enforce 400 Learner Capacity Limit
            if (string.Equals(request.Role, "learner", StringComparison.OrdinalIgnoreCase))
            {
                var learnerCount = participantsList.Count(p => string.Equals(p.Role, "learner", StringComparison.OrdinalIgnoreCase));
                if (learnerCount >= session.MaxCapacity)
                {
                    _logger.LogWarning("Classroom session {SessionId} reached maximum capacity of 400 learners.", request.SessionId);
                    return new LiveKitAdmissionResult
                    {
                        Success = false,
                        Error = "Classroom capacity limit of 400 learners has been reached."
                    };
                }
            }

            participantsList.Add(request);
            session.EnrolledCount = participantsList.Count;

            bool isPublisher = string.Equals(request.Role, "tutor", StringComparison.OrdinalIgnoreCase) ||
                               string.Equals(request.Role, "moderator", StringComparison.OrdinalIgnoreCase);

            var admission = _liveKitService.GenerateParticipantToken(
                session.RoomName,
                request.UserId,
                request.UserName,
                request.Role,
                isPublisher
            );

            admission.SessionId = request.SessionId;
            return admission;
        }
    }

    public IEnumerable<ClassroomSessionRecord> GetActiveSessions()
    {
        lock (_sessions)
        {
            return _sessions.Values.ToList();
        }
    }
}
