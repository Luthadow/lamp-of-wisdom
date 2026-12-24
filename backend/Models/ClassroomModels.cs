namespace LampOfWisdom.Backend.Models;

public class LiveKitAdmissionResult
{
    public bool Success { get; set; }
    public string? Token { get; set; }
    public string? WsUrl { get; set; }
    public string? RoomName { get; set; }
    public string? SessionId { get; set; }
    public string? Role { get; set; }
    public DateTimeOffset ExpiresAtUtc { get; set; }
    public string? Error { get; set; }
}
