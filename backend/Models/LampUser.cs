using Microsoft.AspNetCore.Identity;

namespace LampOfWisdom.Backend.Models;

public sealed class LampUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
    public string PlatformRole { get; set; } = "learner";
    public string? Grade { get; set; }
    public string? School { get; set; }
    public string Curriculum { get; set; } = "CAPS";
    public string PreferredLanguage { get; set; } = "English";
    public string SubjectsJson { get; set; } = "[]";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
