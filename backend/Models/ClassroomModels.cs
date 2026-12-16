namespace LampOfWisdom.Backend.Models;

public class ClassroomAdmitRequestDto
{
    public string SessionId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string Role { get; set; } = "learner"; // tutor, moderator, learner
}

public class LiveKitAdmissionResult
{
    public bool Success { get; set; }
    public string? Token { get; set; }
    public string? WsUrl { get; set; }
    public string? RoomName { get; set; }
    public string? SessionId { get; set; }
    public string? Role { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
    public string? Error { get; set; }
}

public class ClassroomSessionRecord
{
    public string SessionId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string TutorId { get; set; } = string.Empty;
    public string TutorName { get; set; } = string.Empty;
    public string Status { get; set; } = "scheduled"; // scheduled, live, ended
    public int EnrolledCount { get; set; }
    public int MaxCapacity { get; set; } = 400; // Hard business cap
    public string RoomName { get; set; } = string.Empty;
    public DateTime StartedAtUtc { get; set; } = DateTime.UtcNow;
}
