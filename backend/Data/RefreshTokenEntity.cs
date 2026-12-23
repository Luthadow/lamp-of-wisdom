namespace LampOfWisdom.Backend.Data;

public sealed class RefreshTokenEntity
{
    public string TokenHash { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public Guid SessionId { get; set; }
    public Guid? RoleAssignmentId { get; set; }
    public bool RememberDevice { get; set; }
    public DateTime? MfaVerifiedAtUtc { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
