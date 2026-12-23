using System.ComponentModel.DataAnnotations;

namespace LampOfWisdom.Backend.Models;

public static class TutorApplicationStatuses
{
    public const string Draft = "DRAFT";
    public const string Submitted = "SUBMITTED";
    public const string UnderReview = "UNDER_REVIEW";
    public const string VerificationPending = "VERIFICATION_PENDING";
    public const string MoreInformationRequired = "MORE_INFORMATION_REQUIRED";
    public const string Approved = "APPROVED";
    public const string Rejected = "REJECTED";
}

public static class TutorVerificationStatuses
{
    public const string Pending = "PENDING";
    public const string Verified = "VERIFIED";
    public const string Failed = "FAILED";

    public static bool IsValid(string value) =>
        value is Pending or Verified or Failed;
}

public static class TutorApplicationPolicy
{
    public static bool IsEditable(string status) =>
        status is TutorApplicationStatuses.Draft or TutorApplicationStatuses.MoreInformationRequired;

    public static bool IsFinal(string status) =>
        status is TutorApplicationStatuses.Approved or TutorApplicationStatuses.Rejected;

    public static bool IsReviewable(string status) =>
        status is TutorApplicationStatuses.Submitted or
            TutorApplicationStatuses.UnderReview or
            TutorApplicationStatuses.VerificationPending;

    public static bool CanApproveFromStatus(string status) =>
        status is TutorApplicationStatuses.Submitted or
            TutorApplicationStatuses.UnderReview or
            TutorApplicationStatuses.VerificationPending;

    public static bool CanApprove(
        bool safeguardingDeclarationAccepted,
        string identityStatus,
        string qualificationStatus,
        string safeguardingStatus) =>
        safeguardingDeclarationAccepted &&
        identityStatus == TutorVerificationStatuses.Verified &&
        qualificationStatus == TutorVerificationStatuses.Verified &&
        safeguardingStatus == TutorVerificationStatuses.Verified;
}

public sealed class TutorApplicationRequest
{
    [StringLength(30)]
    public string PhoneNumber { get; set; } = string.Empty;

    [StringLength(80)]
    public string Country { get; set; } = string.Empty;

    [StringLength(120)]
    public string Region { get; set; } = string.Empty;

    [StringLength(80)]
    public string PreferredLanguage { get; set; } = string.Empty;

    [StringLength(4000)]
    public string QualificationsText { get; set; } = string.Empty;

    [MaxLength(20)]
    public List<string> Subjects { get; set; } = new();

    [MaxLength(20)]
    public List<string> GradeLevels { get; set; } = new();

    [MaxLength(10)]
    public List<string> Curricula { get; set; } = new();

    [MaxLength(10)]
    public List<string> TeachingLanguages { get; set; } = new();

    [Range(0, 60)]
    public int ExperienceYears { get; set; }

    [StringLength(500)]
    public string TeachingStyle { get; set; } = string.Empty;

    [StringLength(4000)]
    public string ProfessionalIntroduction { get; set; } = string.Empty;

    [StringLength(2048), Url]
    public string? IntroductionVideoUrl { get; set; }

    public bool SafeguardingDeclarationAccepted { get; set; }
}

public sealed class TutorApplicationResponse
{
    public Guid ApplicationId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string ApplicantName { get; set; } = string.Empty;
    public string ApplicantEmail { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public string PreferredLanguage { get; set; } = string.Empty;
    public string QualificationsText { get; set; } = string.Empty;
    public List<string> Subjects { get; set; } = new();
    public List<string> GradeLevels { get; set; } = new();
    public List<string> Curricula { get; set; } = new();
    public List<string> TeachingLanguages { get; set; } = new();
    public int ExperienceYears { get; set; }
    public string TeachingStyle { get; set; } = string.Empty;
    public string ProfessionalIntroduction { get; set; } = string.Empty;
    public string? IntroductionVideoUrl { get; set; }
    public bool SafeguardingDeclarationAccepted { get; set; }
    public string IdentityVerificationStatus { get; set; } = string.Empty;
    public string QualificationVerificationStatus { get; set; } = string.Empty;
    public string SafeguardingVerificationStatus { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public DateTime? SubmittedAtUtc { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }
    public List<TutorApplicationReviewResponse> Reviews { get; set; } = new();
}

public sealed class TutorApplicationReviewRequest
{
    [Required, StringLength(32)]
    public string Decision { get; set; } = string.Empty;

    [Required, StringLength(32)]
    public string IdentityVerificationStatus { get; set; } = TutorVerificationStatuses.Pending;

    [Required, StringLength(32)]
    public string QualificationVerificationStatus { get; set; } = TutorVerificationStatuses.Pending;

    [Required, StringLength(32)]
    public string SafeguardingVerificationStatus { get; set; } = TutorVerificationStatuses.Pending;

    [Required, StringLength(2000, MinimumLength = 5)]
    public string Notes { get; set; } = string.Empty;
}

public sealed class TutorApplicationReviewResponse
{
    public Guid ReviewId { get; set; }
    public string ReviewedByUserId { get; set; } = string.Empty;
    public string PreviousStatus { get; set; } = string.Empty;
    public string Decision { get; set; } = string.Empty;
    public string IdentityVerificationStatus { get; set; } = string.Empty;
    public string QualificationVerificationStatus { get; set; } = string.Empty;
    public string SafeguardingVerificationStatus { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public string CorrelationId { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}
