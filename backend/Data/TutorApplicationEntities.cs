namespace LampOfWisdom.Backend.Data;

public sealed class TutorApplicationEntity
{
    public Guid ApplicationId { get; set; } = Guid.NewGuid();
    public string UserId { get; set; } = string.Empty;
    public string Status { get; set; } = "DRAFT";
    public int Revision { get; set; } = 1;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string PreferredLanguage { get; set; } = string.Empty;
    public string QualificationsText { get; set; } = string.Empty;
    public string SubjectsJson { get; set; } = "[]";
    public string GradeLevelsJson { get; set; } = "[]";
    public string CurriculaJson { get; set; } = "[]";
    public string TeachingLanguagesJson { get; set; } = "[]";
    public int ExperienceYears { get; set; }
    public string TeachingStyle { get; set; } = string.Empty;
    public string ProfessionalIntroduction { get; set; } = string.Empty;
    public string? IntroductionVideoUrl { get; set; }
    public bool SafeguardingDeclarationAccepted { get; set; }
    public string IdentityVerificationStatus { get; set; } = "PENDING";
    public string QualificationVerificationStatus { get; set; } = "PENDING";
    public string SafeguardingVerificationStatus { get; set; } = "PENDING";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? SubmittedAtUtc { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }
}

public sealed class TutorApplicationReviewEntity
{
    public Guid ReviewId { get; set; } = Guid.NewGuid();
    public Guid ApplicationId { get; set; }
    public string ReviewedByUserId { get; set; } = string.Empty;
    public string PreviousStatus { get; set; } = string.Empty;
    public string Decision { get; set; } = string.Empty;
    public string IdentityVerificationStatus { get; set; } = string.Empty;
    public string QualificationVerificationStatus { get; set; } = string.Empty;
    public string SafeguardingVerificationStatus { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string CorrelationId { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
